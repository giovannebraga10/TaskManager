using MediatR;
using TaskManager.Domain.Aggregates.TaskItem.Interfaces;
using TaskManager.Domain.Common;
using TaskManager.Domain.Errors;

namespace TaskManager.Application.Tasks.Commands.DeleteTask
{
    public sealed class DeleteTaskCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteTaskCommand, Result>
    {
        public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdAsync(request.Id);

            if (task is null)
                return Result.Failure(TaskErrors.NotFound);

            taskRepository.Delete(task);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
