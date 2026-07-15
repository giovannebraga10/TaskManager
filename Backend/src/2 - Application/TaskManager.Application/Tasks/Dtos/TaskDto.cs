using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.Tasks.Dtos
{
    public sealed record TaskDto(
        Guid Id,
        string Title,
        string Description,
        TaskStatus Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt);
}
