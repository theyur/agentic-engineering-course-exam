using System.Globalization;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Goals;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Goals;
using HT.Domain.Habits;
using HT.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Accounts;

/// <summary>
/// The migration <c>Administration</c> (slice 11, data-model.md "Tables", research R-01, R-07, plan "Risks") on
/// <c>HT-IT-MIGRATE</c>, on the pattern of <c>CommunityMigrationTests</c>: a slice 10 registered user with a goal, a
/// custom habit, community participation and a waiting habit suggestion, literally written before the migration. After
/// it the two deactivation columns, both check constraints, the <c>Feedback</c> table and its two indexes exist; the
/// existing rows are unchanged and the account reads back Active through both finds; a half-set deactivation and a
/// topic of 4 each fail on their constraint; and deleting an account with a feedback row cascades. <c>Down</c> drops the
/// table, the constraint and the two columns; the database is then migrated to the latest again. The test composes its
/// own provider with its own clock, and the one reflection of the tests resolves the internal context by its type name.
/// </summary>
[Collection(MigrationDatabaseCollection.Name)]
public sealed class AdministrationMigrationTests(MigrationDatabaseFixture database)
{
    private const string LastMigrationBeforeAdministration = "HabitSuggestions";
    private const string Administration = "Administration";
    private const string Email = "it-adm-migration@example.com";
    private const string SenderEmail = "it-adm-migration-sender@example.com";

    /// <summary>The SQL Server error number of a check or foreign key constraint conflict.</summary>
    private const int ConstraintConflict = 547;

    /// <summary>The tables the migration does not change, compared row for row (the users' columns as before it).</summary>
    private static readonly string[] UnchangedTables =
        ["CatalogHabits", "CustomHabits", "Goals", "GoalAttempts", "GoalSettingsVersions", "GoalRecords", "HabitSuggestions"];

    [Fact]
    public async Task Administration_adds_the_deactivation_and_feedback_and_leaves_existing_data_unchanged()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(InstallationTimeZone.From("Europe/Kyiv"))
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(new FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero)));
        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });

        // Delete the database and migrate to the last migration before Administration.
        await MigrateToAsync(provider, LastMigrationBeforeAdministration, deleteFirst: true);
        Assert.False(await Sql.TableExistsAsync(database.ConnectionString, "Feedback"));

        var (owner, goal, habit) = await InsertSlice10AccountAsync();
        var usersBefore = await UserStateAsync();
        var rowsBefore = await StateAsync();

        await MigrateToAsync(provider, Administration, deleteFirst: false);

        // (1) The two columns on AspNetUsers and their check constraint.
        var userColumns = await ColumnsAsync("AspNetUsers");
        Assert.Contains("DeactivatedAt datetimeoffset NULL", userColumns);
        Assert.Contains("DeactivationReason nvarchar(500) NULL", userColumns);
        Assert.Equal(
            ["CK_AspNetUsers_Deactivation ([DeactivatedAt] IS NULL AND [DeactivationReason] IS NULL OR [DeactivatedAt] IS NOT NULL AND [DeactivationReason] IS NOT NULL)"],
            await CheckConstraintsAsync("AspNetUsers"));

        // (2) The Feedback table with data-model.md's columns, the default, the constraint, the key and the indexes.
        Assert.True(await Sql.TableExistsAsync(database.ConnectionString, "Feedback"));
        Assert.Equal(
            [
                "Id uniqueidentifier NOT NULL", "SenderId uniqueidentifier NOT NULL", "Topic tinyint NOT NULL",
                "Message nvarchar(1000) NOT NULL", "SentAt datetimeoffset NOT NULL", "IsResolved bit NOT NULL",
                "InternalNote nvarchar(500) NULL",
            ],
            await ColumnsAsync("Feedback"));
        Assert.Equal("(CONVERT([bit],(0)))", await DefaultAsync("Feedback", "IsResolved"));
        Assert.Equal(["CK_Feedback_Topic ([Topic]>=(0) AND [Topic]<=(3))"], await CheckConstraintsAsync("Feedback"));
        Assert.Equal(["FK_Feedback_AspNetUsers_SenderId CASCADE"], await ForeignKeysAsync("Feedback"));
        Assert.Equal(
            [
                "IX_Feedback_IsResolved_SentAt_Id columns=IsResolved ASC,SentAt DESC,Id DESC",
                "IX_Feedback_SenderId columns=SenderId ASC",
            ],
            await IndexesAsync("Feedback"));

        // (3) The existing rows are unchanged; the new columns are null, so the account is Active.
        Assert.Equal(usersBefore, await UserStateAsync());
        Assert.Equal(rowsBefore, await StateAsync());
        var deactivation = Assert.Single(await Sql.QueryAsync(database.ConnectionString,
            "SELECT [DeactivatedAt], [DeactivationReason] FROM [AspNetUsers]"));
        Assert.Null(deactivation["DeactivatedAt"]);
        Assert.Null(deactivation["DeactivationReason"]);

        // (4) Read through the current stores after applying later migrations as well.
        await HtDatabase.MigrateAsync(provider, CancellationToken.None);
        await using (var scope = provider.CreateAsyncScope())
        {
            var accounts = scope.ServiceProvider.GetRequiredService<IAccountStore>();
            var byId = await accounts.FindByIdAsync(owner, CancellationToken.None);
            Assert.NotNull(byId);
            Assert.Null(byId.Deactivation);
            Assert.Equal(("Europe/Kyiv", "It-Adm Migration", Role.RegisteredUser), (byId.StoredTimeZone, byId.Name, byId.Role));
            Assert.True(HT.Domain.Accounts.Email.TryParse(Email, out var email));
            var byEmail = await accounts.FindByEmailAsync(email, CancellationToken.None);
            Assert.Equal(byId, byEmail);

            var stored = await scope.ServiceProvider.GetRequiredService<IGoalStore>().FindAsync(owner, goal, CancellationToken.None);
            Assert.NotNull(stored);
            Assert.Single(stored.Goal.Attempts);

            var custom = await scope.ServiceProvider.GetRequiredService<ICustomHabitStore>().FindAsync(owner, habit, CancellationToken.None);
            Assert.NotNull(custom);
            Assert.NotNull(custom.Suggestion);
        }

        // (5) A half-set deactivation fails on CK_AspNetUsers_Deactivation, in either half.
        var half = await Assert.ThrowsAsync<SqlException>(() => Sql.ExecuteAsync(database.ConnectionString,
            "UPDATE [AspNetUsers] SET [DeactivatedAt] = '2026-12-04T22:30:00+00:00' WHERE [Id] = @id", ("@id", owner.Value)));
        Assert.Equal(ConstraintConflict, half.Number);
        Assert.Contains("CK_AspNetUsers_Deactivation", half.Message, StringComparison.Ordinal);
        var otherHalf = await Assert.ThrowsAsync<SqlException>(() => Sql.ExecuteAsync(database.ConnectionString,
            "UPDATE [AspNetUsers] SET [DeactivationReason] = N'It-Adm reason' WHERE [Id] = @id", ("@id", owner.Value)));
        Assert.Equal(ConstraintConflict, otherHalf.Number);
        Assert.Contains("CK_AspNetUsers_Deactivation", otherHalf.Message, StringComparison.Ordinal);

        // (6) A topic of 4 fails on CK_Feedback_Topic; 3 is stored.
        var sender = await InsertAccountAsync(SenderEmail);
        var topic = await Assert.ThrowsAsync<SqlException>(() => InsertFeedbackAsync(sender, 4));
        Assert.Equal(ConstraintConflict, topic.Number);
        Assert.Contains("CK_Feedback_Topic", topic.Message, StringComparison.Ordinal);
        await InsertFeedbackAsync(sender, 3);
        Assert.Equal(1, await Sql.ScalarAsync(database.ConnectionString,
            "SELECT COUNT(*) FROM [Feedback] WHERE [SenderId] = @id AND [IsResolved] = 0", ("@id", sender)));

        // (7) Deleting the sender's account deletes its feedback.
        await Sql.DeleteUserAsync(database.ConnectionString, SenderEmail);
        Assert.Equal(0, await Sql.ScalarAsync(database.ConnectionString,
            "SELECT COUNT(*) FROM [Feedback] WHERE [SenderId] = @id", ("@id", sender)));

        // Down drops the table, the constraint and the two columns; then the database is migrated to the latest again.
        await MigrateToAsync(provider, LastMigrationBeforeAdministration, deleteFirst: false);
        Assert.False(await Sql.TableExistsAsync(database.ConnectionString, "Feedback"));
        Assert.DoesNotContain(await ColumnsAsync("AspNetUsers"), c => c.StartsWith("Deactivat", StringComparison.Ordinal));
        Assert.Empty(await CheckConstraintsAsync("AspNetUsers"));
        Assert.Equal(usersBefore, await UserStateAsync());
        Assert.True(await HtDatabase.MigrateAsync(provider, CancellationToken.None) > 0);
        Assert.True(await Sql.TableExistsAsync(database.ConnectionString, "Feedback"));
        Assert.NotNull(await Sql.ReadUserAsync(database.ConnectionString, Email));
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
    /// A slice 10 registered user in Kyiv with a name, community participation, a catalog habit goal with one record, a
    /// custom habit and a waiting habit suggestion of it.
    /// </summary>
    private async Task<(AccountId Owner, GoalId Goal, HabitId Habit)> InsertSlice10AccountAsync()
    {
        var account = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
                [SecurityStamp], [ConcurrencyStamp], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled],
                [AccessFailedCount], [Role], [TimeZone], [Name], [CreatedAt], [GoalsRevision], [TakesPartInCommunity],
                [PublicDisplayName], [PublicDisplayNameKey])
            VALUES (@id, @email, @email, @email, @email, 0, @stamp, @stamp, 0, 0, 0, 0, N'RegisteredUser', N'Europe/Kyiv',
                N'It-Adm Migration', '2026-11-01T08:00:00+00:00', 1, 1, N'It-Adm Walker', N'IT-ADM WALKER')
            """,
            ("@id", account), ("@email", Email), ("@stamp", Guid.NewGuid().ToString("N")));

        var catalog = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [CatalogHabits] ([Id], [Name], [NameKey], [Description], [Category], [Intent], [Icon], [State])
            VALUES (@id, N'It-Adm Migration catalog', N'IT-ADM MIGRATION CATALOG', NULL, 'Mind', 'Build', 'book-open', 'Published')
            """,
            ("@id", catalog));

        // Every day is the mask 127 (Monday 1 … Sunday 64).
        var goal = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [Goals] ([Id], [OwnerId], [CatalogHabitId], [CustomHabitId], [StartDate], [Name])
            VALUES (@id, @owner, @habit, NULL, '2026-11-02', N'It-Adm Migration goal');
            INSERT INTO [GoalAttempts] ([GoalId], [Number], [StartDate], [EndingDate], [Outcome], [EndingNote])
            VALUES (@id, 1, '2026-11-02', NULL, NULL, NULL);
            INSERT INTO [GoalSettingsVersions] ([GoalId], [AttemptNumber], [AppliesFrom], [BuildOrReduce], [Measurement], [Amount],
                [CountUnit], [DurationUnit], [ScheduleKind], [Days], [Times], [Period], [TimeZone])
            VALUES (@id, 1, '2026-11-02', 'Build', 'YesNo', NULL, NULL, NULL, 'FixedDays', 127, NULL, NULL, N'Europe/Kyiv');
            INSERT INTO [GoalRecords] ([Id], [GoalId], [Date], [Answer], [Amount]) VALUES (NEWID(), @id, '2026-11-03', 1, NULL);
            """,
            ("@id", goal), ("@owner", account), ("@habit", catalog));

        var custom = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [CustomHabits] ([Id], [OwnerId], [Name], [NameKey], [Description], [Category], [Intent], [Icon])
            VALUES (@id, @owner, N'It-Adm Migration custom', N'IT-ADM MIGRATION CUSTOM', N'Private description.', 'Body', 'Build', 'droplet');
            INSERT INTO [HabitSuggestions] ([Id], [OwnerId], [CustomHabitId], [Name], [Description], [Category], [Intent], [Icon],
                [Message], [SentAt], [SentOrder], [State], [DecidedAt], [DecidedOrder], [Reason])
            VALUES (NEWID(), @owner, @id, N'It-Adm Migration custom', N'Private description.', 'Body', 'Build', 'droplet',
                N'It-Adm message', '2026-12-04T10:00:00+00:00', NEXT VALUE FOR [HabitSuggestionOrder], 'Waiting', NULL, NULL, NULL);
            """,
            ("@id", custom), ("@owner", account));
        return (new AccountId(account), new GoalId(goal), new HabitId(custom));
    }

    /// <summary>A plain registered user, for the feedback constraint and the cascade.</summary>
    private async Task<Guid> InsertAccountAsync(string email)
    {
        var account = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
                [SecurityStamp], [ConcurrencyStamp], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled],
                [AccessFailedCount], [Role], [TimeZone], [GoalsRevision])
            VALUES (@id, @email, @email, @email, @email, 0, @stamp, @stamp, 0, 0, 0, 0, N'RegisteredUser', N'UTC', 0)
            """,
            ("@id", account), ("@email", email), ("@stamp", Guid.NewGuid().ToString("N")));
        return account;
    }

    private Task<int> InsertFeedbackAsync(Guid sender, int topic) =>
        Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [Feedback] ([Id], [SenderId], [Topic], [Message], [SentAt])
            VALUES (NEWID(), @sender, @topic, N'It-Adm feedback', '2026-12-04T10:00:00+00:00')
            """,
            ("@sender", sender), ("@topic", topic));

    /// <summary>Every <c>AspNetUsers</c> row with its slice 10 columns, each column as text, for an exact comparison.</summary>
    private async Task<IReadOnlyList<string>> UserStateAsync()
    {
        var rows = await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT [Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp],
                [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled],
                [AccessFailedCount], [Role], [FailedSignInCount], [SignInBlockedSince], [TimeZone], [Name], [CreatedAt], [GoalsRevision],
                [TakesPartInCommunity], [PublicDisplayName], [PublicDisplayNameKey]
            FROM [AspNetUsers] ORDER BY [UserName]
            """);
        return rows.Select(Line).ToList();
    }

    /// <summary>Every row of the unchanged tables, each column as text, for an exact comparison.</summary>
    private async Task<IReadOnlyList<string>> StateAsync()
    {
        var lines = new List<string>();
        foreach (var table in UnchangedTables)
        {
            var rows = await Sql.QueryAsync(database.ConnectionString, $"SELECT * FROM [{table}]");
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

    /// <summary>"name definition" per check constraint, by name, as SQL Server keeps the definition.</summary>
    private async Task<IReadOnlyList<string>> CheckConstraintsAsync(string table)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString,
            "SELECT [name] AS [Name], [definition] AS [Definition] FROM sys.check_constraints WHERE [parent_object_id] = OBJECT_ID(@table) ORDER BY [name]",
            ("@table", table));
        return rows.Select(row => $"{row["Name"]} {row["Definition"]}").ToList();
    }

    /// <summary>"name columns=… ASC|DESC" per index other than the primary key, by name.</summary>
    private async Task<IReadOnlyList<string>> IndexesAsync(string table)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT i.[name] AS [Name],
                STRING_AGG(c.[name] + CASE WHEN ic.[is_descending_key] = 1 THEN ' DESC' ELSE ' ASC' END, ',')
                    WITHIN GROUP (ORDER BY ic.[key_ordinal]) AS [Columns]
            FROM sys.indexes i
            JOIN sys.index_columns ic ON ic.[object_id] = i.[object_id] AND ic.[index_id] = i.[index_id] AND ic.[key_ordinal] > 0
            JOIN sys.columns c ON c.[object_id] = ic.[object_id] AND c.[column_id] = ic.[column_id]
            WHERE i.[object_id] = OBJECT_ID(@table) AND i.[is_primary_key] = 0
            GROUP BY i.[name]
            ORDER BY i.[name]
            """,
            ("@table", table));
        return rows.Select(row => $"{row["Name"]} columns={row["Columns"]}").ToList();
    }

    /// <summary>"name delete action" per foreign key, by name.</summary>
    private async Task<IReadOnlyList<string>> ForeignKeysAsync(string table)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT [name] AS [Name], [delete_referential_action_desc] AS [OnDelete]
            FROM sys.foreign_keys WHERE [parent_object_id] = OBJECT_ID(@table) ORDER BY [name]
            """,
            ("@table", table));
        return rows.Select(row => $"{row["Name"]} {row["OnDelete"]}").ToList();
    }

    private async Task<string?> DefaultAsync(string table, string column) =>
        (string?)await Sql.ScalarAsync(database.ConnectionString,
            """
            SELECT d.[definition] FROM sys.default_constraints d
            JOIN sys.columns c ON c.[object_id] = d.[parent_object_id] AND c.[column_id] = d.[parent_column_id]
            WHERE d.[parent_object_id] = OBJECT_ID(@table) AND c.[name] = @column
            """,
            ("@table", table), ("@column", column));
}
