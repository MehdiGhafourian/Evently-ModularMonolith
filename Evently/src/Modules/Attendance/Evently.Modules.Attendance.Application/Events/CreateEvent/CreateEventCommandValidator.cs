using FluentValidation;

namespace Evently.Modules.Attendance.Application.Events.CreateEvent;

internal sealed class CreateEventCommandValidator : AbstractValidator<CreateEventCommand>
{
    public CreateEventCommandValidator()
    {
        RuleFor(c => c.EventId).NotEmpty();
        RuleFor(c => c.Title).NotEmpty();
        RuleFor(c => c.Description).NotEmpty();
        RuleFor(c => c.Location).NotEmpty();
        RuleFor(c => c.StartsAtUtc).NotEmpty();
        RuleFor(c => c.EndAtUtc).Must((cmd, endsAt) => endsAt > cmd.StartsAtUtc).When(cmd => cmd.EndAtUtc.HasValue);
    }
}