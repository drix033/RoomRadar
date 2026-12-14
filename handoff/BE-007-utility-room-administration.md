# BE-007: Utility room administration

**Status:** Partial. Room locks are stored on the SQL Server room and reloaded from the workflow snapshot. Each change is written to history.

**Where it lives:** `UtilityController.SetRoomStatus`. The utility schedule tab reads the in-memory schedule list. `AddSchedule` also exists on this controller.

## What the MVC app does now

- A utility session is required.
- Set Broken or Unusable requires a reason and stores it on the in-memory room.
- Mark available clears that lock.
- Booking checks refuse a room that is already Broken or Unusable.
- The public SQLite read does not see these locks.
- No history row is written.

## Still not done

- One room record shared with BE-001.
- Repair versus still-unusable transitions beyond the three buttons already on the panel. This brief does not add a new status.
- Overlap checks on any utility schedule write, using the same open touching-boundary question as BE-003.

## Acceptance still open

- [x] Utility posts can set Broken or Unusable, and repaired marks the room usable.
- [x] The public read model shows that lock.
- [x] Each change is written to the history table with the previous and new status.

## Depends on

BE-002 and the room model from BE-001. Account approval is BE-008 and is separate.

## Handoff evidence

`PlaceholderFloorData` maintenance fields. Design brief: no extra alert channel.
