using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Domain.Dtos
{
    public record FilterDto(string? Name = null, TaskStatus? Status = null);
}
