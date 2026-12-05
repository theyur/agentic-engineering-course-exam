# PageSignIn

Sign in: a centered 420px column (`ht-auth`) with one Card form.

- Email, Password, "Keep me signed in", full-width primary "Sign in"; below it "New here? Create an account".
- There is no "Forgot password?": the app sends no email, so there is no password recovery (ADR 0009).
- Errors: one message under the password field, "Email or password is not correct.", never which of the two was wrong. The password field gets `aria-invalid="true"`; the entered email is kept, the password is not.
- A deactivated account sees a Notice: "This account is deactivated. Contact the administrators." (slice 11).
- Sign in is the app's own page, a server-rendered form with these classes; it does not use the ASP.NET Core Identity pages.

## Slice 11 state

The last part of the preview shows the deactivated result as slice 11 builds it (HP-007, FR-030, D-4).

- For the correct password of a deactivated account, outside a sign-in block: the Notice "This account is deactivated. Contact the administrators." (`ht-notice`, `role="alert"`) at the top of the form card, no error under the password field, the entered email kept and the password not. No session is issued.
- A wrong password, an unknown email or a blocked account keep "Email or password is not correct." under the password field, as before.
- The footer has no "Send feedback": visitors do not get it (D-1, `components/Footer.md`).
- The texts come from `AccountTexts.SignInDeactivated` and the sign-in result; the form picks nothing itself.
