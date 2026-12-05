using System.Globalization;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Community;
using HT.Application.Goals;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.Domain.Goals;
using HT.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Community;

/// <summary>
/// The migration <c>Community</c> (slice 9, data-model.md "Tables", research R-01, R-10) on <c>HT-IT-MIGRATE</c>, on the
/// pattern of <c>GoalChangesMigrationTests</c>: a slice 8 account with a goal (an ended attempt and a second one), records,
/// a note, an excusal and a pause, and a demo-style account with a name and a creation time, both literally written
/// before the migration. After it every existing account has <c>TakesPartInCommunity = 0</c> and no name or key, the
/// columns and the filtered unique index on the key have the binary collation, the slice 8 columns and rows are
/// unchanged, and the accounts (at the latest schema) and the goal read back through the stores. <c>Down</c> drops the index and the three
/// columns; the database is then migrated to the latest again. The test composes its own provider with its own clock,
/// and the one reflection of the tests resolves the internal context by its type name.
/// </summary>
[Collection(MigrationDatabaseCollection.Name)]
public sealed class CommunityMigrationTests(MigrationDatabaseFixture database)
{
    private const string LastMigrationBeforeCommunity = "GoalChanges";
    private const string Community = "Community";
    private const string Email = "it-com-migration@example.com";
    private const string DemoEmail = "it-com-migration-demo@example.com";

    /// <summary>The tables the migration does not change, compared column for column for the seeded accounts.</summary>
    private static readonly string[] UnchangedTables = ["Goals", "GoalSettingsVersions", "GoalAttempts", "GoalRecords", "GoalNotes", "GoalExcusals", "GoalPauses"];

    [Fact]
    public async Task Community_leaves_every_existing_account_out_of_the_community_and_unchanged()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(InstallationTimeZone.From("Europe/Kyiv"))
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(new FakeTimeProvider(new DateTimeOffset(2026, 11, 28, 10, 0, 0, TimeSpan.Zero)));
        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });

        // Delete the database and migrate to the last migration before Community.
        await MigrateToAsync(provider, LastMigrationBeforeCommunity, deleteFirst: true);
        Assert.DoesNotContain(await ColumnsAsync("AspNetUsers"), c => c.StartsWith("TakesPartInCommunity ", StringComparison.Ordinal));

        var (owner, goal) = await InsertSlice8AccountAsync();
        var demo = await InsertDemoAccountAsync();
        var usersBefore = await UserStateAsync();
        var rowsBefore = await GoalStateAsync(goal);

        await MigrateToAsync(provider, Community, deleteFirst: false);

        // (1) The three columns: consent not null with the default 0, the name and its key nullable, the key binary.
        var columns = await ColumnsAsync("AspNetUsers");
        Assert.Contains("TakesPartInCommunity bit NOT NULL", columns);
        Assert.Contains("PublicDisplayName nvarchar(30) NULL", columns);
        Assert.Contains("PublicDisplayNameKey nvarchar(30) NULL", columns);
        Assert.Equal("Latin1_General_100_BIN2", await CollationAsync("AspNetUsers", "PublicDisplayNameKey"));
        // EF writes the default false as CONVERT([bit],(0)), which SQL Server keeps as written: the default is 0.
        Assert.Equal("(CONVERT([bit],(0)))", await DefaultAsync("AspNetUsers", "TakesPartInCommunity"));

        // (2) The filtered unique index on the key.
        var index = Assert.Single(await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT i.[is_unique] AS [IsUnique], i.[has_filter] AS [HasFilter], i.[filter_definition] AS [Filter],
                STRING_AGG(c.[name], ',') WITHIN GROUP (ORDER BY ic.[key_ordinal]) AS [Columns]
            FROM sys.indexes i
            JOIN sys.index_columns ic ON ic.[object_id] = i.[object_id] AND ic.[index_id] = i.[index_id] AND ic.[key_ordinal] > 0
            JOIN sys.columns c ON c.[object_id] = ic.[object_id] AND c.[column_id] = ic.[column_id]
            WHERE i.[object_id] = OBJECT_ID('AspNetUsers') AND i.[name] = 'IX_AspNetUsers_PublicDisplayNameKey'
            GROUP BY i.[is_unique], i.[has_filter], i.[filter_definition]
            """));
        Assert.Equal((true, true, "([PublicDisplayNameKey] IS NOT NULL)", "PublicDisplayNameKey"),
            ((bool)index["IsUnique"]!, (bool)index["HasFilter"]!, (string?)index["Filter"], (string?)index["Columns"]));

        // (3) Every existing account does not take part and has no name or key.
        var participation = await Sql.QueryAsync(database.ConnectionString,
            "SELECT [TakesPartInCommunity], [PublicDisplayName], [PublicDisplayNameKey] FROM [AspNetUsers]");
        Assert.Equal(2, participation.Count);
        Assert.All(participation, row =>
        {
            Assert.False((bool)row["TakesPartInCommunity"]!);
            Assert.Null(row["PublicDisplayName"]);
            Assert.Null(row["PublicDisplayNameKey"]);
        });

        // (4) The slice 8 columns and rows are unchanged, and the accounts (at the latest schema) and the goal read back through the stores.
        Assert.Equal(usersBefore, await UserStateAsync());
        Assert.Equal(rowsBefore, await GoalStateAsync(goal));
        await using (var scope = provider.CreateAsyncScope())
        {
            var community = scope.ServiceProvider.GetRequiredService<ICommunityStore>();
            Assert.Equal(CommunityParticipation.None, await community.ReadParticipationAsync(owner, CancellationToken.None));
            Assert.Equal(CommunityParticipation.None, await community.ReadParticipationAsync(demo, CancellationToken.None));

            var stored = await scope.ServiceProvider.GetRequiredService<IGoalStore>().FindAsync(owner, goal, CancellationToken.None);
            Assert.NotNull(stored);
            Assert.Equal(2, stored.Goal.Attempts.Count);
            Assert.Equal("It-Com ending note", stored.Goal.Attempts[0].Attempt.Ending?.Note?.Value);
        }

        // Down drops the index and the three columns; then the database is migrated to the latest again.
        await MigrateToAsync(provider, LastMigrationBeforeCommunity, deleteFirst: false);
        Assert.DoesNotContain(await ColumnsAsync("AspNetUsers"), c => c.StartsWith("PublicDisplayName", StringComparison.Ordinal)
            || c.StartsWith("TakesPartInCommunity ", StringComparison.Ordinal));
        Assert.Equal(usersBefore, await UserStateAsync());
        Assert.True(await HtDatabase.MigrateAsync(provider, CancellationToken.None) > 0);
        Assert.NotNull(await Sql.ReadUserAsync(database.ConnectionString, Email));

        // The accounts read back through the account store, and the owner is no participant. Read at the latest schema:
        // since slice 11 both stores read the deactivation columns, which the Community schema does not have yet.
        await using (var scope = provider.CreateAsyncScope())
        {
            Assert.Null(await scope.ServiceProvider.GetRequiredService<ICommunityStore>()
                .ReadParticipantAsync(owner, new DateOnly(2026, 10, 21), CancellationToken.None));
            var accounts = scope.ServiceProvider.GetRequiredService<IAccountStore>();
            var found = await accounts.FindByIdAsync(owner, CancellationToken.None);
            Assert.NotNull(found);
            Assert.Equal(("Europe/Kyiv", "It-Com Migration"), (found.StoredTimeZone, found.Name));
            var foundDemo = await accounts.FindByIdAsync(demo, CancellationToken.None);
            Assert.NotNull(foundDemo);
            Assert.Equal(("It-Com Demo", (DateTimeOffset?)new DateTimeOffset(2026, 11, 1, 8, 0, 0, TimeSpan.Zero)), (foundDemo.Name, foundDemo.CreatedAt));
        }
    }

    private static async Task MigrateToAsync(IServiceProvider provider, string migration, bool deleteFirst)
    {
        await using var scope = provider.CreateAsyncScope();
        var contextType = typeof(PersistenceAssemblyMarker).Assembly.GetType("HT.Persistence.HtDbContext", throwOnError: true)!;
        var db = Assert.IsType<DbContext>(scope.ServiceProvider.GetRequiredService(contextType), exactMatch: false);
        if (deleteFirst)
        {
            await db.Database.EnsureDeletedAsync();
        }

        await db.GetService<IMigrator>().MigrateAsync(migration);
    }

    /// <summary>
    /// A slice 8 registered user in Kyiv with a catalog habit goal: attempt 1 ended with a note, attempt 2, a version
    /// each, two records, a note, an excusal and a pause.
    /// </summary>
    private async Task<(AccountId Owner, GoalId Goal)> InsertSlice8AccountAsync()
    {
        var account = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
                [SecurityStamp], [ConcurrencyStamp], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled],
                [AccessFailedCount], [Role], [TimeZone], [Name], [GoalsRevision])
            VALUES (@id, @email, @email, @email, @email, 0, @stamp, @stamp, 0, 0, 0, 0, N'RegisteredUser', N'Europe/Kyiv', N'It-Com Migration', 3)
            """,
            ("@id", account), ("@email", Email), ("@stamp", Guid.NewGuid().ToString("N")));

        var habit = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [CatalogHabits] ([Id], [Name], [NameKey], [Description], [Category], [Intent], [Icon], [State])
            VALUES (@id, N'It-Com Migration habit', N'IT-COM MIGRATION HABIT', NULL, 'Mind', 'Build', 'book-open', 'Published')
            """,
            ("@id", habit));

        // Every day is the mask 127 (Monday 1 … Sunday 64).
        var goal = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [Goals] ([Id], [OwnerId], [CatalogHabitId], [CustomHabitId], [StartDate], [Name])
            VALUES (@id, @owner, @habit, NULL, '2026-11-02', N'It-Com Migration goal');
            INSERT INTO [GoalAttempts] ([GoalId], [Number], [StartDate], [EndingDate], [Outcome], [EndingNote])
            VALUES (@id, 1, '2026-11-02', '2026-11-08', 'Abandoned', N'It-Com ending note'),
                   (@id, 2, '2026-11-10', NULL, NULL, NULL);
            INSERT INTO [GoalSettingsVersions] ([GoalId], [AttemptNumber], [AppliesFrom], [BuildOrReduce], [Measurement], [Amount],
                [CountUnit], [DurationUnit], [ScheduleKind], [Days], [Times], [Period], [TimeZone])
            VALUES (@id, 1, '2026-11-02', 'Build', 'YesNo', NULL, NULL, NULL, 'FixedDays', 127, NULL, NULL, N'Europe/Kyiv'),
                   (@id, 2, '2026-11-10', 'Build', 'YesNo', NULL, NULL, NULL, 'FixedDays', 127, NULL, NULL, N'Europe/Kyiv');
            INSERT INTO [GoalRecords] ([Id], [GoalId], [Date], [Answer], [Amount])
            VALUES (NEWID(), @id, '2026-11-03', 1, NULL), (NEWID(), @id, '2026-11-11', 0, NULL);
            INSERT INTO [GoalNotes] ([GoalId], [EntryDate], [Text]) VALUES (@id, '2026-11-03', N'It-Com note');
            INSERT INTO [GoalExcusals] ([GoalId], [Date], [Reason]) VALUES (@id, '2026-11-04', N'It-Com reason');
            INSERT INTO [GoalPauses] ([Id], [GoalId], [FirstDay], [LastDay], [Reason]) VALUES (NEWID(), @id, '2026-11-12', '2026-11-14', NULL);
            """,
            ("@id", goal), ("@owner", account), ("@habit", habit));
        return (new AccountId(account), new GoalId(goal));
    }

    /// <summary>A demo-style registered user with a name, a creation time and a zone, as demo loading writes one.</summary>
    private async Task<AccountId> InsertDemoAccountAsync()
    {
        var account = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
                [SecurityStamp], [ConcurrencyStamp], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled],
                [AccessFailedCount], [Role], [TimeZone], [Name], [CreatedAt], [GoalsRevision])
            VALUES (@id, @email, @email, @email, @email, 0, @stamp, @stamp, 0, 0, 0, 0, N'RegisteredUser', N'UTC', N'It-Com Demo',
                '2026-11-01T08:00:00+00:00', 0)
            """,
            ("@id", account), ("@email", DemoEmail), ("@stamp", Guid.NewGuid().ToString("N")));
        return new AccountId(account);
    }

    /// <summary>Every <c>AspNetUsers</c> row with its slice 8 columns, each column as text, for an exact comparison.</summary>
    private async Task<IReadOnlyList<string>> UserStateAsync()
    {
        var rows = await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT [Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp],
                [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled],
                [AccessFailedCount], [Role], [FailedSignInCount], [SignInBlockedSince], [TimeZone], [Name], [CreatedAt], [GoalsRevision]
            FROM [AspNetUsers] ORDER BY [UserName]
            """);
        return rows.Select(Line).ToList();
    }

    /// <summary>The goal's rows of each unchanged table, each column as text, for an exact comparison.</summary>
    private async Task<IReadOnlyList<string>> GoalStateAsync(GoalId goal)
    {
        var lines = new List<string>();
        foreach (var table in UnchangedTables)
        {
            var key = table == "Goals" ? "[Id]" : "[GoalId]";
            var rows = await Sql.QueryAsync(database.ConnectionString,
                $"SELECT * FROM [{table}] WHERE {key} = @goal", ("@goal", goal.Value));
            Assert.NotEmpty(rows);
            lines.AddRange(rows.Select(row => table + ": " + Line(row)).Order(StringComparer.Ordinal));
        }

        return lines;
    }

    private static string Line(IReadOnlyDictionary<string, object?> row) =>
        string.Join(", ", row.OrderBy(c => c.Key, StringComparer.Ordinal)
            .Select(c => $"{c.Key}={Convert.ToString(c.Value, CultureInfo.InvariantCulture)}"));

    /// <summary>"name type NULL|NOT NULL" per column, in column order; nvarchar with its length.</summary>
    private async Task<IReadOnlyList<string>> ColumnsAsync(string table)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT c.[name] AS [Name], t.[name] AS [Type], c.[max_length] AS [Length], c.[is_nullable] AS [Nullable]
            FROM sys.columns c JOIN sys.types t ON t.[user_type_id] = c.[user_type_id]
            WHERE c.[object_id] = OBJECT_ID(@table)
            ORDER BY c.[column_id]
            """,
            ("@table", table));
        return rows.Select(row =>
        {
            var type = (string)row["Type"]!;
            var length = (short)row["Length"]!;
            type = type == "nvarchar" ? $"{type}({length / 2})" : type;
            return $"{row["Name"]} {type} {((bool)row["Nullable"]! ? "NULL" : "NOT NULL")}";
        }).ToList();
    }

    private async Task<string?> CollationAsync(string table, string column) =>
        (string?)await Sql.ScalarAsync(database.ConnectionString,
            "SELECT [collation_name] FROM sys.columns WHERE [object_id] = OBJECT_ID(@table) AND [name] = @column",
            ("@table", table), ("@column", column));

    private async Task<string?> DefaultAsync(string table, string column) =>
        (string?)await Sql.ScalarAsync(database.ConnectionString,
            """
            SELECT d.[definition] FROM sys.default_constraints d
            JOIN sys.columns c ON c.[object_id] = d.[parent_object_id] AND c.[column_id] = d.[parent_column_id]
            WHERE d.[parent_object_id] = OBJECT_ID(@table) AND c.[name] = @column
            """,
            ("@table", table), ("@column", column));
}
