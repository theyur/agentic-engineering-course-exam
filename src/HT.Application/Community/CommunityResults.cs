using HT.Application.Accounts;
using HT.Domain.Community;

namespace HT.Application.Community;

/// <summary>The outcomes of <c>CommunityService.GetParticipationAsync</c>, in check order.</summary>
public enum ParticipationReadOutcome
{
    NotSignedIn,
    NotForAdministrators,
    Found,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>
/// The result of reading one's own participation (FR-001, FR-005): the view for a registered user, or a refusal with
/// its text and no view.
/// </summary>
public sealed class ParticipationReadResult
{
    private ParticipationReadResult(ParticipationReadOutcome outcome, string? message, ParticipationView? participation)
    {
        Outcome = outcome;
        Message = message;
        Participation = participation;
    }

    public ParticipationReadOutcome Outcome { get; }

    /// <summary>The spec's text of a refusal; null for <see cref="ParticipationReadOutcome.Found"/>.</summary>
    public string? Message { get; }

    /// <summary>Set only for <see cref="ParticipationReadOutcome.Found"/>.</summary>
    public ParticipationView? Participation { get; }

    internal static ParticipationReadResult NotSignedIn { get; } =
        new(ParticipationReadOutcome.NotSignedIn, AccountTexts.NotSignedIn, null);

    internal static ParticipationReadResult NotForAdministrators { get; } =
        new(ParticipationReadOutcome.NotForAdministrators, CommunityTexts.NotForAdministrators, null);

    internal static ParticipationReadResult Found(ParticipationView participation)
    {
        ArgumentNullException.ThrowIfNull(participation);
        return new(ParticipationReadOutcome.Found, null, participation);
    }

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static ParticipationReadResult Deactivated { get; } =
        new(ParticipationReadOutcome.Deactivated, AccountTexts.Deactivated, null);
}

/// <summary>The outcomes of <c>CommunityService.SaveParticipationAsync</c>, in check order (FR-002).</summary>
public enum ParticipationSaveOutcome
{
    NotSignedIn,
    NotForAdministrators,
    NameMissing,
    NameTooLong,
    NameContainsAt,
    NameTaken,
    Saved,

    /// <summary>Slice 11 (FR-031): the acting account is deactivated.</summary>
    Deactivated,
}

/// <summary>
/// The result of saving one's own participation (FR-002, FR-003): a refusal, which changes nothing and carries no input
/// value, or <see cref="ParticipationSaveOutcome.Saved"/> with its success text.
/// </summary>
public sealed class ParticipationSaveResult
{
    private ParticipationSaveResult(ParticipationSaveOutcome outcome, string message)
    {
        Outcome = outcome;
        Message = message;
    }

    public ParticipationSaveOutcome Outcome { get; }

    /// <summary>The spec's text of a refusal, or the success text of <see cref="ParticipationSaveOutcome.Saved"/>.</summary>
    public string Message { get; }

    internal static ParticipationSaveResult NotSignedIn { get; } =
        new(ParticipationSaveOutcome.NotSignedIn, AccountTexts.NotSignedIn);

    internal static ParticipationSaveResult NotForAdministrators { get; } =
        new(ParticipationSaveOutcome.NotForAdministrators, CommunityTexts.NotForAdministrators);

    internal static ParticipationSaveResult NameTaken { get; } =
        new(ParticipationSaveOutcome.NameTaken, CommunityTexts.NameTaken);

    /// <summary>The refusal of FR-002 steps 3 to 5 for a name problem.</summary>
    internal static ParticipationSaveResult NameRefused(PublicDisplayNameProblem problem) => problem switch
    {
        PublicDisplayNameProblem.Missing => new(ParticipationSaveOutcome.NameMissing, CommunityTexts.NameMissing),
        PublicDisplayNameProblem.TooLong => new(ParticipationSaveOutcome.NameTooLong, CommunityTexts.NameTooLong),
        PublicDisplayNameProblem.ContainsAt => new(ParticipationSaveOutcome.NameContainsAt, CommunityTexts.NameContainsAt),
        _ => throw new ArgumentOutOfRangeException(nameof(problem), "The name problem is not defined."),
    };

    /// <summary>The success: "You take part in community comparison." on, "You no longer take part. …" off.</summary>
    internal static ParticipationSaveResult Saved(bool takesPart) =>
        new(ParticipationSaveOutcome.Saved, takesPart ? CommunityTexts.TakingPart : CommunityTexts.NoLongerTakingPart);

    /// <summary>Slice 11 (FR-031): "This account is deactivated.".</summary>
    internal static ParticipationSaveResult Deactivated { get; } =
        new(ParticipationSaveOutcome.Deactivated, AccountTexts.Deactivated);
}

/// <summary>The outcomes of <c>CommunityService.GetCatalogHabitPerformanceAsync</c>.</summary>
public enum CatalogHabitPerformanceOutcome
{
    NotFound,
    Found,
}

/// <summary>
/// The result of reading one catalog habit's performance (FR-012): its entry for a Published catalog habit, or "This
/// catalog habit does not exist." for anything else, the same for every audience.
/// </summary>
public sealed class CatalogHabitPerformanceResult
{
    private CatalogHabitPerformanceResult(
        CatalogHabitPerformanceOutcome outcome, string? message, CatalogHabitPerformanceView? performance)
    {
        Outcome = outcome;
        Message = message;
        Performance = performance;
    }

    public CatalogHabitPerformanceOutcome Outcome { get; }

    /// <summary>The spec's text for <see cref="CatalogHabitPerformanceOutcome.NotFound"/>; null for Found.</summary>
    public string? Message { get; }

    /// <summary>Set only for <see cref="CatalogHabitPerformanceOutcome.Found"/>.</summary>
    public CatalogHabitPerformanceView? Performance { get; }

    internal static CatalogHabitPerformanceResult NotFound { get; } =
        new(CatalogHabitPerformanceOutcome.NotFound, CommunityTexts.CatalogHabitNotFound, null);

    internal static CatalogHabitPerformanceResult Found(CatalogHabitPerformanceView performance)
    {
        ArgumentNullException.ThrowIfNull(performance);
        return new(CatalogHabitPerformanceOutcome.Found, null, performance);
    }
}

/// <summary>
/// The one outcome of the four community view reads that cannot fail (<c>GetBandsAsync</c>,
/// <c>GetBandSummaryAsync</c>, <c>GetCatalogHabitPerformanceListAsync</c>, <c>GetCommunityAsync</c>), as
/// <see cref="Habits.HomePreviewOutcome"/>.
/// </summary>
public enum CommunityViewOutcome
{
    Found,
}

/// <summary>The four Consistency Bands (FR-006 to FR-009), the same for every audience (FR-011).</summary>
public sealed class CommunityBandsResult
{
    private CommunityBandsResult(CommunityBandsView bands) => Bands = bands;

    public CommunityViewOutcome Outcome => CommunityViewOutcome.Found;

    /// <summary>Always null: the read has no refusal and the spec gives its success no text.</summary>
    public string? Message => null;

    public CommunityBandsView Bands { get; }

    internal static CommunityBandsResult Found(CommunityBandsView bands)
    {
        ArgumentNullException.ThrowIfNull(bands);
        return new(bands);
    }
}

/// <summary>The band summary (FR-010), the same for every audience (FR-011).</summary>
public sealed class BandSummaryResult
{
    private BandSummaryResult(BandSummaryView summary) => Summary = summary;

    public CommunityViewOutcome Outcome => CommunityViewOutcome.Found;

    /// <summary>Always null: the read has no refusal and the spec gives its success no text.</summary>
    public string? Message => null;

    public BandSummaryView Summary { get; }

    internal static BandSummaryResult Found(BandSummaryView summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        return new(summary);
    }
}

/// <summary>
/// The catalog habit performance list (FR-012 to FR-015): one entry per Published catalog habit in name order, the same
/// for every audience (FR-011).
/// </summary>
public sealed class CatalogHabitPerformanceListResult
{
    private CatalogHabitPerformanceListResult(IReadOnlyList<CatalogHabitPerformanceView> performance) =>
        Performance = performance;

    public CommunityViewOutcome Outcome => CommunityViewOutcome.Found;

    /// <summary>Always null: the read has no refusal and the spec gives its success no text.</summary>
    public string? Message => null;

    public IReadOnlyList<CatalogHabitPerformanceView> Performance { get; }

    internal static CatalogHabitPerformanceListResult Found(IReadOnlyList<CatalogHabitPerformanceView> performance)
    {
        ArgumentNullException.ThrowIfNull(performance);
        return new(performance);
    }
}

/// <summary>The Community page's view (HP-002): bands, summary and performance list from one read (FR-011).</summary>
public sealed class CommunityResult
{
    private CommunityResult(CommunityView community) => Community = community;

    public CommunityViewOutcome Outcome => CommunityViewOutcome.Found;

    /// <summary>Always null: the read has no refusal and the spec gives its success no text.</summary>
    public string? Message => null;

    public CommunityView Community { get; }

    internal static CommunityResult Found(CommunityView community)
    {
        ArgumentNullException.ThrowIfNull(community);
        return new(community);
    }
}
