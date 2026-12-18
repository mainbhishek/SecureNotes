# SecureNotes - Demo walkthrough

Local URLs: **UI** https://localhost:7201 · **API/Swagger** http://localhost:5200/swagger

Screenshots live in [`docs/demo/`](demo/).

---

## 1. Landing

Home page: brand, notes + live retros pitch, CTAs.

![Home](demo/01-home.png)

## 2. Register

Create account (BCrypt + JWT). Password rules shown on the form.

![Register](demo/02-register.png)

## 3. Notes workspace

Private notes list with search, archive toggle, pin/archive/edit/delete.

Empty state / create form:

![Notes empty / create](demo/03-notes-empty.png)

After saving a pinned note (success banner + demo email hint):

![Notes list](demo/04-notes-list.png)

## 4. Notifications

In-app inbox for note/reminder/retro events. Matching files under API `App_Data/emails`.

![Notifications](demo/05-notifications.png)

## 5. Retrospectives list

Create a board or join with a code. Authors stay anonymous.

![Retros list](demo/06-retros-list.png)

## 6. Live retro board

Join code, SignalR live status, three columns, drag hint, like/dislike (one vote per user), lock board.

![Retro board](demo/07-retro-board.png)

## 7. API (Swagger)

JWT-secured Auth, Notes, Notifications, Retros endpoints.

![Swagger](demo/08-swagger.png)

---

### Demo script (spoken)

1. Register -> land on Notes -> create a pinned tagged note -> show success + Alerts.
2. Open Alerts inbox -> mention demo emails on disk.
3. Retros -> create board -> share join code -> post Went well / Improve / Action -> like once -> mention drag between columns.
4. Swagger -> Authorize with JWT -> show owner-scoped notes + hub path `/hubs/retro`.