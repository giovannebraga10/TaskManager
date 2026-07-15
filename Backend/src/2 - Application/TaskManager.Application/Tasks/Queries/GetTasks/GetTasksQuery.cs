using MediatR;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Domain.Common;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.Tasks.Queries.GetTasks
{
    public sealed record GetTasksQuery(string? Name = null, TaskStatus? Status = null)
        : IRequest<Result<IEnumerable<TaskDto>>>;
}
