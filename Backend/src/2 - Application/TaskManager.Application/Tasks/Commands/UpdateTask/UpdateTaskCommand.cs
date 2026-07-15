using MediatR;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Domain.Common;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.Tasks.Commands.UpdateTask
{
    public sealed record UpdateTaskCommand(
        Guid Id,
        string Title,
        string Description,
        TaskStatus Status) : IRequest<Result<TaskDto>>;
}
