# BE-004: Beadle assignment permissions

**Status:** Partial. Invite, remove, and the pending-request cleanup reload from the workflow snapshot. A subject is not yet tied to one professor row in the database.

**Where it lives:** `InstructorController.InviteBeadle` and `RemoveBeadle`. `AuthController.Invite` accepts the in-memory token.

## What the MVC app does now

- A professor session is required for invite and remove.
- The invite is stored in the workflow snapshot and reloads on startup.
- The invitation page accepts or declines that token and can set a display name.
- Removing a beadle also removes that beadle's pending requests.

## Still not done

- A stored subject tied to one responsible professor. This brief does not invent that record.

## Acceptance still open

- [x] Invite and remove posts exist for the signed-in professor.
- [ ] Only the responsible professor for that subject can change the beadle, enforced against a persistent subject record.
- [x] Removing a beadle removes that beadle's pending requests.

## Depends on

BE-002 and BE-003. FE-004 is the screen.

## Handoff evidence

`InvitationRegistry` export and import, plus `TryRemoveBeadle` in `PlaceholderFloorData`. No subject table.
