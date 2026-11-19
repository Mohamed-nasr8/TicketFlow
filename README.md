# TicketFlow

TicketFlow is a support-ticket service. It records an operational issue, assigns an owner, and closes the ticket with a resolution.

Business rules stay in the domain. Each change enters through a command, and persistence sits behind a port so the ticket model does not depend on HTTP or a database provider.

## Stack

- .NET 10
- ASP.NET Core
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
3. `ITicketRepository` stores the ticket.

The handler depends on `ITicketRepository`, not on a concrete database class.

## Run

Requires the .NET 10 SDK.

```bash
dotnet test
dotnet run --project src/TicketFlow.Api --launch-profile http
```

The host listens on `http://localhost:5200/`.
