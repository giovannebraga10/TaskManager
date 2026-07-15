using TaskManager.Application.Tasks.Dtos;
using TaskItemEntity = TaskManager.Domain.Aggregates.TaskItem.TaskItem;

namespace TaskManager.Application.Tasks
{
    public static class TaskMappingExtensions
    {
        public static TaskDto ToDto(this TaskItemEntity task) =>
            new(task.Id, task.Title, task.Description, task.Status, task.CreatedAt, task.UpdatedAt);
    }
}
