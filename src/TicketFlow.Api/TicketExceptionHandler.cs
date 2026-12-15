using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using TicketFlow.Application.Tickets;
using TicketFlow.Domain;
using TicketFlow.Domain.Tickets;

namespace TicketFlow.Api;

public sealed class TicketExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "The request is invalid."),
            TicketNotFoundException => (StatusCodes.Status404NotFound, "Ticket was not found."),
            TicketAlreadyClosedException => (StatusCodes.Status409Conflict, "The ticket is already closed."),
            DomainException => (StatusCodes.Status400BadRequest, "The ticket rule was rejected."),
            _ => (0, null)
        };

        if (title is null)
        {
            return false;
        }

        IDictionary<string, object?>? extensions = null;
        if (exception is ValidationException validation)
        {
            extensions = new Dictionary<string, object?>
            {
                ["errors"] = validation.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).ToArray())
            };
        }

        await Results.Problem(
            title: title,
            detail: exception.Message,
            statusCode: status,
            extensions: extensions).ExecuteAsync(httpContext);

        return true;
    }
}
