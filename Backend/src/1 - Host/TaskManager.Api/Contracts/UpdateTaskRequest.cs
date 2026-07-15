using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Api.Contracts
{
    public sealed record UpdateTaskRequest(string Title, string Description, TaskStatus Status);
}
