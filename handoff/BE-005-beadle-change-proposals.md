# BE-005: Beadle schedule change proposals

**Status:** Partial. Submit, withdraw, and handover reload from the workflow snapshot. A submit is blocked when it overlaps a stored class on that weekday.

**Where it lives:** `BeadleController.SubmitRequest` and `RequestHandover`.

## What the MVC app does now

- A beadle session is required.
- Submit checks both options against the SQL schedule for that weekday. A shared endpoint is not an overlap. Option 2 is stored only when its date, room, start, and end are all filled. A partial backup is rejected.
- The request is stored apart from the published schedule until a professor approves it and utility confirms it.
- There is no Stale state. The request remains pending until Approve, Decline, or Withdraw.
- The beadle can withdraw their own request. Removing that beadle removes their pending requests.

## Still not done

- Nothing further on the assignment check. A proposal for another subject is rejected.

## Acceptance still open

- [x] A beadle post can create a pending request without publishing it to the public map.
- [x] Assignment is verified on every proposal against that beadle's stored subjects.
- [x] A beadle can withdraw their own pending request. Removing that beadle removes their pending requests.

## Depends on

BE-002, BE-003, and BE-004.

## Handoff evidence

`BeadleController.SubmitRequest` calls `FindClashAsync`. Requests stay in the workflow snapshot.
