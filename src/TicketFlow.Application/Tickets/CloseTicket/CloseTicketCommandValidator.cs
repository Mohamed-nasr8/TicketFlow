using FluentValidation;

namespace TicketFlow.Application.Tickets.CloseTicket;

public sealed class CloseTicketCommandValidator : AbstractValidator<CloseTicketCommand>
{
    public const int ResolutionMaxLength = 2000;

    public CloseTicketCommandValidator()
    {
        RuleFor(command => command.TicketId)
            .NotEmpty();

        RuleFor(command => command.Resolution)
            .NotEmpty()
            .MaximumLength(ResolutionMaxLength);
    }
}
