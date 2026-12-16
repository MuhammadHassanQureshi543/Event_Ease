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

The code in this repository was generated with Claude (Anthropic), not Microsoft Copilot.

| Step | How Claude assisted |
|---|---|
| Event Card | Created the component with name, date and location fields, two-way binding and a live preview while editing. |
| Routing and debugging | Added the list, details, registration and attendance routes. Fixed a catch-all route that was blocking the stylesheets by adding the `nonfile` constraint. |
| Validation and performance | Added form validation, handling for bad event IDs and URLs, an error boundary, `@key` on lists and filtering only when needed. |
| Advanced features | Built the Registration Form, session state and Attendance Tracker. |
| Testing | Ran browser tests of search, editing, registration, session reload, check-in and invalid URLs. |

### Microsoft Copilot

_Replace each line with what you actually asked Copilot and what you changed._

- **Event Card and data binding:**
- **Routing and debugging:**
- **Validation and performance:**
- **Registration, session state and attendance:**
