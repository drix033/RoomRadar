# RoomRadar

RoomRadar is the web application for room availability and class schedules on the South Wing, 5th floor, Main Building, PUP Santa Mesa. Students can read the floor map without an account. Professors, beadles, and utility staff sign in for their own workspaces.

The app is ASP.NET Core MVC on .NET 11, with Razor views and Entity Framework Core. Rooms and confirmed schedules are stored in SQL Server Express. Pending requests, beadle assignments, and invitations reload from a workflow snapshot. Philippine time (`Asia/Manila`) is used throughout. Classes run from 7:30 AM to 9:00 PM, in hourly steps. A class that ends when the next one starts is not treated as an overlap.

## What the app does

- The public floor map shows the lecture labs in this order: S511, S510, S508, and S501 through S504. S505, S506, and the faculty areas are not lecture labs.
- A room shows its code, name, seats, and status. A selected class shows the professor, subject, course code, section, and time. Broken and Unusable override a scheduled class. The alert is the room tile and the inspector note.
- There is no public registration. The seeded account `r.bautista@pup.edu.ph` is the System Administrator. That account invites utility personnel. A utility account invites professors. A professor invites a beadle for one class on their own schedule. The invitation email contains a link that expires in 7 days. The invited email is locked, and the role comes from the invitation.
- A professor's timetable follows the same weekday as the room-status map and shows every class that day. That professor's classes are highlighted. Other classes stay visible so a room is not booked twice, and they cannot be edited. A new booking uses the selected day. Professors review beadle requests and read their own history.
- Beadles request a room for an assigned subject, with an optional second date on the same calendar, and can hand the role to a classmate. A beadle cannot hand the role to their own email.
- Utility staff confirm or decline professor-approved room requests, mark a room Broken or Unusable, edit the selected weekday's schedule, and can clear the semester schedules. The system administrator uses the same workspace except the Requests tab, and is the only account that can invite utility personnel. There is no account-approval queue.
- Sign-in uses a personal email and a password, then a 6-digit code. The code expires in 10 minutes and allows 3 tries. A session lasts 6 hours. Forgot password sends a separate code and then saves a new password of at least 8 characters.

Room-use requests, permanent beadle replacement outside handover, schedule-change emails, and undoing a semester reset are not part of this release.

## Run it

Install the .NET 11 SDK and SQL Server Express. The app uses Windows authentication for this database:

`Server=localhost\SQLEXPRESS;Database=RoomRadar;Trusted_Connection=True;TrustServerCertificate=True`

From the project folder:

```powershell
dotnet run --launch-profile http
```

Open http://localhost:5144. The database is created and migrated on startup. If Windows reports that `RoomRadar.exe` is already in use, stop the earlier terminal with Ctrl+C and run the command again.

Run the tests with:

```powershell
dotnet test tests/RoomRadar.Tests/RoomRadar.Tests.csproj
```

## Demo accounts

These accounts are created if they are missing. The password is `test1234`. In Development, the verification code shown on the page is `482901`.

| Role | Email |
|---|---|
| System Administrator | r.bautista@pup.edu.ph |
| Utility | l.santos@pup.edu.ph |
| Professor | d.reyes@pup.edu.ph |
| Professor | j.navarro@pup.edu.ph |
| Beadle | maria.lopez@iskolarngbayan.pup.edu.ph |

## Verification email

Real accounts receive the sign-in code and the password-reset code from the mailbox in `appsettings.json`. The local settings use `smtp.gmail.com` on port 587 and `roomradar812@gmail.com`. The mailbox password is not in the repository.

On this PC, store a Gmail app password with:

```powershell
dotnet user-secrets set "Mail:Password" "the-app-password" --project RoomRadar.csproj
```

On a server, set `Mail__Password` as an environment variable, along with `Mail__Host`, `Mail__Port`, `Mail__FromAddress`, `Mail__FromName`, and `Mail__Username`. User secrets are read only when the app runs in Development.

## Project documents

- [Project brief](docs/project-brief.md): scope, decisions, and open questions.
- [Team guide](docs/team-guide.md): responsibilities and handoffs.
- [Product specification](docs/product-spec.md): approved Must-first scope.
- [Requirements traceability](docs/requirements-traceability.md): FSD IDs and coverage.
- [Design brief](docs/design-brief.md): screens, type, and interaction states.
- [Implementation plan](docs/implementation-plan.md): task status and dependencies.
- [Feature briefs](handoff/): acceptance notes for each frontend and backend slice.
- [Original FSD](docs/reference/Room-Radar-FSD-Project-Proposal.pdf): the supplied proposal, preserved unchanged.
- [Contributor guidance](AGENTS.md): expectations for changes in this repository.
