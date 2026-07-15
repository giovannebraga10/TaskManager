using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Aggregates.TaskItem;
using TaskManager.Domain.Common;

namespace TaskManager.Infrastructure.Data
{
    public class AppDbContext : DbContext, IUnitOfWork
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
          
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);

            base.OnModelCreating(builder);
        }
    }
}
