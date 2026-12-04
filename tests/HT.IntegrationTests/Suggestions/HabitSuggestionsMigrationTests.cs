using System.Globalization;
using HT.Application;
using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace HT.IntegrationTests.Suggestions;

/// <summary>
/// The migration <c>HabitSuggestions</c> (slice 10, data-model.md "Tables", research R-01, R-10) on <c>HT-IT-MIGRATE</c>,
/// on the pattern of <c>CommunityMigrationTests</c>: a slice 9 account with two custom habits, a catalog habit and a
/// demo-style participant account, all literally written before the migration. After it the table, the sequence and
/// the three indexes exist (the filtered unique one with its filter), the existing rows are unchanged and read back
/// through the stores with no suggestion state, and deleting a custom habit of the old data still works. <c>Down</c>
/// drops the table and the sequence; the database is then migrated to the latest again. The test composes its own
/// provider with its own clock, and the one reflection of the tests resolves the internal context by its type name.
/// </summary>
[Collection(MigrationDatabaseCollection.Name)]
public sealed class HabitSuggestionsMigrationTests(MigrationDatabaseFixture database)
{
    private const string LastMigrationBeforeHabitSuggestions = "Community";
    private const string HabitSuggestions = "HabitSuggestions";
    private const string Email = "it-sg-migration@example.com";
    private const string DemoEmail = "it-sg-migration-demo@example.com";

    /// <summary>The tables the migration does not change, compared row for row.</summary>
    private static readonly string[] UnchangedTables = ["AspNetUsers", "CustomHabits", "CatalogHabits"];
    private static readonly string[] KeptAndDeletedNames = ["It-Sg Migration deleted", "It-Sg Migration kept"];

    [Fact]
    public async Task HabitSuggestions_adds_the_table_the_sequence_and_the_indexes_and_leaves_existing_data_unchanged()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(InstallationTimeZone.From("Europe/Kyiv"))
            .AddHtApplication()
            .AddHtPersistence(database.ConnectionString);
        services.AddSingleton<TimeProvider>(new FakeTimeProvider(new DateTimeOffset(2026, 12, 4, 10, 0, 0, TimeSpan.Zero)));
        await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });

        // Delete the database and migrate to the last migration before HabitSuggestions.
        await MigrateToAsync(provider, LastMigrationBeforeHabitSuggestions, deleteFirst: true);
        Assert.False(await Sql.TableExistsAsync(database.ConnectionString, HabitSuggestions));

        var (owner, kept, deleted) = await InsertSlice9AccountAsync();
        await InsertCatalogHabitAsync();
        await InsertDemoAccountAsync();
        var before = await StateAsync();

        await MigrateToAsync(provider, HabitSuggestions, deleteFirst: false);

        // (1) The table with data-model.md's columns.
        Assert.True(await Sql.TableExistsAsync(database.ConnectionString, HabitSuggestions));
        Assert.Equal(
            [
                "Id uniqueidentifier NOT NULL", "OwnerId uniqueidentifier NOT NULL", "CustomHabitId uniqueidentifier NULL",
                "Name nvarchar(60) NOT NULL", "Description nvarchar(500) NULL", "Category varchar(16) NOT NULL",
                "Intent varchar(16) NOT NULL", "Icon varchar(32) NOT NULL", "Message nvarchar(500) NULL",
                "SentAt datetimeoffset NOT NULL", "SentOrder bigint NOT NULL", "State varchar(16) NOT NULL",
                "DecidedAt datetimeoffset NULL", "DecidedOrder bigint NULL", "Reason nvarchar(500) NULL",
            ],
            await ColumnsAsync(HabitSuggestions));

        // (2) The sequence: bigint, start 1, increment 1.
        var sequence = Assert.Single(await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT t.[name] AS [Type], CAST(s.[start_value] AS bigint) AS [Start], CAST(s.[increment] AS bigint) AS [Increment]
            FROM sys.sequences s JOIN sys.types t ON t.[user_type_id] = s.[user_type_id]
            WHERE s.[name] = 'HabitSuggestionOrder'
            """));
        Assert.Equal(("bigint", 1L, 1L), ((string)sequence["Type"]!, (long)sequence["Start"]!, (long)sequence["Increment"]!));

        // (3) The three indexes, the filtered unique one with its filter.
        Assert.Equal(
            [
                "IX_HabitSuggestions_CustomHabitId_Waiting unique=True filter=([State]='Waiting') columns=CustomHabitId",
                "IX_HabitSuggestions_OwnerId_CustomHabitId unique=False filter= columns=OwnerId,CustomHabitId",
                "IX_HabitSuggestions_State_SentOrder unique=False filter= columns=State,SentOrder",
            ],
            await IndexesAsync(HabitSuggestions));

        // (4) The foreign keys: the owner with cascade, the custom habit with no action.
        Assert.Equal(
            ["FK_HabitSuggestions_AspNetUsers_OwnerId CASCADE", "FK_HabitSuggestions_CustomHabits_CustomHabitId NO_ACTION"],
            await ForeignKeysAsync(HabitSuggestions));

        // (5) The existing rows are unchanged, read back through the store with no suggestion state, and the old data's
        // custom habit can still be deleted.
        Assert.Equal(before, await StateAsync());
        await using (var scope = provider.CreateAsyncScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ICustomHabitStore>();
            var habits = await store.ListAsync(owner, CancellationToken.None);
            Assert.Equal(KeptAndDeletedNames, habits.Select(h => h.Definition.Name.Value).Order(StringComparer.Ordinal));
            Assert.All(habits, h => Assert.Null(h.Suggestion));
            Assert.Equal(DeleteCustomHabitOutcome.Deleted, await store.DeleteAsync(owner, deleted, CancellationToken.None));
            var found = await store.FindAsync(owner, kept, CancellationToken.None);
            Assert.NotNull(found);
            Assert.Null(found.Suggestion);
        }

        Assert.Null(await Sql.ScalarAsync(database.ConnectionString, "SELECT [Name] FROM [CustomHabits] WHERE [Id] = @id", ("@id", deleted.Value)));

        // Down drops the table and the sequence; then the database is migrated to the latest again.
        await MigrateToAsync(provider, LastMigrationBeforeHabitSuggestions, deleteFirst: false);
        Assert.False(await Sql.TableExistsAsync(database.ConnectionString, HabitSuggestions));
        Assert.Equal(0, await Sql.ScalarAsync(database.ConnectionString, "SELECT COUNT(*) FROM sys.sequences WHERE [name] = 'HabitSuggestionOrder'"));
        Assert.True(await HtDatabase.MigrateAsync(provider, CancellationToken.None) > 0);
        Assert.True(await Sql.TableExistsAsync(database.ConnectionString, HabitSuggestions));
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

    /// <summary>A slice 9 registered user in Kyiv with a name, community participation and two custom habits.</summary>
    private async Task<(AccountId Owner, HabitId Kept, HabitId Deleted)> InsertSlice9AccountAsync()
    {
        var account = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
                [SecurityStamp], [ConcurrencyStamp], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled],
                [AccessFailedCount], [Role], [TimeZone], [Name], [GoalsRevision], [TakesPartInCommunity], [PublicDisplayName],
                [PublicDisplayNameKey])
            VALUES (@id, @email, @email, @email, @email, 0, @stamp, @stamp, 0, 0, 0, 0, N'RegisteredUser', N'Europe/Kyiv',
                N'It-Sg Migration', 0, 1, N'It-Sg Walker', N'IT-SG WALKER')
            """,
            ("@id", account), ("@email", Email), ("@stamp", Guid.NewGuid().ToString("N")));

        var kept = Guid.NewGuid();
        var deleted = Guid.NewGuid();
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [CustomHabits] ([Id], [OwnerId], [Name], [NameKey], [Description], [Category], [Intent], [Icon])
            VALUES (@kept, @owner, N'It-Sg Migration kept', N'IT-SG MIGRATION KEPT', N'Private description.', 'Body', 'Reduce', 'droplet'),
                   (@deleted, @owner, N'It-Sg Migration deleted', N'IT-SG MIGRATION DELETED', NULL, 'Mind', 'Build', 'book-open')
            """,
            ("@kept", kept), ("@deleted", deleted), ("@owner", account));
        return (new AccountId(account), new HabitId(kept), new HabitId(deleted));
    }

    private async Task InsertCatalogHabitAsync() =>
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [CatalogHabits] ([Id], [Name], [NameKey], [Description], [Category], [Intent], [Icon], [State])
            VALUES (@id, N'It-Sg Migration catalog', N'IT-SG MIGRATION CATALOG', NULL, 'Mind', 'Build', 'book-open', 'Published')
            """,
            ("@id", Guid.NewGuid()));

    /// <summary>A demo-style registered user with a name, a creation time and a zone, as demo loading writes one.</summary>
    private async Task InsertDemoAccountAsync() =>
        await Sql.ExecuteAsync(database.ConnectionString,
            """
            INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
                [SecurityStamp], [ConcurrencyStamp], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled],
                [AccessFailedCount], [Role], [TimeZone], [Name], [CreatedAt], [GoalsRevision])
            VALUES (@id, @email, @email, @email, @email, 0, @stamp, @stamp, 0, 0, 0, 0, N'RegisteredUser', N'UTC', N'It-Sg Demo',
                '2026-11-01T08:00:00+00:00', 0)
            """,
            ("@id", Guid.NewGuid()), ("@email", DemoEmail), ("@stamp", Guid.NewGuid().ToString("N")));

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

    /// <summary>"name type NULL|NOT NULL" per column, in column order; varchar and nvarchar with their lengths.</summary>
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
            type = type switch
            {
                "nvarchar" => $"{type}({length / 2})",
                "varchar" => $"{type}({length})",
                _ => type,
            };
            return $"{row["Name"]} {type} {((bool)row["Nullable"]! ? "NULL" : "NOT NULL")}";
        }).ToList();
    }

    /// <summary>"name unique=… filter=… columns=…" per index other than the primary key, by name.</summary>
    private async Task<IReadOnlyList<string>> IndexesAsync(string table)
    {
        var rows = await Sql.QueryAsync(database.ConnectionString,
            """
            SELECT i.[name] AS [Name], i.[is_unique] AS [IsUnique], i.[filter_definition] AS [Filter],
                STRING_AGG(c.[name], ',') WITHIN GROUP (ORDER BY ic.[key_ordinal]) AS [Columns]
            FROM sys.indexes i
            JOIN sys.index_columns ic ON ic.[object_id] = i.[object_id] AND ic.[index_id] = i.[index_id] AND ic.[key_ordinal] > 0
            JOIN sys.columns c ON c.[object_id] = ic.[object_id] AND c.[column_id] = ic.[column_id]
            WHERE i.[object_id] = OBJECT_ID(@table) AND i.[is_primary_key] = 0
            GROUP BY i.[name], i.[is_unique], i.[filter_definition]
            ORDER BY i.[name]
            """,
            ("@table", table));
        return rows.Select(row => $"{row["Name"]} unique={row["IsUnique"]} filter={row["Filter"]} columns={row["Columns"]}").ToList();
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
}
