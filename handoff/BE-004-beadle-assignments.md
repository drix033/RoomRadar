# BE-004: Beadle assignment permissions

**Status:** Not started as persistent permissions. The instructor can invite and remove beadles in memory.

**Where it lives:** `InstructorController.InviteBeadle` and `RemoveBeadle`. `AuthController.Invite` accepts the in-memory token.

## What the MVC app does now

- A professor session is required for invite and remove.
- The invite stores a pending beadle on the in-memory list.
- The invitation page accepts or declines that token and can set a display name.
- There is no subject/year/section authority check beyond the demo professor session.

## Still not done

- A real identity and subject model.
- Server rules for who may assign which section.
- What removal does to a request that is still pending. Do not add a Stale label unless the owner changes the design-brief decision.

## Acceptance still open

- [x] Invite and remove posts exist for the demo professor.
- [ ] Only the responsible professor can change that subject's beadle, and the rule is enforced on the server against persistent data.
- [ ] Removal behavior for an already pending request is specified.

## Depends on

BE-002 and BE-003. FE-004 is the screen.

## Handoff evidence

In-memory only. No assignment table.
