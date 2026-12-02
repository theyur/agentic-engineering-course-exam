using HT.Domain.Community;
using HT.Domain.Habits;

namespace HT.Application.Community;

/// <summary>
/// One Published catalog habit's performance (FR-012, FR-015, FR-017, data-model.md "Views"). With enough contributors:
/// <see cref="IsSufficient"/>, the band of the mean, the contributor count, the band label and "{n} contributors".
/// Otherwise <see cref="Band"/> and <see cref="Contributors"/> are null, <see cref="BandText"/> is "Insufficient
/// community data" and <see cref="ContributorsText"/> "fewer than 5", so a habit with no contributor and one with 1 to 4
/// give equal entries (D-7).
/// </summary>
public sealed record CatalogHabitPerformanceView(
    HabitId Habit,
    string HabitName,
    bool IsSufficient,
    ConsistencyBand? Band,
    int? Contributors,
    string BandText,
    string ContributorsText);
