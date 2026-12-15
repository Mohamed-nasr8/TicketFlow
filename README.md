# TicketFlow

TicketFlow is a support-ticket service. It records an operational issue, assigns an owner, and closes the ticket with a resolution.

Business rules stay in the domain. Each change enters through a command, and persistence sits behind a port so the ticket model does not depend on HTTP or a database provider.

## Stack

- .NET 10
- ASP.NET Core
- Entity Framework Core
- SQLite
- MediatR
- FluentValidation
- xUnit

## Solution

| Project | Responsibility |
|---|---|
| `TicketFlow.Domain` | Ticket aggregate and invariants |
| `TicketFlow.Application` | Commands, validation, and the persistence port |
| `TicketFlow.Infrastructure` | External adapters |
| `TicketFlow.Api` | HTTP host and composition root |

Dependencies point inward. The domain project references nothing. The application project references the domain. Infrastructure implements application ports. `TicketFlow.Api` is the only project that composes both sides, through `AddApplication()` and `AddInfrastructure()`.

## Ticket rules

- A new ticket starts as **Open**.
- Title and description are required.
- The create command limits a title to 200 characters and a description to 4,000.
- Assignment requires an assignee and is accepted only while the ticket is open.
- Closing requires a resolution.
- A closed ticket rejects another assignment or a second close.

## Create ticket

`CreateTicketCommand` is the write path for a new ticket. MediatR sends it to `CreateTicketHandler`.

1. `CreateTicketCommandValidator` checks the request shape.
2. `Ticket.Create` applies the domain rules.
3. `TicketRepository` stores the ticket in SQLite through `ITicketRepository`.

The handler depends on `ITicketRepository`. `TicketFlow.Infrastructure` supplies the SQLite implementation. Starting the API applies the database migration and creates `ticketflow.db` beside the running host.

## Read tickets

Reads do not change a ticket. MediatR sends each query to its handler, and the handler calls `ITicketQueries`.

- `GetTicketByIdQuery` returns the full ticket, or no result when the id is unknown.
- `GetOpenTicketsQuery` returns open tickets, newest first. Closed tickets are left out.

`TicketQueries` reads SQLite without tracking, so a query cannot accidentally save a change.

## Assign and close

`AssignTicketCommand` loads the ticket, calls `Ticket.Assign`, and saves. `CloseTicketCommand` loads the ticket, calls `Ticket.Close`, and saves. The close time comes from the clock, and the resolution is required and limited to 2,000 characters.

A missing ticket raises `TicketNotFoundException` and nothing is saved. A closed ticket rejects another assignment or a second close through the domain rule.

## HTTP API

The support desk is served at `/`.

| Method | Path | Result |
|---|---|---|
| `GET` | `/` | Support desk |
| `GET` | `/health` | Service status |
| `POST` | `/tickets` | `201` with the new ticket id |
| `GET` | `/tickets/{id}` | `200` ticket, or `404` |
| `GET` | `/tickets/open` | `200` open tickets, newest first |
| `POST` | `/tickets/{id}/assign` | `204` |
| `POST` | `/tickets/{id}/close` | `204` |

An invalid request returns `400`. Assigning or closing a ticket that is already closed returns `409`.

Create request:

```json
{ "title": "Printer is down", "description": "The office printer does not respond." }
```

Assign request:

```json
{ "assigneeId": "5f1b6c2e-7a2d-4e5b-9c1a-2b3d4e5f6071" }
```

Close request:

```json
{ "resolution": "Replaced the toner." }
```

## Run

Requires the .NET 10 SDK.

```bash
dotnet test
dotnet run --project src/TicketFlow.Api --launch-profile http
```

Open `http://localhost:5200/` for the support desk.
