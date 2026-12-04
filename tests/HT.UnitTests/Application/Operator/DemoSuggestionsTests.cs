using HT.Application.Operator;
using HT.Application.Suggestions;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.UnitTests.Application.Operator;

/// <summary>
/// Slice 10 FR-030, US5, research R-09: <see cref="DemoSuggestions.For"/> gives FR-030's table exactly, with every date
/// "T − k days" as the instant exactly k days before the run time T, and its smoke-check members agree with it. The
/// expected instants are worked out by hand from the spec's table.
/// </summary>
public sealed class DemoSuggestionsTests
{
    private const string ColdShowerMessage = "Many of my friends try this; it would be good to have it ready.";
    private const string StretchBreaksMessage = "Useful for anyone who works at a desk.";
    private const string Reason = "Too close to Walking.";

    /// <summary>FR-030's example run time T.</summary>
    private static readonly DateTimeOffset RunTime = new(2026, 12, 4, 8, 0, 0, TimeSpan.Zero);

    /// <summary>A run time whose earlier dates fall in the previous month and year.</summary>
    private static readonly DateTimeOffset NewYearRunTime = new(2027, 1, 4, 6, 30, 0, TimeSpan.Zero);

    [Fact]
    public void FR_030_the_emails_are_demo16_to_demo18_in_order_and_the_first_is_demo16()
    {
        Assert.Equal("demo16@example.com", DemoSuggestions.FirstEmail);
        Assert.Equal(["demo16@example.com", "demo17@example.com", "demo18@example.com"], DemoSuggestions.Emails);
        Assert.Equal(DemoSuggestions.Emails, DemoSuggestions.For(RunTime).Select(a => a.Email));
    }

    [Fact]
    public void FR_030_the_accounts_have_the_names_Demo_Hana_none_and_Demo_Ivo()
    {
        Assert.Equal(["Demo Hana", null, "Demo Ivo"], DemoSuggestions.For(RunTime).Select(a => a.Name));
    }

    [Fact]
    public void FR_030_the_habits_have_the_tables_names_categories_intents_icons_and_descriptions()
    {
        var habits = DemoSuggestions.For(RunTime)
            .Select(a => a.Habits.Select(h => (h.Habit.Name.Value, h.Habit.Category, h.Habit.Intent, h.Habit.Icon.Name, h.Habit.Description)).ToArray())
            .ToArray();

        Assert.Equal(
            [
                [
                    ("Cold shower", Category.Body, Intent.Build, "droplet", (string?)"At least 1 minute of cold water at the end of a shower."),
                    ("Stretch breaks", Category.Body, Intent.Build, "person-standing", "A few minutes of stretching after each hour at a desk."),
                ],
                [
                    ("Gratitude notes", Category.Mind, Intent.Build, "pen-line", "Write down three things you are grateful for."),
                    ("Plant care", Category.Home, Intent.Build, "sprout", null),
                ],
                [
                    ("No phone in bed", Category.Health, Intent.Reduce, "smartphone", "Leave the phone outside the bedroom at night."),
                    ("Night jogging", Category.Body, Intent.Build, "footprints", "A short run after dark."),
                ],
            ],
            habits);
    }

    [Fact]
    public void FR_030_at_4_December_08_00_UTC_the_suggestions_have_the_tables_dates_messages_decisions_and_reason()
    {
        Assert.Equal(
            [
                (At(2026, 12, 3), ColdShowerMessage, null, null, null),
                (At(2026, 11, 24), StretchBreaksMessage, HabitSuggestionDecision.Published, At(2026, 11, 25), null),
                (At(2026, 12, 2), null, null, null, null),
                (At(2026, 11, 26), null, HabitSuggestionDecision.SavedAsDraft, At(2026, 11, 27), null),
                (At(2026, 12, 1), null, null, null, null),
                (At(2026, 11, 28), null, HabitSuggestionDecision.Rejected, At(2026, 11, 29), Reason),
            ],
            SuggestionsOf(RunTime));

        static DateTimeOffset At(int year, int month, int day) => new(year, month, day, 8, 0, 0, TimeSpan.Zero);
    }

    [Fact]
    public void FR_030_across_a_month_and_year_end_every_date_is_exactly_k_days_before_the_run_time()
    {
        Assert.Equal(
            [
                (At(2027, 1, 3), ColdShowerMessage, null, null, null),
                (At(2026, 12, 25), StretchBreaksMessage, HabitSuggestionDecision.Published, At(2026, 12, 26), null),
                (At(2027, 1, 2), null, null, null, null),
                (At(2026, 12, 27), null, HabitSuggestionDecision.SavedAsDraft, At(2026, 12, 28), null),
                (At(2027, 1, 1), null, null, null, null),
                (At(2026, 12, 29), null, HabitSuggestionDecision.Rejected, At(2026, 12, 30), Reason),
            ],
            SuggestionsOf(NewYearRunTime));

        static DateTimeOffset At(int year, int month, int day) => new(year, month, day, 6, 30, 0, TimeSpan.Zero);
    }

    [Fact]
    public void Every_habit_passes_the_habit_checks_and_every_message_and_the_reason_pass_their_checks_unchanged()
    {
        var habits = DemoSuggestions.For(RunTime).SelectMany(a => a.Habits).ToList();

        Assert.Equal(6, habits.Count);
        Assert.All(habits, h =>
        {
            var d = h.Habit;
            Assert.True(HabitDefinition.TryCreate(d.Name.Value, d.Description, d.Category, d.Intent, d.Icon.Name, out var again, out var problem));
            Assert.Equal(HabitFieldProblem.None, problem);
            Assert.Equal((d.Name, d.Description, d.Category, d.Intent, d.Icon), (again.Name, again.Description, again.Category, again.Intent, again.Icon));
            Assert.True(SuggestionMessage.TryCreate(h.Suggestion.Message?.Value, out var message, out _));
            Assert.Equal(h.Suggestion.Message, message);
            Assert.True(RejectReason.TryCreate(h.Suggestion.Reason?.Value, out var reason, out _));
            Assert.Equal(h.Suggestion.Reason, reason);
        });
        Assert.Equal(2, habits.Count(h => h.Suggestion.Message is not null));
        Assert.Single(habits, h => h.Suggestion.Reason is not null);
    }

    [Fact]
    public void US5_AS5_each_habits_state_from_its_suggestion_as_a_fact_is_ExpectedTags_with_the_words_of_SuggestionTexts()
    {
        var order = 0L;
        foreach (var account in DemoSuggestions.For(RunTime))
        {
            var tags = account.Habits.Select(h =>
            {
                var state = h.Suggestion.Decision switch
                {
                    null => HabitSuggestionState.Waiting,
                    HabitSuggestionDecision.Published => HabitSuggestionState.Published,
                    HabitSuggestionDecision.SavedAsDraft => HabitSuggestionState.SavedAsDraft,
                    _ => HabitSuggestionState.Rejected,
                };
                var fact = new HabitSuggestionFact(state, h.Suggestion.DecidedAt, h.Suggestion.DecidedAt is null ? null : ++order, h.Suggestion.Reason?.Value);
                var status = HabitSuggestionStatus.Of([fact])!;
                return (h.Habit.Name.Value, SuggestionTexts.StatusText(status.Kind), status.Reason);
            });

            Assert.Equal(DemoSuggestions.ExpectedTags[account.Email], tags);
        }

        Assert.Equal(DemoSuggestions.Emails, DemoSuggestions.ExpectedTags.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(
            [
                ("Cold shower", "Suggested", (string?)null), ("Stretch breaks", "Published in catalog", null),
                ("Gratitude notes", "Suggested", null), ("Plant care", "Accepted", null),
                ("No phone in bed", "Suggested", null), ("Night jogging", "Not accepted", Reason),
            ],
            DemoSuggestions.Emails.SelectMany(e => DemoSuggestions.ExpectedTags[e]));
    }

    [Fact]
    public void US5_AS2_ExpectedQueue_is_the_waiting_suggestions_oldest_first_with_the_name_or_else_the_email_and_the_message()
    {
        var waiting = DemoSuggestions.For(RunTime)
            .SelectMany(a => a.Habits.Where(h => h.Suggestion.Decision is null).Select(h => (a, h)))
            .OrderBy(p => p.h.Suggestion.SentAt)
            .Select(p => (p.h.Habit.Name.Value, p.a.Name ?? p.a.Email, p.h.Suggestion.Message?.Value));

        Assert.Equal(waiting, DemoSuggestions.ExpectedQueue);
        Assert.Equal(
            [("No phone in bed", "Demo Ivo", (string?)null), ("Gratitude notes", "demo17@example.com", null), ("Cold shower", "Demo Hana", ColdShowerMessage)],
            DemoSuggestions.ExpectedQueue);
    }

    [Fact]
    public void US5_AS3_ExpectedDecided_is_the_decided_suggestions_latest_first_with_their_decision_words_and_the_reason()
    {
        var decided = DemoSuggestions.For(RunTime)
            .SelectMany(a => a.Habits.Where(h => h.Suggestion.Decision is not null))
            .OrderByDescending(h => h.Suggestion.DecidedAt)
            .Select(h => (h.Habit.Name.Value, SuggestionTexts.DecisionText(h.Suggestion.Decision!.Value), h.Suggestion.Reason?.Value));

        Assert.Equal(decided, DemoSuggestions.ExpectedDecided);
        Assert.Equal(
            [("Night jogging", "Not accepted", (string?)Reason), ("Plant care", "Accepted", null), ("Stretch breaks", "Published in catalog", null)],
            DemoSuggestions.ExpectedDecided);
    }

    [Fact]
    public void For_is_pure_two_calls_with_one_instant_give_equal_data()
    {
        Assert.Equal(SuggestionsOf(RunTime), SuggestionsOf(RunTime));
        Assert.Equal(
            DemoSuggestions.For(RunTime).Select(a => (a.Email, a.Name)),
            DemoSuggestions.For(NewYearRunTime).Select(a => (a.Email, a.Name)));
    }

    [Fact]
    public void A_demo_suggestion_refuses_a_decision_without_its_date_a_date_without_a_decision_an_early_decision_and_a_reason_not_on_a_rejection()
    {
        Assert.True(RejectReason.TryCreate("Not now.", out var reason, out _));

        Assert.Throws<ArgumentException>(() => new DemoSuggestion(RunTime, null, HabitSuggestionDecision.Published, null, null));
        Assert.Throws<ArgumentException>(() => new DemoSuggestion(RunTime, null, null, RunTime, null));
        Assert.Throws<ArgumentException>(() => new DemoSuggestion(RunTime, null, HabitSuggestionDecision.Rejected, RunTime.AddTicks(-1), null));
        Assert.Throws<ArgumentException>(() => new DemoSuggestion(RunTime, null, HabitSuggestionDecision.SavedAsDraft, RunTime, reason));
        Assert.Throws<ArgumentException>(() => new DemoSuggestion(RunTime, null, null, null, reason));

        var rejected = new DemoSuggestion(RunTime, null, HabitSuggestionDecision.Rejected, RunTime, reason);
        Assert.Equal((HabitSuggestionDecision?)HabitSuggestionDecision.Rejected, rejected.Decision);
        Assert.Equal(reason, rejected.Reason);
        Assert.Null(new DemoSuggestion(RunTime, null, null, null, null).Decision);
    }

    [Fact]
    public void A_demo_suggested_habit_and_a_demo_suggester_account_refuse_missing_parts()
    {
        var account = DemoSuggestions.For(RunTime)[0];
        var habit = account.Habits[0];

        Assert.Throws<ArgumentNullException>(() => new DemoSuggestedHabit(null!, habit.Suggestion));
        Assert.Throws<ArgumentNullException>(() => new DemoSuggestedHabit(habit.Habit, null!));
        Assert.Throws<ArgumentException>(() => new DemoSuggesterAccount(" ", null, [habit]));
        Assert.Throws<ArgumentNullException>(() => new DemoSuggesterAccount("demo16@example.com", null, null!));
    }

    /// <summary>Each suggestion of the six habits, in table order: sent, message, decision, decided and reason.</summary>
    private static List<(DateTimeOffset SentAt, string? Message, HabitSuggestionDecision? Decision, DateTimeOffset? DecidedAt, string? Reason)> SuggestionsOf(
        DateTimeOffset runTime) =>
        [
            .. DemoSuggestions.For(runTime)
                .SelectMany(a => a.Habits)
                .Select(h => (h.Suggestion.SentAt, h.Suggestion.Message?.Value, h.Suggestion.Decision, h.Suggestion.DecidedAt, h.Suggestion.Reason?.Value)),
        ];
}
