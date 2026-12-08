using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Application.Suggestions;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;
using HT.UnitTests.Fakes;
using Microsoft.Extensions.Time.Testing;
using static HT.UnitTests.Application.Habits.CatalogInputs;
using static HT.UnitTests.Fakes.HabitSamples;

namespace HT.UnitTests.Application.Suggestions;

/// <summary>
/// US3 (FR-012, FR-013, FR-016, US3-AS1, AS5 to AS11, AC-040): <see cref="SuggestionReviewService"/>'s three decisions
/// over the fakes. Slice 2's field outcomes with their texts and positions, the name taken before and from the store,
/// not waiting before and from the store, the optional reason, FR-016's check order, no store write on any refusal, the
/// command the store gets with the clock's instant, and the new catalog habit's identifier. Each test owns its world and
/// its clock.
/// </summary>
public sealed class SuggestionDecisionTests
{
    private static readonly DateTimeOffset Sent = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset DecisionTime = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
    private static readonly AccountId Sender = new(Guid.NewGuid());

    private readonly FakeCustomHabitStore _customHabits = new();
    private readonly FakeHabitSuggestionStore _suggestions;
    private readonly FakeCatalogHabitStore _catalog = new();
    private readonly FakeAccountStore _accounts = new();
    private readonly FakeTimeProvider _clock = new(DecisionTime);

    public SuggestionDecisionTests()
    {
        _suggestions = new FakeHabitSuggestionStore(_customHabits);
        _suggestions.SetSender(Sender, "Bohdan");
    }

    private SuggestionReviewService Service =>
        new(_suggestions, _catalog, _accounts, _clock, InstallationTimeZone.From(null));

    private static readonly SuggestedStartingGoalFields Valid = Count(20, "pages", 3, SchedulePeriod.Week);

    private static CatalogHabitInput ColdShowers(params (SuggestedStartingGoalFields Fields, bool IsMarked)[] goals) =>
        Input("Cold showers", Category.Body, Intent.Build, "droplet", "At least 1 minute of cold water.", goals);

    private HabitSuggestionId Waiting() =>
        _suggestions.SeedWaiting(Sender, new HabitId(Guid.NewGuid()),
            Definition("Cold shower", Category.Body, Intent.Build, "droplet", "At least 1 minute of cold water."), Sent);

    private HabitSuggestionId Decided() =>
        _suggestions.SeedDecided(Sender, null, Definition("Cold shower", Category.Body), Sent,
            HabitSuggestionDecision.Rejected, Sent.AddHours(1));

    private Task<SuggestionDecisionResult> Approve(HabitSuggestionId id, CatalogHabitInput input, ActingUser? user = null) =>
        Service.ApproveAsync(user ?? Administrator, id, input, CancellationToken.None);

    private Task<SuggestionDecisionResult> SaveAsDraft(HabitSuggestionId id, CatalogHabitInput input, ActingUser? user = null) =>
        Service.SaveAsDraftAsync(user ?? Administrator, id, input, CancellationToken.None);

    private Task<SuggestionRejectResult> Reject(HabitSuggestionId id, string? reason, ActingUser? user = null) =>
        Service.RejectAsync(user ?? Administrator, id, reason, CancellationToken.None);

    private void AssertStillWaiting(HabitSuggestionId id)
    {
        Assert.Equal(HabitSuggestionState.Waiting, Assert.Single(_suggestions.Suggestions, s => s.Id == id).State);
        Assert.Empty(_suggestions.Decisions);
    }

    [Fact]
    public async Task US3_AS1_approve_gives_Published_with_the_new_catalog_habit_and_a_command_with_the_checked_fields()
    {
        var id = Waiting();

        var result = await Approve(id, ColdShowers((YesNo(1, SchedulePeriod.Day), true)));

        Assert.Equal((SuggestionDecisionOutcome.Published, (string?)null, (int?)null), (result.Outcome, result.Message, result.Position));
        var decision = Assert.Single(_suggestions.Decisions);
        Assert.Equal(id, decision.Suggestion);
        Assert.Equal(DecisionTime, decision.DecidedAt);
        Assert.NotNull(result.CatalogHabitId);
        Assert.Equal(decision.CatalogHabit, result.CatalogHabitId);
        Assert.Equal(HabitSuggestionDecision.Published, decision.Command.Decision);
        Assert.Equal(
            ("Cold showers", "At least 1 minute of cold water.", Category.Body, Intent.Build, "droplet"),
            (decision.Command.Definition!.Name.Value, decision.Command.Definition.Description, decision.Command.Definition.Category,
                decision.Command.Definition.Intent, decision.Command.Definition.Icon.Name));
        Assert.Null(decision.Command.Reason);
        AssertOnceADayMarked(decision.Command.SuggestedStartingGoals!);
        Assert.Equal(HabitSuggestionState.Published, Assert.Single(_suggestions.Suggestions).State);
    }

    [Fact]
    public async Task US3_AS5_save_as_draft_gives_SavedAsDraft_with_the_new_catalog_habit_and_a_draft_command()
    {
        var id = Waiting();

        var result = await SaveAsDraft(id, ColdShowers((YesNo(1, SchedulePeriod.Day), true)));

        Assert.Equal((SuggestionDecisionOutcome.SavedAsDraft, (string?)null, (int?)null), (result.Outcome, result.Message, result.Position));
        var decision = Assert.Single(_suggestions.Decisions);
        Assert.Equal(DecisionTime, decision.DecidedAt);
        Assert.NotNull(result.CatalogHabitId);
        Assert.Equal(decision.CatalogHabit, result.CatalogHabitId);
        Assert.Equal(HabitSuggestionDecision.SavedAsDraft, decision.Command.Decision);
        Assert.Equal("Cold showers", decision.Command.Definition!.Name.Value);
        Assert.Null(decision.Command.Reason);
        AssertOnceADayMarked(decision.Command.SuggestedStartingGoals!);
        Assert.Equal(HabitSuggestionState.SavedAsDraft, Assert.Single(_suggestions.Suggestions).State);
    }

    private static void AssertOnceADayMarked(SuggestedStartingGoals goals)
    {
        var expected = Assert.Single(HabitSamples.Goals(0, YesNo(1, SchedulePeriod.Day)).Items);
        var goal = Assert.Single(goals.Items);
        Assert.Equal(0, goals.MarkedIndex);
        Assert.Equal(
            (expected.BuildOrReduce, expected.Measurement, expected.Amount, expected.CountUnit, expected.DurationUnit,
                expected.Schedule.Kind, expected.Schedule.Times, expected.Schedule.Period, expected.Schedule.Days.Count),
            (goal.BuildOrReduce, goal.Measurement, goal.Amount, goal.CountUnit, goal.DurationUnit,
                goal.Schedule.Kind, goal.Schedule.Times, goal.Schedule.Period, goal.Schedule.Days.Count));
        Assert.Equal((Measurement.YesNo, ScheduleKind.Times, 1, SchedulePeriod.Day), (goal.Measurement, goal.Schedule.Kind, goal.Schedule.Times, goal.Schedule.Period));
    }

    [Fact]
    public async Task Approve_with_no_suggested_starting_goal_sends_an_empty_list()
    {
        var id = Waiting();

        var result = await Approve(id, ColdShowers());

        Assert.Equal(SuggestionDecisionOutcome.Published, result.Outcome);
        var goals = Assert.Single(_suggestions.Decisions).Command.SuggestedStartingGoals!;
        Assert.Empty(goals.Items);
        Assert.Null(goals.MarkedIndex);
    }

    [Fact]
    public async Task US3_AS6_reject_with_a_reason_gives_Rejected_with_the_trimmed_reason_only()
    {
        var id = Waiting();

        var result = await Reject(id, "  Too close to Swimming.  ");

        Assert.Equal((SuggestionRejectOutcome.Rejected, (string?)null), (result.Outcome, result.Message));
        var decision = Assert.Single(_suggestions.Decisions);
        Assert.Equal(DecisionTime, decision.DecidedAt);
        Assert.Null(decision.CatalogHabit);
        Assert.Equal(HabitSuggestionDecision.Rejected, decision.Command.Decision);
        Assert.Equal("Too close to Swimming.", decision.Command.Reason?.Value);
        Assert.Null(decision.Command.Definition);
        Assert.Null(decision.Command.SuggestedStartingGoals);
        var stored = Assert.Single(_suggestions.Suggestions);
        Assert.Equal((HabitSuggestionState.Rejected, "Too close to Swimming."), (stored.State, stored.Reason));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task US3_AS7_reject_without_a_reason_stores_no_reason(string? reason)
    {
        var id = Waiting();

        var result = await Reject(id, reason);

        Assert.Equal(SuggestionRejectOutcome.Rejected, result.Outcome);
        Assert.Null(Assert.Single(_suggestions.Decisions).Command.Reason);
    }

    [Fact]
    public async Task US3_AS8_a_reason_of_500_is_accepted_and_501_is_ReasonTooLong_with_no_write()
    {
        var accepted = Waiting();
        var refused = _suggestions.SeedWaiting(Sender, null, Definition("Other", Category.Body), Sent);

        var ok = await Reject(accepted, new string('r', 500));
        var tooLong = await Reject(refused, new string('r', 501));

        Assert.Equal(SuggestionRejectOutcome.Rejected, ok.Outcome);
        Assert.Equal(500, Assert.Single(_suggestions.Decisions).Command.Reason!.Value.Value.Length);
        Assert.Equal((SuggestionRejectOutcome.ReasonTooLong, "The reason can have at most 500 characters."), (tooLong.Outcome, tooLong.Message));
        Assert.Equal(HabitSuggestionState.Waiting, Assert.Single(_suggestions.Suggestions, s => s.Id == refused).State);
        Assert.Equal(1, _suggestions.DecideCalls);
    }

    public static TheoryData<CatalogHabitInput, SuggestionDecisionOutcome, string, int?> FieldRefusals => new()
    {
        { Input("   ", Category.Body), SuggestionDecisionOutcome.NameMissing, "Enter a name.", null },
        { Input(new string('x', 61), Category.Body), SuggestionDecisionOutcome.NameTooLong, "The name can have at most 60 characters.", null },
        { Input("Cold showers", description: new string('t', 501)), SuggestionDecisionOutcome.DescriptionTooLong, "The description can have at most 500 characters.", null },
        { Input("Cold showers", category: null), SuggestionDecisionOutcome.CategoryMissing, "Choose a category.", null },
        { Input("Cold showers", intent: null), SuggestionDecisionOutcome.IntentMissing, "Choose Build or Reduce.", null },
        { Input("Cold showers", icon: null), SuggestionDecisionOutcome.IconMissing, "Choose an icon.", null },
        {
            Input("Cold showers", goals: Enumerable.Range(0, 6).Select(i => (Valid, i == 0)).ToArray()),
            SuggestionDecisionOutcome.TooManySuggestedStartingGoals, "A habit can have at most 5 suggested starting goals.", null
        },
        {
            Input("Cold showers", goals: [(Valid, true), (Valid, true)]),
            SuggestionDecisionOutcome.SuggestedStartingGoalNotMarked, "Mark one suggested starting goal for the card.", null
        },
        {
            Input("Cold showers", goals: [(Valid, false), (Valid, false)]),
            SuggestionDecisionOutcome.SuggestedStartingGoalNotMarked, "Mark one suggested starting goal for the card.", null
        },
        {
            Input("Cold showers", goals: [(Valid, true), (YesNo(1, SchedulePeriod.Day) with { Amount = 1 }, false)]),
            SuggestionDecisionOutcome.YesNoHasAmountOrUnit, "A yes/no suggested starting goal has no amount or unit.", 2
        },
        {
            Input("Cold showers", goals: [(Valid, false), (Valid, false), (Valid with { Period = null }, true)]),
            SuggestionDecisionOutcome.PeriodMissing, "Choose per day or per week.", 3
        },
    };

    [Theory]
    [MemberData(nameof(FieldRefusals))]
    public async Task US3_AS9_each_field_refusal_of_approve_and_save_as_draft_has_its_text_and_position_and_writes_nothing(
        CatalogHabitInput input, SuggestionDecisionOutcome outcome, string message, int? position)
    {
        var id = Waiting();

        var approve = await Approve(id, input);
        var draft = await SaveAsDraft(id, input);

        foreach (var result in new[] { approve, draft })
        {
            Assert.Equal((outcome, message, position), (result.Outcome, result.Message, result.Position));
            Assert.Null(result.CatalogHabitId);
        }

        Assert.Equal(0, _suggestions.DecideCalls);
        AssertStillWaiting(id);
    }

    [Theory]
    [InlineData(CatalogHabitState.Draft)]
    [InlineData(CatalogHabitState.Published)]
    [InlineData(CatalogHabitState.Unpublished)]
    public async Task US3_AS10_a_name_taken_in_any_state_ignoring_case_is_NameTaken_with_no_write(CatalogHabitState state)
    {
        _catalog.Add(Catalog("Cold Showers", state));
        var id = Waiting();

        var approve = await Approve(id, Input(" cold showers ", Category.Body));
        var draft = await SaveAsDraft(id, Input("COLD SHOWERS", Category.Body));

        foreach (var result in new[] { approve, draft })
        {
            Assert.Equal(
                (SuggestionDecisionOutcome.NameTaken, "A catalog habit with this name already exists.", (int?)null, (HabitId?)null),
                (result.Outcome, result.Message, result.Position, result.CatalogHabitId));
        }

        Assert.Equal(0, _suggestions.DecideCalls);
        AssertStillWaiting(id);
    }

    [Fact]
    public async Task A_name_taken_in_the_store_a_lost_race_is_NameTaken_and_the_suggestion_stays_waiting()
    {
        var id = Waiting();
        _suggestions.RefuseNameOnNextDecide();

        var result = await Approve(id, ColdShowers());

        Assert.Equal((SuggestionDecisionOutcome.NameTaken, "A catalog habit with this name already exists."), (result.Outcome, result.Message));
        Assert.Null(result.CatalogHabitId);
        Assert.Equal(1, _suggestions.DecideCalls);
        AssertStillWaiting(id);
    }

    [Fact]
    public async Task HP010_a_rival_decision_stored_before_the_name_read_is_NotWaiting_not_NameTaken()
    {
        // The rival stores its catalog habit and decides the suggestion in one transaction; here it lands after this
        // decision's waiting read and before its name read, so the name is taken by the rival's own habit.
        var id = Waiting();
        var rival = Catalog("Cold showers", CatalogHabitState.Draft);
        _catalog.BeforeNextNameKeyRead = () =>
        {
            _catalog.Add(rival);
            _suggestions.TryDecideAsync(
                    id, SuggestionDecisionCommand.SaveAsDraft(rival.Definition, rival.SuggestedStartingGoals), Sent, CancellationToken.None)
                .GetAwaiter().GetResult();
        };

        var result = await Approve(id, ColdShowers());

        Assert.Equal(
            (SuggestionDecisionOutcome.NotWaiting, "This suggestion is not waiting for review.", (HabitId?)null),
            (result.Outcome, result.Message, result.CatalogHabitId));
        Assert.Equal(1, _suggestions.DecideCalls);
        Assert.Equal(HabitSuggestionState.SavedAsDraft, Assert.Single(_suggestions.Suggestions).State);
    }

    [Fact]
    public async Task US3_AS11_a_decided_or_unknown_suggestion_is_NotWaiting_for_every_decision_with_no_write()
    {
        var decided = Decided();
        var unknown = new HabitSuggestionId(Guid.NewGuid());

        foreach (var id in new[] { decided, unknown })
        {
            var approve = await Approve(id, ColdShowers());
            var draft = await SaveAsDraft(id, ColdShowers());
            var reject = await Reject(id, null);

            Assert.Equal((SuggestionDecisionOutcome.NotWaiting, "This suggestion is not waiting for review."), (approve.Outcome, approve.Message));
            Assert.Null(approve.CatalogHabitId);
            Assert.Equal((SuggestionDecisionOutcome.NotWaiting, "This suggestion is not waiting for review."), (draft.Outcome, draft.Message));
            Assert.Equal((SuggestionRejectOutcome.NotWaiting, "This suggestion is not waiting for review."), (reject.Outcome, reject.Message));
        }

        Assert.Equal(0, _suggestions.DecideCalls);
        Assert.Empty(_suggestions.Decisions);
    }

    [Fact]
    public async Task A_suggestion_decided_in_between_is_NotWaiting_from_the_store()
    {
        var forApprove = Waiting();
        var forReject = _suggestions.SeedWaiting(Sender, null, Definition("Other", Category.Body), Sent);

        _suggestions.BeforeNextWrite = () => _suggestions
            .TryDecideAsync(forApprove, SuggestionDecisionCommand.Reject(null), Sent.AddHours(2), CancellationToken.None).GetAwaiter().GetResult();
        var approve = await Approve(forApprove, ColdShowers());
        _suggestions.BeforeNextWrite = () => _suggestions
            .TryDecideAsync(forReject, SuggestionDecisionCommand.Reject(null), Sent.AddHours(2), CancellationToken.None).GetAwaiter().GetResult();
        var reject = await Reject(forReject, "Late.");

        Assert.Equal((SuggestionDecisionOutcome.NotWaiting, "This suggestion is not waiting for review."), (approve.Outcome, approve.Message));
        Assert.Null(approve.CatalogHabitId);
        Assert.Equal((SuggestionRejectOutcome.NotWaiting, "This suggestion is not waiting for review."), (reject.Outcome, reject.Message));
        Assert.All(_suggestions.Decisions, d => Assert.Equal(Sent.AddHours(2), d.DecidedAt));
        Assert.Equal(2, _suggestions.Decisions.Count);
    }

    [Fact]
    public async Task A_suggestion_deleted_with_its_habit_in_between_is_NotWaiting_from_the_store()
    {
        var habit = _customHabits.Add(Sender, Definition("Cold shower", Category.Body));
        var id = _suggestions.SeedWaiting(Sender, habit.Id, habit.Definition, Sent);
        _suggestions.BeforeNextWrite = () => _customHabits.DeleteAsync(Sender, habit.Id, CancellationToken.None).GetAwaiter().GetResult();

        var result = await Approve(id, ColdShowers());

        Assert.Equal(SuggestionDecisionOutcome.NotWaiting, result.Outcome);
        Assert.Empty(_suggestions.Suggestions);
        Assert.Empty(_suggestions.Decisions);
    }

    public static TheoryData<string, string> AccessRefusals => new()
    {
        { "registered", "Only administrators can manage the catalog." },
        { "anonymous", "You are not signed in." },
    };

    [Theory]
    [MemberData(nameof(AccessRefusals))]
    public async Task US3_FR016_a_registered_user_and_an_anonymous_visitor_are_refused_by_every_decision_with_no_store_call(string who, string text)
    {
        var user = who == "registered" ? RegisteredUser : ActingUser.Anonymous;
        var registered = who == "registered";
        var id = Waiting();
        var callsBefore = _suggestions.Calls;

        var approve = await Approve(id, ColdShowers(), user);
        var draft = await SaveAsDraft(id, ColdShowers(), user);
        var reject = await Reject(id, null, user);

        var decisionOutcome = registered ? SuggestionDecisionOutcome.NotAdministrator : SuggestionDecisionOutcome.NotSignedIn;
        Assert.Equal((decisionOutcome, text, (HabitId?)null), (approve.Outcome, approve.Message, approve.CatalogHabitId));
        Assert.Equal((decisionOutcome, text, (HabitId?)null), (draft.Outcome, draft.Message, draft.CatalogHabitId));
        Assert.Equal(
            (registered ? SuggestionRejectOutcome.NotAdministrator : SuggestionRejectOutcome.NotSignedIn, text),
            (reject.Outcome, reject.Message));
        Assert.Equal(callsBefore, _suggestions.Calls);
        AssertStillWaiting(id);
    }

    [Fact]
    public async Task FR016_a_registered_user_with_a_decided_id_and_a_bad_field_gets_NotAdministrator()
    {
        var id = Decided();

        var approve = await Approve(id, Input("   "), RegisteredUser);
        var reject = await Reject(id, new string('r', 501), RegisteredUser);

        Assert.Equal(SuggestionDecisionOutcome.NotAdministrator, approve.Outcome);
        Assert.Equal(SuggestionRejectOutcome.NotAdministrator, reject.Outcome);
    }

    [Fact]
    public async Task FR016_a_decided_id_with_a_bad_field_or_a_501_character_reason_gets_NotWaiting()
    {
        _catalog.Add(Catalog("Cold showers"));
        var id = Decided();

        var badField = await Approve(id, Input("   "));
        var takenName = await SaveAsDraft(id, Input("Cold showers"));
        var longReason = await Reject(id, new string('r', 501));

        Assert.Equal(SuggestionDecisionOutcome.NotWaiting, badField.Outcome);
        Assert.Equal(SuggestionDecisionOutcome.NotWaiting, takenName.Outcome);
        Assert.Equal(SuggestionRejectOutcome.NotWaiting, longReason.Outcome);
        Assert.Equal(0, _suggestions.DecideCalls);
    }

    [Fact]
    public async Task FR016_a_bad_field_comes_before_a_taken_name()
    {
        _catalog.Add(Catalog("Cold showers"));
        var id = Waiting();

        var result = await Approve(id, Input("Cold showers", icon: null));

        Assert.Equal(SuggestionDecisionOutcome.IconMissing, result.Outcome);
    }

    [Fact]
    public async Task The_decision_instant_is_the_clocks_at_the_call()
    {
        var id = Waiting();
        var later = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        _clock.SetUtcNow(later);

        await Reject(id, null);

        Assert.Equal(later, Assert.Single(_suggestions.Decisions).DecidedAt);
        Assert.Equal(later, Assert.Single(_suggestions.Suggestions).DecidedAt);
    }
}
