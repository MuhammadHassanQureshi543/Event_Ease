# EventEase

An event management app built with Blazor (Interactive Server, .NET 8).

## Run it

Requires the .NET 8 SDK.

```
dotnet run
```

Then open the address shown in the terminal.

## Features

| Feature | Where |
|---|---|
| Event Card with name, date, location and two-way data binding | `Components/Shared/EventCard.razor` |
| Routing: list, details, registration, attendance, "not found" pages | `Components/Pages/` |
| Input validation and handling of bad event IDs and URLs | `Models/`, `Components/Pages/` |
| Search that refilters only when the text or data changes, `@key` on lists, error boundary | `Components/Pages/Events.razor`, `Components/Layout/MainLayout.razor` |
| Registration form with validation and duplicate-email check | `Components/Pages/Register.razor` |
| User session state that survives a page reload | `Services/UserSession.cs` |
| Attendance Tracker with check-in | `Components/Pages/AttendanceTracker.razor` |

## Limitations

- Events and registrations are held in memory and reset when the app restarts.
- There is no sign-in, so anyone using the app can edit events and see attendee emails. Use test data only.

## How AI tools assisted

The initial code was generated with Claude (Anthropic).

### Microsoft Copilot

_Replace each line with what you actually asked Copilot and what you changed._

- **Event Card and data binding:**
- **Routing and debugging:**
- **Validation and performance:**
- **Registration, session state and attendance:**
