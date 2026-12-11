using HT.Application;
using HT.Application.Mcp;
using HT.Domain.Accounts;
using HT.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Accounts;

[Collection(MigrationDatabaseCollection.Name)]
public sealed class McpCredentialMigrationTests(MigrationDatabaseFixture database)
{
    [Fact]
    public async Task Migrating_an_existing_account_adds_an_empty_credential_slot()
    {
        const string email = "it-mcp-pre-migration@example.com";
        var id = Guid.NewGuid();
        var stamp = Guid.NewGuid().ToString("N");
        var services = new ServiceCollection().AddLogging().AddHtApplication().AddHtPersistence(database.ConnectionString);
        await using var provider = services.BuildServiceProvider();
        await using (var scope = provider.CreateAsyncScope())
        {
            var contextType = typeof(PersistenceAssemblyMarker).Assembly.GetType("HT.Persistence.HtDbContext", throwOnError: true)!;
            var db = Assert.IsType<DbContext>(scope.ServiceProvider.GetRequiredService(contextType), exactMatch: false);
            await db.Database.EnsureDeletedAsync();
            var migrator = db.GetService<IMigrator>();
            await migrator.MigrateAsync("Administration");

            await Sql.ExecuteAsync(database.ConnectionString, """
                INSERT INTO [AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail],
                    [EmailConfirmed], [SecurityStamp], [ConcurrencyStamp], [PhoneNumberConfirmed], [TwoFactorEnabled],
                    [LockoutEnabled], [AccessFailedCount], [Role])
                VALUES (@id, @email, @email, @email, @email, 0, @stamp, @stamp, 0, 0, 0, 0, N'RegisteredUser')
                """, ("@id", id), ("@email", email), ("@stamp", stamp));

            await migrator.MigrateAsync("McpCredentials");
            var row = (await Sql.ReadUserAsync(database.ConnectionString, email))!;
            Assert.Equal(id, row["Id"]);
            Assert.Equal(stamp, row["SecurityStamp"]);
            Assert.Null(row["McpTokenVerifier"]);
            Assert.Null(row["McpTokenIssuedAt"]);
            Assert.Null(row["McpTokenExpiresAt"]);

            var service = scope.ServiceProvider.GetRequiredService<McpCredentialService>();
            var account = ActingUser.ForAccount(new AccountId(id), Role.RegisteredUser);
            Assert.False((await service.GetStatusAsync(account, database.Clock.GetUtcNow(), CancellationToken.None)).HasValidToken);

            await migrator.MigrateAsync("Administration");
            Assert.DoesNotContain("McpTokenVerifier", (await Sql.ReadUserAsync(database.ConnectionString, email))!.Keys);
            await migrator.MigrateAsync();
        }
    }
}
