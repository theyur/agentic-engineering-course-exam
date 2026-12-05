using HT.Application.Accounts;
using HT.Application.Habits;
using HT.Domain.Accounts;
using HT.Domain.Habits;
using HT.Domain.Suggestions;

namespace HT.Application.Suggestions;

/// <summary>
/// Suggest for catalog (FR-001 to FR-007): a registered user sends one of their own custom habits, with an optional
/// message, as a waiting habit suggestion. Checks in FR-007's order — signed in, not deactivated (slice 11, FR-031), not an administrator, the user's own
/// custom habit, the message — before the one store write, and passes the acting user's account as the owner of every
/// store call (constitution III). The store copies the habit at the insert (research R-04); the custom habit, its
/// goals and figures are unchanged (FR-004). Every refusal changes nothing. Logs nothing (HP-013).
/// </summary>
public sealed class HabitSuggestionService
{
    private readonly IHabitSuggestionStore _suggestions;
    private readonly ICustomHabitStore _customHabits;
    private readonly TimeProvider _clock;
    private readonly IAccountStore? _accounts;

    /// <summary>
    /// The slice 10 constructor, kept for compatibility (slice 11). A service built with it skips the deactivated check
    /// (FR-031; ADR 0034, plan Complexity Tracking): it has no account store, so a deactivated account is served as an
    /// active one. The host uses the
    /// <see cref="HabitSuggestionService(IHabitSuggestionStore, ICustomHabitStore, TimeProvider, IAccountStore)"/>
    /// constructor.
    /// </summary>
    public HabitSuggestionService(IHabitSuggestionStore suggestions, ICustomHabitStore customHabits, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(suggestions);
        ArgumentNullException.ThrowIfNull(customHabits);
        ArgumentNullException.ThrowIfNull(clock);
        _suggestions = suggestions;
        _customHabits = customHabits;
        _clock = clock;
    }

    /// <summary>
    /// Slice 11 (FR-031, research R-03): the constructor the host registers. <see cref="SuggestAsync"/> refuses a
    /// deactivated acting account with "This account is deactivated." right after "You are not signed in.", before the
    /// role check and any store call.
    /// </summary>
    public HabitSuggestionService(
        IHabitSuggestionStore suggestions, ICustomHabitStore customHabits, TimeProvider clock, IAccountStore accounts)
        : this(suggestions, customHabits, clock)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        _accounts = accounts;
    }

    /// <summary>
    /// Sends one of the acting user's custom habits for the catalog, with <paramref name="message"/> trimmed (empty
    /// means no message), dated at the clock's instant. Another user's habit, a catalog habit's identifier and an unknown
    /// identifier do not exist (FR-022 of slice 2); a habit with a waiting suggestion is refused (HP-010).
    /// </summary>
    public async Task<SuggestResult> SuggestAsync(
        ActingUser actingUser, HabitId customHabit, string? message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actingUser);
        if (actingUser.AccountId is not { } owner)
        {
            return SuggestResult.Refused(SuggestOutcome.NotSignedIn, AccountTexts.NotSignedIn);
        }

        if (_accounts is not null
            && (await ActingAccountCheck.CheckAsync(_accounts, actingUser, cancellationToken).ConfigureAwait(false)).State
                == ActingAccountState.Deactivated)
        {
            return SuggestResult.Deactivated;
        }

        if (actingUser.Role != Role.RegisteredUser)
        {
            return SuggestResult.Refused(SuggestOutcome.NotForAdministrators, CustomHabitTexts.NotForAdministrators);
        }

        if (await _customHabits.FindAsync(owner, customHabit, cancellationToken).ConfigureAwait(false) is null)
        {
            return SuggestResult.Refused(SuggestOutcome.NotFound, CustomHabitTexts.NotFound);
        }

        if (!SuggestionMessage.TryCreate(message, out var text, out _))
        {
            return SuggestResult.Refused(SuggestOutcome.MessageTooLong, SuggestionTexts.MessageTooLong);
        }

        var sentAt = _clock.GetUtcNow();
        return await _suggestions.TrySuggestAsync(owner, customHabit, text, sentAt, cancellationToken).ConfigureAwait(false) switch
        {
            SuggestWriteOutcome.Sent => SuggestResult.Sent,
            SuggestWriteOutcome.AlreadyWaiting => SuggestResult.Refused(SuggestOutcome.AlreadyWaiting, SuggestionTexts.AlreadyWaiting),
            _ => SuggestResult.Refused(SuggestOutcome.NotFound, CustomHabitTexts.NotFound),
        };
    }
}
