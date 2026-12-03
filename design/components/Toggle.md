# Toggle

An on/off switch: a button for settings that apply at once, or, in its form variant, a checkbox inside a form with "Save", such as community participation.

- `button.ht-toggle[role=switch]` with `aria-checked`; put the label on the left and the switch on the right.
- Turning community participation off must say what happens: removed from bands and statistics, private history kept.
- Do not use a toggle inside a form that needs "Save": use a checkbox there. The form variant below is that checkbox.

## Slice 9 state (form variant)

The last part of the preview shows the form variant that slice 9 builds (plan "Spec discrepancies" 2, research R-09, ADR 0008). `PageProfile`'s Community tab uses it: its Toggle "Take part in community comparison" sits in one form with "Save" and "Cancel" (HP-003, US1-AS14).

- It is the checkbox the rule above asks for inside a form with "Save", styled as the Toggle: a native `input type="checkbox"` with `role="switch"` and `class="ht-toggle"`. It keeps the spec's word "the Toggle".
- Markup: `div.ht-toggle-field` holds `div.ht-toggle-field__text` (the visible `label.ht-field__label` with `for` naming the input's `id`, then the help as `span.ht-field__help` with an `id`) and, on the right, `span.ht-toggle-switch` holding the input and then the knob, `span.ht-toggle-switch__knob` with `aria-hidden="true"`. The input is the track; the knob is its own element because an input is a replaced element and browsers need not draw its `::after`. The input has `aria-describedby` naming the help, a `name` and `value="true"`, and `checked` when on.
- It posts its value with the form (a static SSR form), so it needs no script. A `button` Toggle cannot post its value without script, which is why the form variant is a checkbox.
- Styles, in `css/ht-components.css` ("slice 9"), from tokens only: the `.ht-toggle` track and knob; `appearance:none`; on by `:checked` (`accent` track, the knob on the right); the 2px `accent` ring on `:focus-visible`. Off is the default for a new account.
- The state is never shown by colour alone: the knob moves, and `role="switch"` gives its on/off state to assistive technology.
- In Blazor: one `Toggle.razor` (`Components/Shared`), bound to a `bool` of an `EditForm`, with its label, help and the focus ring.
