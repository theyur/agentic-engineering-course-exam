using HT.Application.Suggestions;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Application.Operator;

/// <summary>
/// The demo data of demo suggestion loading (slice 10 FR-030, research R-09, ADR 0032): the three accounts
/// <c>demo16@example.com</c> ("Demo Hana"), <c>demo17@example.com</c> (no account name) and <c>demo18@example.com</c>
/// ("Demo Ivo"), each with two custom habits, one with a waiting suggestion and one with a decided one, dated relative to
/// the run time T: "T − k days" is <c>T.AddDays(-k)</c>, the instant exactly k days before T. The custom habits have no
/// goals. Pure: the data depends only on the instant passed in. The smoke check takes its expected Tags, queue and
/// decisions from here (HP-009), with the words of <see cref="SuggestionTexts"/>, so no expected text is typed twice.
/// </summary>
public static class DemoSuggestions
{
    /// <summary>The first demo suggester account, "Demo Hana", the sender of "Cold shower" (smoke check 11).</summary>
    public const string FirstEmail = "demo16@example.com";

    private const string SecondEmail = "demo17@example.com";
    private const string ThirdEmail = "demo18@example.com";

    private const string HanaName = "Demo Hana";
    private const string IvoName = "Demo Ivo";

    private const string ColdShower = "Cold shower";
    private const string StretchBreaks = "Stretch breaks";
    private const string GratitudeNotes = "Gratitude notes";
    private const string PlantCare = "Plant care";
    private const string NoPhoneInBed = "No phone in bed";
    private const string NightJogging = "Night jogging";

    private const string ColdShowerMessage = "Many of my friends try this; it would be good to have it ready.";
    private const string StretchBreaksMessage = "Useful for anyone who works at a desk.";
    private const string NightJoggingReason = "Too close to Walking.";

    /// <summary>The three demo emails of FR-030, in creation order: <c>demo16@example.com</c> to <c>demo18@example.com</c>.</summary>
    public static IReadOnlyList<string> Emails { get; } = [FirstEmail, SecondEmail, ThirdEmail];

    /// <summary>
    /// Per demo email, each custom habit's name with the suggestion Tag its owner sees and the reason under a "Not
    /// accepted" Tag, in creation order (FR-030, US5-AS5; smoke check 11 part 2).
    /// </summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<(string Habit, string Tag, string? Reason)>> ExpectedTags { get; } =
        new Dictionary<string, IReadOnlyList<(string Habit, string Tag, string? Reason)>>(StringComparer.Ordinal)
        {
            [FirstEmail] = [(ColdShower, SuggestionTexts.Suggested, null), (StretchBreaks, SuggestionTexts.PublishedInCatalog, null)],
            [SecondEmail] = [(GratitudeNotes, SuggestionTexts.Suggested, null), (PlantCare, SuggestionTexts.Accepted, null)],
            [ThirdEmail] = [(NoPhoneInBed, SuggestionTexts.Suggested, null), (NightJogging, SuggestionTexts.NotAccepted, NightJoggingReason)],
        };

    /// <summary>
    /// The waiting suggestions, oldest first, each with its sender (the account name, or the email when there is none)
    /// and its message (FR-030, US5-AS2; smoke check 11 part 3).
    /// </summary>
    public static IReadOnlyList<(string Habit, string Sender, string? Message)> ExpectedQueue { get; } =
    [
        (NoPhoneInBed, IvoName, null),
        (GratitudeNotes, SecondEmail, null),
        (ColdShower, HanaName, ColdShowerMessage),
    ];

    /// <summary>
    /// The decided suggestions, latest decision first, each with its decision word and its reason (FR-030, US5-AS3; smoke
    /// check 11 part 3).
    /// </summary>
    public static IReadOnlyList<(string Habit, string Decision, string? Reason)> ExpectedDecided { get; } =
    [
        (NightJogging, SuggestionTexts.NotAccepted, NightJoggingReason),
        (PlantCare, SuggestionTexts.Accepted, null),
        (StretchBreaks, SuggestionTexts.PublishedInCatalog, null),
    ];

    /// <summary>The three accounts of FR-030 for the run time <paramref name="runTime"/>, in the order of <see cref="Emails"/>.</summary>
    public static IReadOnlyList<DemoSuggesterAccount> For(DateTimeOffset runTime)
    {
        DateTimeOffset DaysBefore(int days) => runTime.AddDays(-days);

        return
        [
            new DemoSuggesterAccount(FirstEmail, HanaName,
            [
                new(Habit(ColdShower, "At least 1 minute of cold water at the end of a shower.", Category.Body, Intent.Build, "droplet"),
                    Waiting(DaysBefore(1), ColdShowerMessage)),
                new(Habit(StretchBreaks, "A few minutes of stretching after each hour at a desk.", Category.Body, Intent.Build, "person-standing"),
                    Decided(DaysBefore(10), StretchBreaksMessage, HabitSuggestionDecision.Published, DaysBefore(9), null)),
            ]),
            new DemoSuggesterAccount(SecondEmail, null,
            [
                new(Habit(GratitudeNotes, "Write down three things you are grateful for.", Category.Mind, Intent.Build, "pen-line"),
                    Waiting(DaysBefore(2), null)),
                new(Habit(PlantCare, null, Category.Home, Intent.Build, "sprout"),
                    Decided(DaysBefore(8), null, HabitSuggestionDecision.SavedAsDraft, DaysBefore(7), null)),
            ]),
            new DemoSuggesterAccount(ThirdEmail, IvoName,
            [
                new(Habit(NoPhoneInBed, "Leave the phone outside the bedroom at night.", Category.Health, Intent.Reduce, "smartphone"),
                    Waiting(DaysBefore(3), null)),
                new(Habit(NightJogging, "A short run after dark.", Category.Body, Intent.Build, "footprints"),
                    Decided(DaysBefore(6), null, HabitSuggestionDecision.Rejected, DaysBefore(5), NightJoggingReason)),
            ]),
        ];
    }

    private static DemoSuggestion Waiting(DateTimeOffset sentAt, string? message) =>
        new(sentAt, MessageOf(message), null, null, null);

    private static DemoSuggestion Decided(
        DateTimeOffset sentAt, string? message, HabitSuggestionDecision decision, DateTimeOffset decidedAt, string? reason) =>
        new(sentAt, MessageOf(message), decision, decidedAt, ReasonOf(reason));

    private static HabitDefinition Habit(string name, string? description, Category category, Intent intent, string icon) =>
        HabitDefinition.TryCreate(name, description, category, intent, icon, out var definition, out _)
            ? definition
            : throw new InvalidOperationException("A demo suggested habit fails the habit checks.");

    private static SuggestionMessage? MessageOf(string? text) =>
        SuggestionMessage.TryCreate(text, out var message, out _)
            ? message
            : throw new InvalidOperationException("A demo suggestion message fails the message checks.");

    private static RejectReason? ReasonOf(string? text) =>
        RejectReason.TryCreate(text, out var reason, out _)
            ? reason
            : throw new InvalidOperationException("A demo rejection reason fails the reason checks.");
}
