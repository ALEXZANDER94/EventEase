# EventEase

EventEase is a Blazor WebAssembly app for browsing corporate and social events, registering for them, and tracking who attends. It runs entirely in the browser on mock data, so no backend or database is needed.

## Features

- **Event list:** event cards showing each event's name, date, location and seats left. Search filters by name or location.
- **Event details:** a toggle turns the event card into an edit form. The `EventCard` component supports two-way data binding, so a live preview updates as you type.
- **Registration:** a validated form for name, email, optional phone, number of attendees and accepting the terms. It also enforces event rules: past events and sold-out events can't be booked, and the same email can't register twice for one event. Each error appears next to its field.
- **Attendance tracker:** totals for registrations and check-ins, a capacity bar for each event, and attendee check-in with search and filters.
- **Session tracking:** the app remembers your name, the pages you visit and your registrations for as long as the tab is open, and pre-fills the registration form for you. The **My Session** page shows all of this and lets you cancel a registration.

## Getting started

Requirements: [.NET 11 SDK](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/ALEXZANDER94/EventEase.git
cd EventEase
dotnet watch
```

Then open the URL shown in the terminal.

## Pages

| Route | Page |
|---|---|
| `/` | Home |
| `/events` | Event list |
| `/events/{id}` | Event details, with live editing |
| `/register`, `/register/{id}` | Registration form |
| `/attendance`, `/attendance/{id}` | Attendance tracker |
| `/session` | My Session |

## Project structure

```
Components/   EventCard (reusable, two-way bindable), SessionStatus (header badge)
Layout/       MainLayout (with ErrorBoundary), NavMenu
Models/       EventItem, Registration (validation rules), RegistrationResult
Pages/        EventList, EventDetails, EventRegistration, AttendanceTracker, MySession
Services/     EventService (mock data and business rules), UserSessionService,
              BrowserStorage (localStorage/sessionStorage wrapper), Debouncer
```

## Using EventCard

```razor
<EventCard @bind-EventName="evt.Name"
           @bind-EventDate="evt.Date"
           @bind-EventLocation="evt.Location"
           IsEditable="true">
    <!-- optional footer content, e.g. buttons -->
</EventCard>
```

## How data is stored

- **Events:** built-in mock data, kept in memory. Edits made on the details page last until you reload the page.
- **Registrations and check-ins:** saved in the browser's `localStorage`, so they survive a reload. Use **Reset demo data** on the Attendance page to restore the sample registrations.
- **Session:** saved in `sessionStorage`, so it lasts until you close the tab. Use **End session** on the My Session page to start over.

## Reliability and performance

- An `ErrorBoundary` wraps every page. If a page fails, a "Try again" message appears in its place and the menu keeps working.
- If browser storage is full, blocked or holds bad data, the app falls back to its defaults instead of crashing.
- The search boxes wait for a short pause in typing before filtering. The attendee list uses `Virtualize`, so only the rows on screen are drawn.
- The app is built with `InvariantGlobalization`, which skips downloading culture data and makes the first load smaller. As a result, dates always display in US English format.
