using TaskManager.Domain.Dtos;

namespace TaskManager.Domain.Aggregates.TaskItem.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken ct, FilterDto? filter = null);
        Task<TaskItem?> GetByIdAsync(Guid id);
        Task AddAsync(TaskItem task);
        void Update(TaskItem task);
        void Delete(TaskItem task);
    }
}
