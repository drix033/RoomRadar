# Technical options for team discussion

**Status:** Historical discussion. The app that was built is ASP.NET Core MVC on .NET 11, with Razor views, Entity Framework Core, and SQL Server Express. Sign-in and password reset use SMTP. Hosting is still undecided. The Next.js, PostgreSQL, and Better Auth options below were not selected.

## Recommended starting option

| Layer | Recommendation to discuss | Why it fits RoomRadar | Still to decide |
|---|---|---|---|
| Language | TypeScript | One language can support the browser app and server-side routes; team familiarity should decide. | Confirm team comfort and course constraints. |
| Web app and API | Next.js App Router, with server-side Route Handlers | The project is web-only, and Route Handlers provide a built-in server API boundary in the same app. This can keep the first release to one deployable application. | Confirm whether a separate backend service is wanted for learning, deployment, or ownership reasons. |
| Database | Managed PostgreSQL | Room schedules are relational, and PostgreSQL can enforce a same-room non-overlap constraint at the data layer, including concurrent writes. | Choose provider and confirm migration/backup needs. |
| Authentication | Better Auth with email/password and required email OTP as the second factor | Better Auth documents credential sign-in challenges and an email/OTP second factor. It requires a configured email sender. The FSD's exact expiry, attempt, no-lockout, and inactive-account policies must be proven in a small review before adoption. | Verify the required second-factor behavior, role/account approval model, and 12-hour future session policy against a prototype. |
| Email delivery | A managed SMTP/API provider chosen by the team | Needed for PUP verification codes and the owner-approved maintenance alerts. | Provider, sender domain, delivery testing, and cost. |
| Hosting | Vercel is a reasonable candidate for a Next.js web app | Vercel documents direct Next.js deployment. The database and email service would remain separate services. | Confirm school/account constraints, budget, and data region requirements. |

This option is a discussion baseline, not an architecture decision. PostgreSQL is the strongest requirement-driven recommendation because overlapping schedules must be rejected reliably. An exclusion constraint can enforce that two schedules for the same room do not overlap. [PostgreSQL range constraints](https://www.postgresql.org/docs/current/rangetypes.html) and [CREATE TABLE exclusion constraints](https://www.postgresql.org/docs/current/sql-createtable.html) describe this mechanism.

Next.js provides HTTP Route Handlers in the App Router, which can host the application API if the team prefers a single app. [Next.js Route Handlers](https://nextjs.org/docs/app/getting-started/route-handlers) [Vercel Next.js deployment](https://vercel.com/docs/frameworks/full-stack/nextjs)

Better Auth's docs describe email/OTP as a second-factor option for credential-based login, and an email OTP plugin with expiry and allowed-attempt settings. These settings need a proof-of-concept check against the FSD's exact no-account-lockout behavior before the team selects it. [Better Auth 2FA](https://better-auth.com/docs/plugins/2fa) [Better Auth Email OTP](https://better-auth.com/docs/plugins/email-otp)

## Alternative to compare: Supabase platform

Supabase combines managed PostgreSQL and authentication, which could reduce the number of services to configure. Its current email OTP guide describes OTP as passwordless sign-in, while its MFA documentation currently describes TOTP as the supported additional factor. That means the required **password first, then email code** flow may need customization; confirm this before choosing Supabase Auth. [Supabase email OTP](https://supabase.com/docs/guides/auth/auth-email-passwordless) [Supabase MFA](https://supabase.com/docs/guides/auth/auth-mfa)

Supabase could still be evaluated for PostgreSQL hosting with a separate auth solution if the team prefers its database tooling.

## Minimum proof of concept before approval

Before selecting any stack, verify that it can:

1. Require password then email code, create no app session until the code is accepted, invalidate a code after three failed entries without locking the account, and enforce role/account activation.
2. Apply `Asia/Manila` schedule rules between 7:30 AM and 9:00 PM and reject concurrent overlapping room bookings in the database.
3. Override scheduled status with Broken/Unusable and support the red alert and reschedule flow.
4. Keep all FSD room/schedule details public while protecting staff operations and history by role.
5. Deploy and send test emails within the team’s budget and access constraints.

## Questions for the team

- Which tools has each builder already used successfully?
- Is a single Next.js app preferable, or does the project need a separate frontend and backend?
- Which hosting, database, and email services can the team access through PUP or existing accounts?
- Should the team test Better Auth and Supabase Auth against the required password-plus-code flow before choosing?
