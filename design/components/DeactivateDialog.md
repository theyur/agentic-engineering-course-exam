# DeactivateDialog

Admin confirmation before deactivating an account for misuse, and before reactivating it.

- Danger button "Deactivate"; a reason is required. Explain: no sign-in, data kept, community participation suspended.
- Reactivate uses the same Dialog with a primary "Reactivate" button, the deactivation date and reason, and no reason field.

Changed 2026-12-05 for slice 11 (specs/012-administration, HP-005, D-7, spec "Design changes before build"): the Reason placeholder said "Shown in the account log for admins."; there is no account log, so it is now "Required. Shown to administrators only.". The sub line always showed a public display name; it now shows one only when the account list shows one. The Reactivate variant, described in one line, is now in the preview with the deactivation date and reason.

## Slice 11 state

The preview shows the dialog as slice 11 builds it (HP-005, D-7, contracts/host.md "Accounts tab"). One Razor component, `DeactivateDialog` (`Components/Administration/`), built on `HtDialog`, opened from a row action of the Accounts tab (`pages/PageAdminAccounts.md`).

- **Deactivate:**
  - title "Deactivate account?";
  - sub line (`ht-dialog__sub`) the email and, only when the account list shows a public display name for the row, " · " and that name ("anna.k@example.com · Anna K.", or "chen.w@example.com");
  - the explanation as a paragraph: "The person cannot sign in until you reactivate the account. Their data is kept, and they are removed from community views while deactivated.";
  - the required `TextArea` "Reason" (`components/TextArea.md`) with the placeholder "Required. Shown to administrators only.", empty on open, no `maxlength` (the use case trims and refuses more than 500 characters);
  - danger "Deactivate" and secondary "Cancel".
- **Reactivate:**
  - title "Reactivate account?";
  - sub line the email;
  - the body: "Deactivated {d MMM yyyy}" (`DateTexts.DayMonthYear` of `DeactivatedOn`, in the acting administrator's time zone), then the reason as plain text in `ht-muted`;
  - primary "Reactivate" and secondary "Cancel".
- Refusals, one at a time, with the result's message as it is:

  | Result | Message | Where |
  |---|---|---|
  | `ReasonMissing` | "Enter a reason." | under the TextArea (`ht-field__error`); the textarea gets `aria-invalid="true"` and `aria-describedby` the error's id |
  | `ReasonTooLong` | "The reason can have at most 500 characters." | as `ReasonMissing` |
  | any other refusal (`AlreadyDeactivated`, `AlreadyActive`, `NotFound`, `AdministratorAccount`, …) | its message | a Notice (`ht-notice`, `role="alert"`) at the top of the body |

  The reason keeps what was entered. A refusal changes nothing.
- Focus moves to the Reason field (Deactivate) or to the primary "Reactivate" (Reactivate) at open; Esc and × close the dialog with no change, and focus returns to the row's action that opened it.
- After success the dialog closes, the list is read again and the result text ("Account deactivated." or "Account reactivated.") shows as a Notice above the table.
- Every text comes from `AdministrationTexts` and the use cases' results; the dialog builds none, and logs no reason (HP-010).
- The preview: Deactivate with a public display name; without one, with the missing-reason refusal; the account deactivated in the meantime; Reactivate.
