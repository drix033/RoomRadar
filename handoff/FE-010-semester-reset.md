# FE-010: Semester schedule clearing

**Status:** Layout accepted. The menu action clears the map schedules so the new semester's schedules can be added. There is no undo.

**Where it lives:** The header menu reset action, posted to `Utility/ResetSemester`. There is no separate clearing page.

## What the MVC app does now

- Reset sits in the menu with the other menu rows.
- The menu item opens the shared confirm dialog and uses the danger countdown, then posts the clear.
- After the post, the utility audit tab shows a success line. There is no preview of which rows will be removed.
- Unauthorized roles that hit the utility action are sent to the login card.

## Still not done

- Nothing further on recovery. The old schedules are not restored. A second reset leaves the map empty.

## Acceptance still open

- [x] The control stays in the menu and asks for confirmation.
- [x] Recovery is the new semester's schedules. The clear does not restore the old map.
- [x] After the post, the utility screen says the semester schedules and requests were reset.

## Depends on

BE-010. Do not build a second page unless the owner asks for one.

## Handoff evidence

`Views/Shared/_Header.cshtml` menu. The design brief records reset as a menu action.
