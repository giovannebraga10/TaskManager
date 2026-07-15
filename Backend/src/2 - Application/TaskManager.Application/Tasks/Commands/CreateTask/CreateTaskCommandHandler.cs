using MediatR;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Domain.Aggregates.TaskItem.Interfaces;
using TaskManager.Domain.Common;
using TaskItemEntity = TaskManager.Domain.Aggregates.TaskItem.TaskItem;

namespace TaskManager.Application.Tasks.Commands.CreateTask
{
    public sealed class CreateTaskCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<CreateTaskCommand, Result<TaskDto>>
    {
        public async Task<Result<TaskDto>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            var createResult = TaskItemEntity.Create(request.Title, request.Description);

            if (createResult.IsFailure)
                return Result<TaskDto>.Failure(createResult.Error);

            var task = createResult.Value;

            await taskRepository.AddAsync(task);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<TaskDto>.Success(task.ToDto());
        }
    }
}
