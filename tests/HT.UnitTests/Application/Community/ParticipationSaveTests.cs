using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// Slice 9 T039 (FR-002, FR-003, US1-AS2 to AS13): saving one's own participation through
/// <see cref="CommunityService.SaveParticipationAsync"/> over the fakes. Each test owns its world. A refusal changes
/// nothing and carries no input value; the access checks come first and in order, before any name check or store call.
/// </summary>
public sealed class ParticipationSaveTests
{
    private const string Taking = "You take part in community comparison.";
    private const string NoLonger = "You no longer take part. Your private history stays.";
    private const string Missing = "Enter a public display name.";
    private const string TooLong = "The public display name can have at most 30 characters.";
    private const string ContainsAt = "The public display name cannot contain @.";
    private const string Taken = "This public display name is already taken.";
    private const string NotSignedIn = "You are not signed in.";
    private const string NotForAdministrators = "Community comparison is for registered users.";

    private readonly ParticipationWorld _world = new();

    private Task<ParticipationSaveResult> SaveAsync(ActingUser user, bool takesPart, string? name) =>
        _world.Service.SaveParticipationAsync(user, takesPart, name, CancellationToken.None);

    private async Task<ParticipationView> ReadAsync(ActingUser user)
    {
        var result = await _world.Service.GetParticipationAsync(user, CancellationToken.None);
        Assert.Equal(ParticipationReadOutcome.Found, result.Outcome);
        return result.Participation!;
    }

    private static void AssertRefused(ParticipationSaveResult result, ParticipationSaveOutcome outcome, string message, string? input)
    {
        Assert.Equal(outcome, result.Outcome);
        Assert.Equal(message, result.Message);
        if (!string.IsNullOrWhiteSpace(input))
        {
            Assert.DoesNotContain(input.Trim(), result.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task US1_AS2_taking_part_as_Anna_K_is_saved_and_reads_back()
    {
        var user = _world.Add("s9-save-anna@example.com");

        var result = await SaveAsync(user, true, "Anna K.");

        Assert.Equal(ParticipationSaveOutcome.Saved, result.Outcome);
        Assert.Equal(Taking, result.Message);
        var view = await ReadAsync(user);
        Assert.True(view.TakesPart);
        Assert.Equal("Anna K.", view.PublicDisplayName);
    }

    [Fact]
    public async Task US1_AS3_the_name_is_saved_trimmed()
    {
        var user = _world.Add("s9-save-trim@example.com");

        Assert.Equal(ParticipationSaveOutcome.Saved, (await SaveAsync(user, true, "  Anna K.  ")).Outcome);

        Assert.Equal("Anna K.", (await ReadAsync(user)).PublicDisplayName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task US1_AS4_an_empty_or_blank_name_is_refused_and_nothing_changes(string? name)
    {
        var user = _world.Add("s9-save-blank@example.com");

        AssertRefused(await SaveAsync(user, true, name), ParticipationSaveOutcome.NameMissing, Missing, name);

        Assert.Equal(0, _world.Community.ParticipationWrites);
        Assert.Equal(CommunityParticipation.None, _world.Community.ParticipationOf(user.AccountId!.Value));
    }

    [Fact]
    public async Task US1_AS5_a_name_of_30_characters_is_saved_and_one_of_31_is_refused()
    {
        var user = _world.Add("s9-save-length@example.com");
        var thirty = new string('a', 30);
        var thirtyOne = new string('b', 31);

        Assert.Equal(ParticipationSaveOutcome.Saved, (await SaveAsync(user, true, thirty)).Outcome);
        AssertRefused(await SaveAsync(user, true, thirtyOne), ParticipationSaveOutcome.NameTooLong, TooLong, thirtyOne);

        Assert.Equal(1, _world.Community.ParticipationWrites);
        Assert.Equal(thirty, (await ReadAsync(user)).PublicDisplayName);
    }

    [Theory]
    [InlineData("anna@example.com")]
    [InlineData("Anna @ home")]
    public async Task US1_AS6_a_name_with_an_at_sign_is_refused_and_nothing_changes(string name)
    {
        var user = _world.Add("s9-save-at@example.com");

        AssertRefused(await SaveAsync(user, true, name), ParticipationSaveOutcome.NameContainsAt, ContainsAt, name);

        Assert.Equal(0, _world.Community.ParticipationWrites);
        Assert.False((await ReadAsync(user)).TakesPart);
    }

    [Fact]
    public async Task US1_AS7_a_name_another_account_holds_ignoring_case_is_refused_and_nothing_changes()
    {
        _world.AddParticipant("s9-save-holder@example.com", "Anna K.");
        var user = _world.Add("s9-save-taker@example.com");

        AssertRefused(await SaveAsync(user, true, "anna k."), ParticipationSaveOutcome.NameTaken, Taken, "anna k.");

        Assert.Equal(CommunityParticipation.None, _world.Community.ParticipationOf(user.AccountId!.Value));
    }

    [Fact]
    public async Task US1_AS8_saving_one_s_own_name_again_and_renaming_are_saved_and_the_old_name_is_freed()
    {
        var anna = _world.AddParticipant("s9-save-own@example.com", "Anna K.");
        var other = _world.Add("s9-save-later@example.com");

        Assert.Equal(ParticipationSaveOutcome.Saved, (await SaveAsync(anna, true, "Anna K.")).Outcome);
        Assert.Equal(ParticipationSaveOutcome.Saved, (await SaveAsync(anna, true, "Anna Kovalenko")).Outcome);
        Assert.Equal(ParticipationSaveOutcome.Saved, (await SaveAsync(other, true, "Anna K.")).Outcome);

        Assert.Equal("Anna Kovalenko", (await ReadAsync(anna)).PublicDisplayName);
        Assert.Equal("Anna K.", (await ReadAsync(other)).PublicDisplayName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Someone Else")]
    [InlineData("")]
    [InlineData("anna@example.com")]
    public async Task US1_AS9_turning_off_is_saved_keeps_the_name_and_ignores_any_given_name(string? name)
    {
        var anna = _world.AddParticipant("s9-save-off@example.com", "Anna K.");

        var result = await SaveAsync(anna, false, name);

        Assert.Equal(ParticipationSaveOutcome.Saved, result.Outcome);
        Assert.Equal(NoLonger, result.Message);
        var view = await ReadAsync(anna);
        Assert.False(view.TakesPart);
        Assert.Equal("Anna K.", view.PublicDisplayName);
        Assert.Null(view.Band);
        Assert.Null(view.BandText);
    }

    [Fact]
    public async Task US1_AS10_a_former_participant_s_kept_name_is_refused_to_another_account()
    {
        var anna = _world.AddParticipant("s9-save-former@example.com", "Anna K.");
        await SaveAsync(anna, false, null);
        var other = _world.Add("s9-save-other@example.com");

        AssertRefused(await SaveAsync(other, true, "Anna K."), ParticipationSaveOutcome.NameTaken, Taken, "Anna K.");
    }

    [Fact]
    public async Task US1_AS11_turning_on_again_without_a_name_change_takes_part_as_the_kept_name()
    {
        var anna = _world.AddParticipant("s9-save-again@example.com", "Anna K.");
        await SaveAsync(anna, false, null);

        var result = await SaveAsync(anna, true, "Anna K.");

        Assert.Equal(ParticipationSaveOutcome.Saved, result.Outcome);
        Assert.Equal(Taking, result.Message);
        var view = await ReadAsync(anna);
        Assert.True(view.TakesPart);
        Assert.Equal("Anna K.", view.PublicDisplayName);
    }

    [Theory]
    [InlineData(true, "anna@example.com")]
    [InlineData(true, "")]
    [InlineData(false, null)]
    public async Task US1_AS12_an_administrator_is_refused_before_the_name_check_and_nothing_changes(bool takesPart, string? name)
    {
        var admin = _world.Add("s9-save-admin@example.com", Role.Administrator);

        AssertRefused(await SaveAsync(admin, takesPart, name), ParticipationSaveOutcome.NotForAdministrators, NotForAdministrators, name);

        Assert.Equal(0, _world.Community.ParticipationWrites);
        Assert.Equal(0, _world.Community.ParticipationReads);
    }

    [Theory]
    [InlineData(true, "anna@example.com")]
    [InlineData(false, null)]
    public async Task US1_AS13_an_anonymous_visitor_is_refused_before_the_name_check(bool takesPart, string? name)
    {
        AssertRefused(await SaveAsync(ActingUser.Anonymous, takesPart, name), ParticipationSaveOutcome.NotSignedIn, NotSignedIn, name);

        Assert.Equal(0, _world.Community.ParticipationWrites);
    }

    [Fact]
    public async Task An_account_that_is_not_stored_is_refused_before_the_name_check()
    {
        var unknown = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.RegisteredUser);

        AssertRefused(await SaveAsync(unknown, true, "anna@example.com"), ParticipationSaveOutcome.NotSignedIn, NotSignedIn, "anna@example.com");

        Assert.Equal(0, _world.Community.ParticipationWrites);
    }

    [Theory]
    [InlineData(true, "Anna K.")]
    [InlineData(true, "anna@example.com")]
    [InlineData(false, null)]
    public async Task FR_031_a_deactivated_account_is_refused_before_the_name_check_and_nothing_changes(bool takesPart, string? name)
    {
        var user = _world.AddParticipant("s11-save-deactivated@example.com", "Bohdan");
        _world.Accounts.Deactivate(user.AccountId!.Value, new DateTimeOffset(2026, 11, 29, 9, 0, 0, TimeSpan.Zero), "Spam display name x7");

        AssertRefused(await SaveAsync(user, takesPart, name), ParticipationSaveOutcome.Deactivated, "This account is deactivated.", name);

        Assert.Equal(0, _world.Community.ParticipationWrites);
        Assert.Equal(0, _world.Community.ParticipationReads);
        _world.Accounts.Reactivate(user.AccountId!.Value);
        var kept = await ReadAsync(user);
        Assert.Equal((true, "Bohdan"), (kept.TakesPart, kept.PublicDisplayName));
    }

    [Fact]
    public async Task FR_042_an_administrator_with_no_stored_account_keeps_the_administrator_refusal()
    {
        var unknown = ActingUser.ForAccount(new AccountId(Guid.NewGuid()), Role.Administrator);

        AssertRefused(await SaveAsync(unknown, true, "Anna K."), ParticipationSaveOutcome.NotForAdministrators, NotForAdministrators, "Anna K.");

        Assert.Equal(0, _world.Community.ParticipationWrites);
    }

    [Fact]
    public async Task A_name_of_31_characters_with_an_at_sign_is_refused_as_too_long()
    {
        var user = _world.Add("s9-save-order@example.com");
        var name = new string('c', 15) + "@" + new string('d', 15);

        AssertRefused(await SaveAsync(user, true, name), ParticipationSaveOutcome.NameTooLong, TooLong, name);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task NoAccount_from_the_store_after_the_access_checks_gives_not_signed_in(bool takesPart)
    {
        var user = _world.Add("s9-save-removed@example.com");
        _world.Community.RemoveAccount(user.AccountId!.Value);

        AssertRefused(await SaveAsync(user, takesPart, "Anna K."), ParticipationSaveOutcome.NotSignedIn, NotSignedIn, "Anna K.");

        Assert.Equal(1, _world.Community.ParticipationWrites);
    }

    [Fact]
    public async Task Only_the_acting_user_s_account_reaches_the_store()
    {
        _world.AddParticipant("s9-save-bystander@example.com", "Bohdan");
        var user = _world.Add("s9-save-owner@example.com");

        await SaveAsync(user, true, "Chen W.");
        await SaveAsync(user, false, null);

        Assert.Equal([user.AccountId!.Value, user.AccountId!.Value], _world.Community.ParticipationWriteOwners);
        Assert.Equal(0, _world.Community.ParticipantsReads);
    }
}
