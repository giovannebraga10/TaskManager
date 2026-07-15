using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Aggregates.TaskItem;
using TaskManager.Domain.Aggregates.TaskItem.Interfaces;
using TaskManager.Domain.Dtos;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Persistence
{
    public class TaskItemRepository(AppDbContext _context) : ITaskRepository
    {
        public async Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken ct, FilterDto? filter = null)
        {
            var query = _context.Tasks.AsQueryable();

            if (filter != null)
            {
                if (!string.IsNullOrEmpty(filter.Name))
                {
                    query = query.Where(t => t.Title.Contains(filter.Name));
                }

                if (filter.Status.HasValue)
                {
                    query = query.Where(t => t.Status == filter.Status.Value);
                }
            }

            return await query.ToListAsync(ct);
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task AddAsync(TaskItem task)
        {
            await _context.Tasks.AddAsync(task);
        }

        public void Update(TaskItem task)
        {
            _context.Tasks.Update(task);
        }

        public void Delete(TaskItem task)
        {
            _context.Tasks.Remove(task);
        }
    }
}
