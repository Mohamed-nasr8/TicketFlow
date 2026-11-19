using FluentValidation;

namespace TicketFlow.Application.Tickets.CreateTicket;

public sealed class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public const int TitleMaxLength = 200;

    public const int DescriptionMaxLength = 4000;

    public CreateTicketCommandValidator()
    {
        RuleFor(command => command.Title)
            .NotEmpty()
            .MaximumLength(TitleMaxLength);

        RuleFor(command => command.Description)
            .NotEmpty()
            .MaximumLength(DescriptionMaxLength);
    }
}
