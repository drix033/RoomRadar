# FE-004: Beadle assignments

**Status:** Layout accepted. Assignments reload from the workflow snapshot. Removing a beadle also removes that beadle's pending requests. Invitation links are saved with that snapshot.

**Where it lives:** `Instructor/Dashboard?tab=beadles`. Posts: `InviteBeadle`, `RemoveBeadle`. The invited person uses `Auth/Invite`.

## What the MVC app does now

- The Beadles tab lists assigned section beadles and keeps an invite card on the right.
- Invite and remove ask for confirmation.
- `Auth/Invite` is a two-step form. An invalid or used link says the invitation is unavailable and links to login. Step 1 accepts or declines. Step 2 asks for a display name.
- The prototype's faculty/beadle preview toggle is not part of this screen.

## Still not done

- Eligible beadles are not chosen from a confirmed year/section directory.
- Removing an assignment does not define what happens to a request that is already pending. The design brief says a request stays pending until Approve or Decline, with no Stale label.
- Invites do not persist.

## Acceptance still open

- [x] The list, invite card, and two-step invitation form exist.
- [x] Removing a beadle removes that beadle's pending requests. There is no Stale label.
- [x] The invitation is stored with the workflow snapshot and reloads on startup.

## Depends on

BE-004 and BE-002.

## Handoff evidence

Views `Instructor/Dashboard.cshtml` and `Auth/Invite.cshtml`. Data is `PlaceholderFloorData`.
