# BE-007: Utility room administration

**Status:** Partial. Room locks are stored on the SQL Server room and reloaded from the workflow snapshot. Each change is written to history.

**Where it lives:** `UtilityController.SetRoomStatus`. The utility schedule tab shows the SQL Server classes plus pending requests. `AddSchedule` writes a confirmed class into that same table.

## What the MVC app does now

- A utility session is required.
- Set Broken or Unusable requires a reason and stores it on the SQL Server room.
- Mark repaired, or mark available, clears that lock and returns the room to usable.
- Booking checks refuse a room that is already Broken or Unusable.
- The public map reads the same room row.
- Each change is written to the history table.

## Still not done

- Nothing further on the lock itself. Utility schedule writes use the same hourly slots and touching rule as professor writes, and a new class is stored on the weekday selected on the board.

## Acceptance still open

- [x] Utility posts can set Broken or Unusable, and repaired marks the room usable.
- [x] The public read model shows that lock.
- [x] Each change is written to the history table with the previous and new status.

## Depends on

BE-002 and the room model from BE-001. Account approval is BE-008 and is separate.

## Handoff evidence

`CampusDatabase.ApplyMaintenanceAsync` and `RecordAsync`. Design brief: no extra alert channel.
