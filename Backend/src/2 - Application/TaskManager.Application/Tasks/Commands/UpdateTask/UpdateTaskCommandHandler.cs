using MediatR;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Domain.Aggregates.TaskItem.Interfaces;
using TaskManager.Domain.Common;
using TaskManager.Domain.Errors;

namespace TaskManager.Application.Tasks.Commands.UpdateTask
{
    public sealed class UpdateTaskCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateTaskCommand, Result<TaskDto>>
    {
        public async Task<Result<TaskDto>> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdAsync(request.Id);

            if (task is null)
                return Result<TaskDto>.Failure(TaskErrors.NotFound);

            var updateResult = task.Update(request.Title, request.Description);

            if (updateResult.IsFailure)
                return Result<TaskDto>.Failure(updateResult.Error);

            var statusResult = task.ChangeStatus(request.Status);

            if (statusResult.IsFailure)
                return Result<TaskDto>.Failure(statusResult.Error);

            taskRepository.Update(task);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<TaskDto>.Success(task.ToDto());
        }
    }
}
