using MediatR;
using TicketFlow.Application.Tickets.AssignTicket;
using TicketFlow.Application.Tickets.CloseTicket;
using TicketFlow.Application.Tickets.CreateTicket;
using TicketFlow.Application.Tickets.GetOpenTickets;
using TicketFlow.Application.Tickets.GetTicketById;

namespace TicketFlow.Api;

public static class TicketEndpoints
{
    public static IEndpointRouteBuilder MapTicketEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tickets");

        group.MapPost("/", Create);
        group.MapGet("/open", GetOpen);
        group.MapGet("/{id:guid}", GetById);
        group.MapPost("/{id:guid}/assign", Assign);
        group.MapPost("/{id:guid}/close", Close);

        return app;
    }

    private static async Task<IResult> Create(CreateTicketRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var id = await sender.Send(new CreateTicketCommand(request.Title, request.Description), cancellationToken);
        return Results.Created($"/tickets/{id}", new { id });
    }

    private static async Task<IResult> GetById(Guid id, ISender sender, CancellationToken cancellationToken)
    {
        var ticket = await sender.Send(new GetTicketByIdQuery(id), cancellationToken);
        return ticket is null ? Results.NotFound() : Results.Ok(ticket);
    }

    private static async Task<IResult> GetOpen(ISender sender, CancellationToken cancellationToken)
    {
        var tickets = await sender.Send(new GetOpenTicketsQuery(), cancellationToken);
        return Results.Ok(tickets);
    }

    private static async Task<IResult> Assign(
        Guid id,
        AssignTicketRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new AssignTicketCommand(id, request.AssigneeId), cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> Close(
        Guid id,
        CloseTicketRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        await sender.Send(new CloseTicketCommand(id, request.Resolution), cancellationToken);
        return Results.NoContent();
    }
}

public sealed record CreateTicketRequest(string Title, string Description);

public sealed record AssignTicketRequest(Guid AssigneeId);

public sealed record CloseTicketRequest(string Resolution);
