using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;
using HT.IntegrationTests.Habits;
using HT.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HT.IntegrationTests.Community;

/// <summary>
/// Participation writes on SQL Server (slice 9 HP-010, FR-002 step 6, FR-003, D-5, US1-AS7 to AS11; research R-01): the
/// filtered unique index on the name's key decides <see cref="ParticipationWriteOutcome.NameTaken"/>, ignoring case and
/// also against a former participant; a rename frees the old name; turning participation off keeps the name and its
/// reservation; two accounts saving one name at the same moment leave exactly one with it; and Identity's full-row
/// update of a stale user never rolls participation back. Shared database: emails start with "it-com-" and names with
/// "Ic-" and a fresh suffix, so the tests check only their own accounts.
/// </summary>
[Collection(DatabaseCollection.Name)]
public sealed class ParticipationStoreTests(DatabaseFixture database)
{
    private const string Password = HabitAccounts.Password;

    private static CancellationToken None => CancellationToken.None;

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8];

    private static PublicDisplayName NameOf(string text)
    {
        Assert.True(PublicDisplayName.TryCreate(text, out var name, out _));
        return name;
    }

    private async Task<AccountId> AccountAsync(string name, string suffix)
    {
        var user = await HabitAccounts.RegisteredUserAsync(
            database.Services, database.ConnectionString, $"it-com-{name}-{suffix}@example.com");
        return user.AccountId!.Value;
    }

    private async Task<T> WithStoreAsync<T>(Func<ICommunityStore, Task<T>> call)
    {
        await using var scope = database.CreateScope();
        return await call(scope.ServiceProvider.GetRequiredService<ICommunityStore>());
    }

    private Task<ParticipationWriteOutcome> SaveAsync(AccountId owner, bool takesPart, PublicDisplayName? name) =>
        WithStoreAsync(s => s.TrySaveParticipationAsync(owner, takesPart, name, None));

    private Task<CommunityParticipation?> ReadAsync(AccountId owner) => WithStoreAsync(s => s.ReadParticipationAsync(owner, None));

    [Fact]
    public async Task A_new_account_does_not_take_part_and_has_no_name()
    {
        var owner = await AccountAsync("new", Suffix());

        Assert.Equal(CommunityParticipation.None, await ReadAsync(owner));
    }

    [Fact]
    public async Task Taking_part_stores_consent_the_name_and_its_key()
    {
        var suffix = Suffix();
        var owner = await AccountAsync("on", suffix);
        var name = NameOf($"  Ic-{suffix} Anna K.  ");

        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, true, name));

        Assert.Equal(new CommunityParticipation(true, name), await ReadAsync(owner));
        var row = Assert.Single(await Sql.QueryAsync(database.ConnectionString,
            "SELECT [TakesPartInCommunity], [PublicDisplayName], [PublicDisplayNameKey] FROM [AspNetUsers] WHERE [Id] = @id",
            ("@id", owner.Value)));
        Assert.Equal((true, $"Ic-{suffix} Anna K.", $"IC-{suffix.ToUpperInvariant()} ANNA K."),
            ((bool)row["TakesPartInCommunity"]!, (string?)row["PublicDisplayName"], (string?)row["PublicDisplayNameKey"]));
    }

    [Fact]
    public async Task A_name_another_account_holds_is_taken_ignoring_case_and_nothing_changes()
    {
        var suffix = Suffix();
        var anna = await AccountAsync("anna", suffix);
        var other = await AccountAsync("other", suffix);
        var name = NameOf($"Ic-{suffix} Anna K.");
        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(anna, true, name));

        Assert.Equal(ParticipationWriteOutcome.NameTaken, await SaveAsync(other, true, NameOf($"ic-{suffix} anna k.")));

        Assert.Equal(CommunityParticipation.None, await ReadAsync(other));
        Assert.Equal(new CommunityParticipation(true, name), await ReadAsync(anna));
    }

    [Fact]
    public async Task Saving_ones_own_name_again_and_renaming_are_saved_and_a_rename_frees_the_old_name()
    {
        var suffix = Suffix();
        var owner = await AccountAsync("rename", suffix);
        var other = await AccountAsync("rename-other", suffix);
        var first = NameOf($"Ic-{suffix} Anna K.");
        var second = NameOf($"Ic-{suffix} Anna Kovalenko");
        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, true, first));

        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, true, NameOf($"ic-{suffix} ANNA k.")));
        Assert.Equal(new CommunityParticipation(true, NameOf($"ic-{suffix} ANNA k.")), await ReadAsync(owner));
        Assert.Equal($"ic-{suffix} ANNA k.", (await ReadAsync(owner))!.Name!.Value.Value);

        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, true, second));
        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(other, true, first));

        Assert.Equal(new CommunityParticipation(true, second), await ReadAsync(owner));
        Assert.Equal(new CommunityParticipation(true, first), await ReadAsync(other));
    }

    [Fact]
    public async Task Turning_off_keeps_the_name_and_its_reservation_and_turning_on_again_keeps_it()
    {
        var suffix = Suffix();
        var owner = await AccountAsync("off", suffix);
        var other = await AccountAsync("off-other", suffix);
        var name = NameOf($"Ic-{suffix} Bohdan");
        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, true, name));

        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, false, NameOf($"Ic-{suffix} Ignored")));

        Assert.Equal(new CommunityParticipation(false, name), await ReadAsync(owner));
        Assert.Equal(ParticipationWriteOutcome.NameTaken, await SaveAsync(other, true, name));
        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, true, name));
        Assert.Equal(new CommunityParticipation(true, name), await ReadAsync(owner));
    }

    [Fact]
    public async Task Turning_off_an_account_that_never_took_part_leaves_it_without_a_name()
    {
        var owner = await AccountAsync("never", Suffix());

        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, false, null));

        Assert.Equal(CommunityParticipation.None, await ReadAsync(owner));
    }

    [Fact]
    public async Task An_unknown_owner_has_no_participation_and_a_write_gives_NoAccount()
    {
        var unknown = new AccountId(Guid.NewGuid());

        Assert.Null(await ReadAsync(unknown));
        Assert.Equal(ParticipationWriteOutcome.NoAccount, await SaveAsync(unknown, true, NameOf($"Ic-{Suffix()} Nobody")));
        Assert.Equal(ParticipationWriteOutcome.NoAccount, await SaveAsync(unknown, false, null));
    }

    [Fact]
    public async Task Two_accounts_saving_the_same_name_at_the_same_moment_leave_exactly_one_with_it()
    {
        var suffix = Suffix();
        var first = await AccountAsync("race-1", suffix);
        var second = await AccountAsync("race-2", suffix);

        for (var round = 0; round < 20; round++)
        {
            var name = NameOf($"Ic-{suffix} Race {round}");

            var outcomes = await Task.WhenAll(SaveAsync(first, true, name), SaveAsync(second, true, name));

            Assert.Equal(
                [ParticipationWriteOutcome.Saved, ParticipationWriteOutcome.NameTaken],
                outcomes.Order().ToArray());
            var holders = await Sql.QueryAsync(database.ConnectionString,
                "SELECT [Id] FROM [AspNetUsers] WHERE [PublicDisplayNameKey] = @key", ("@key", name.Key));
            var holder = new AccountId((Guid)Assert.Single(holders)["Id"]!);
            Assert.Equal(outcomes[0] == ParticipationWriteOutcome.Saved ? first : second, holder);
        }
    }

    [Fact]
    public async Task A_password_change_of_a_user_loaded_before_a_participation_change_keeps_the_participation_written()
    {
        var suffix = Suffix();
        var owner = await AccountAsync("stale", suffix);
        var name = NameOf($"Ic-{suffix} Chen W.");

        await using var stale = database.CreateScope();
        var users = stale.ServiceProvider.GetRequiredService<UserManager<HtUser>>();
        var user = (await users.FindByIdAsync(owner.Value.ToString()))!;
        Assert.Equal((false, (string?)null, (string?)null), (user.TakesPartInCommunity, user.PublicDisplayName, user.PublicDisplayNameKey));

        Assert.Equal(ParticipationWriteOutcome.Saved, await SaveAsync(owner, true, name));

        var changed = await users.ChangePasswordAsync(user, Password, "running34");

        Assert.True(changed.Succeeded);
        Assert.Equal(new CommunityParticipation(true, name), await ReadAsync(owner));
        Assert.Equal(name.Key, (string?)await Sql.ScalarAsync(database.ConnectionString,
            "SELECT [PublicDisplayNameKey] FROM [AspNetUsers] WHERE [Id] = @id", ("@id", owner.Value)));
    }
}
