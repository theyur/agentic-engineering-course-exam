using System.Reflection;
using HT.Application.Community;
using HT.Domain.Accounts;
using HT.Domain.Community;

namespace HT.UnitTests.Application.Community;

/// <summary>
/// Slice 9 T066 (FR-005, SC-005, US5-AS4, US5-AS5): the participation use cases give nobody another account's
/// participation. An administrator and an anonymous visitor are refused with their texts before any store call (the
/// <see cref="HT.UnitTests.Fakes.FakeCommunityStore"/> counts stay at zero); a registered user's calls reach the store only with their own
/// <see cref="AccountId"/> (the fake's owner lists), also when another participant exists; and user B's read never holds
/// user A's name or band. A reflection check adds that no public member of <see cref="CommunityService"/> takes an
/// <see cref="AccountId"/>, beside T038's architecture rule. Each test owns its world.
/// </summary>
public sealed class ParticipationPrivacyTests
{
    private const string NotSignedIn = "You are not signed in.";
    private const string NotForAdministrators = "Community comparison is for registered users.";

    private static readonly DateOnly Nov18 = new(2026, 11, 18);
    private static readonly DateOnly Nov27 = new(2026, 11, 27);

    private readonly ParticipationWorld _world = new();

    private static CancellationToken None => CancellationToken.None;

    private void AssertNoStoreCall()
    {
        Assert.Equal(0, _world.Community.ParticipationReads);
        Assert.Equal(0, _world.Community.ParticipationWrites);
        Assert.Equal(0, _world.Community.ParticipantReads);
        Assert.Equal(0, _world.Community.ParticipantsReads);
    }

    [Fact]
    public async Task US5_AS4_an_administrator_reading_participation_is_refused_with_no_store_call()
    {
        _world.AddParticipant("s9-priv-a@example.com", "Anna K.");
        var admin = _world.Add("s9-priv-admin-read@example.com", Role.Administrator);

        var result = await _world.Service.GetParticipationAsync(admin, None);

        Assert.Equal(ParticipationReadOutcome.NotForAdministrators, result.Outcome);
        Assert.Equal(NotForAdministrators, result.Message);
        Assert.Null(result.Participation);
        AssertNoStoreCall();
    }

    [Theory]
    [InlineData(true, "Admin Name")]
    [InlineData(true, "Anna K.")]
    [InlineData(false, null)]
    public async Task US5_AS4_an_administrator_changing_participation_is_refused_with_no_store_call_and_nothing_changes(bool takesPart, string? name)
    {
        var anna = _world.AddParticipant("s9-priv-a@example.com", "Anna K.");
        var admin = _world.Add("s9-priv-admin-save@example.com", Role.Administrator);

        var result = await _world.Service.SaveParticipationAsync(admin, takesPart, name, None);

        Assert.Equal(ParticipationSaveOutcome.NotForAdministrators, result.Outcome);
        Assert.Equal(NotForAdministrators, result.Message);
        AssertNoStoreCall();
        Assert.Equal(CommunityParticipation.None, _world.Community.ParticipationOf(admin.AccountId!.Value));
        Assert.Equal(new CommunityParticipation(true, ParticipationWorld.NameOf("Anna K.")), _world.Community.ParticipationOf(anna.AccountId!.Value));
    }

    [Fact]
    public async Task SC_005_an_anonymous_visitor_reading_participation_is_refused_with_no_store_call()
    {
        _world.AddParticipant("s9-priv-a@example.com", "Anna K.");

        var result = await _world.Service.GetParticipationAsync(ActingUser.Anonymous, None);

        Assert.Equal(ParticipationReadOutcome.NotSignedIn, result.Outcome);
        Assert.Equal(NotSignedIn, result.Message);
        Assert.Null(result.Participation);
        AssertNoStoreCall();
    }

    [Theory]
    [InlineData(true, "Visitor Name")]
    [InlineData(false, null)]
    public async Task SC_005_an_anonymous_visitor_changing_participation_is_refused_with_no_store_call(bool takesPart, string? name)
    {
        _world.AddParticipant("s9-priv-a@example.com", "Anna K.");

        var result = await _world.Service.SaveParticipationAsync(ActingUser.Anonymous, takesPart, name, None);

        Assert.Equal(ParticipationSaveOutcome.NotSignedIn, result.Outcome);
        Assert.Equal(NotSignedIn, result.Message);
        AssertNoStoreCall();
    }

    [Fact]
    public async Task US5_AS5_a_registered_users_reads_and_saves_reach_the_store_only_with_their_own_account_while_another_participant_exists()
    {
        var anna = _world.AddParticipant("s9-priv-a@example.com", "Anna K.");
        _world.AddDailyGoal(anna, Nov18, Nov18, Nov27);
        var bohdan = _world.Add("s9-priv-b@example.com");
        _world.AddDailyGoal(bohdan, Nov18, Nov18, Nov27);
        var own = bohdan.AccountId!.Value;

        Assert.Equal(ParticipationReadOutcome.Found, (await _world.Service.GetParticipationAsync(bohdan, None)).Outcome);
        Assert.Equal(ParticipationSaveOutcome.Saved, (await _world.Service.SaveParticipationAsync(bohdan, true, "Bohdan", None)).Outcome);
        Assert.Equal(ParticipationReadOutcome.Found, (await _world.Service.GetParticipationAsync(bohdan, None)).Outcome);
        Assert.Equal(ParticipationSaveOutcome.NameTaken, (await _world.Service.SaveParticipationAsync(bohdan, true, "anna k.", None)).Outcome);
        Assert.Equal(ParticipationSaveOutcome.Saved, (await _world.Service.SaveParticipationAsync(bohdan, false, null, None)).Outcome);

        Assert.Equal([own, own], _world.Community.ParticipationReadOwners);
        Assert.Equal([own, own, own], _world.Community.ParticipationWriteOwners);
        Assert.Equal([own], _world.Community.ParticipantReadOwners);
        Assert.Equal(0, _world.Community.ParticipantsReads);
        Assert.Equal(new CommunityParticipation(true, ParticipationWorld.NameOf("Anna K.")), _world.Community.ParticipationOf(anna.AccountId!.Value));
    }

    [Fact]
    public async Task US5_AS5_user_Bs_read_never_holds_user_As_name_or_band()
    {
        var anna = _world.AddParticipant("s9-priv-a@example.com", "Anna K.");
        _world.AddDailyGoal(anna, Nov18, Nov18, Nov27);
        var notTaking = _world.Add("s9-priv-b-off@example.com");
        var taking = _world.AddParticipant("s9-priv-b-on@example.com", "Bohdan");

        // Anna is in 90%+ with 10 of 10; B who does not take part sees nothing of a band, B who takes part with no
        // results is in no band, and neither read names Anna.
        var annaView = (await _world.Service.GetParticipationAsync(anna, None)).Participation!;
        Assert.Equal(ConsistencyBand.NinetyPlus, annaView.Band);

        var off = (await _world.Service.GetParticipationAsync(notTaking, None)).Participation!;
        Assert.Equal(new ParticipationView(false, null, null, null), off);

        var on = (await _world.Service.GetParticipationAsync(taking, None)).Participation!;
        Assert.Equal("Bohdan", on.PublicDisplayName);
        Assert.Null(on.Band);
        Assert.Equal(CommunityTexts.NotInABandYet, on.BandText);

        foreach (var view in new[] { off, on })
        {
            Assert.DoesNotContain("Anna", view.PublicDisplayName ?? string.Empty, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Anna", view.BandText ?? string.Empty, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("90%+", view.BandText ?? string.Empty, StringComparison.Ordinal);
            Assert.NotEqual(ConsistencyBand.NinetyPlus, view.Band);
        }

        Assert.DoesNotContain(anna.AccountId!.Value, _world.Community.ParticipantReadOwners.Skip(1));
        Assert.DoesNotContain(anna.AccountId!.Value, _world.Community.ParticipationReadOwners.Skip(1));
    }

    [Fact]
    public void FR_005_no_public_member_of_CommunityService_takes_an_AccountId()
    {
        var members = typeof(CommunityService).GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
        var parameters = members
            .SelectMany(member => member switch
            {
                MethodBase method => method.GetParameters().Select(p => p.ParameterType),
                PropertyInfo property => [property.PropertyType, .. property.GetIndexParameters().Select(p => p.ParameterType)],
                FieldInfo field => [field.FieldType],
                _ => [],
            })
            .ToList();

        Assert.NotEmpty(parameters);
        Assert.DoesNotContain(parameters, type => Mentions(type, typeof(AccountId)));
    }

    /// <summary>Whether <paramref name="type"/> is <paramref name="target"/>, or holds it as an element, a generic argument or a by-ref.</summary>
    private static bool Mentions(Type type, Type target) =>
        type == target
        || (type.HasElementType && Mentions(type.GetElementType()!, target))
        || (type.IsGenericType && type.GetGenericArguments().Any(argument => Mentions(argument, target)));
}
