using FluentValidation;

namespace TaskManager.Application.Tasks.Commands.UpdateTask
{
    public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
    {
        public UpdateTaskCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.Description)
                .NotNull()
                .MaximumLength(500);

            RuleFor(x => x.Status)
                .IsInEnum();
        }
    }
}
