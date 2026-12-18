# BE-004: Beadle assignment permissions

**Status:** Partial. Invite, remove, and the pending-request cleanup reload from the workflow snapshot. A professor can assign or remove a beadle only for a section and subject on their own schedule.

**Where it lives:** `InstructorController.InviteBeadle` and `RemoveBeadle`. The invitation is stored in the workflow snapshot and reloads on startup. `AuthController.Invite` accepts that token.

## What the MVC app does now

- A professor session is required for invite and remove.
- The invite is stored in the workflow snapshot and reloads on startup.
- The invitation page creates the beadle account when that email has none. The email is locked, the class comes from the invitation, and the link expires in 7 days. A used, revoked, or expired link is rejected. The raw token is not stored.
- Removing a beadle also removes that beadle's pending requests.

## Still not done

- A separate subject catalog was not supplied. The schedule row is the subject record.

## Acceptance still open

- [x] Invite and remove posts exist for the signed-in professor.
- [x] Only the professor whose schedule carries that section and subject can assign or remove the beadle.
- [x] Removing a beadle removes that beadle's pending requests.
- [x] Utility personnel can remove any beadle assignment.

## Depends on

BE-002 and BE-003. FE-004 is the screen.

## Handoff evidence

`InvitationRegistry` export and import, plus `TryRemoveBeadle` in `PlaceholderFloorData`. No subject table.
