using TaskManager.Domain.Common;
using TaskManager.Domain.Errors;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Domain.Aggregates.TaskItem
{
    public class TaskItem
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public TaskStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private TaskItem() { }

        private TaskItem(string title, string description)
        {
            Id = Guid.NewGuid();
            Title = title;
            Description = description;
            Status = TaskStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public static Result<TaskItem> Create(string title, string description)
        {
            var validationResult = Validate(title, description);

            if (validationResult.IsFailure)
                return Result<TaskItem>.Failure(validationResult.Error);

            var task = new TaskItem(title, description);

            return Result<TaskItem>.Success(task);
        }
        public Result Update(string title, string description)
        {
            if (Status == TaskStatus.Done)
                return Result.Failure(TaskErrors.CannotUpdateCompletedTask);

            var validationResult = Validate(title, description);

            if (validationResult.IsFailure)
                return validationResult;

            Title = title;
            Description = description;
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }

        public Result ChangeStatus(TaskStatus newStatus)
        {
            if (!Enum.IsDefined(newStatus))
                return Result.Failure(TaskErrors.InvalidStatus);

            if (Status == newStatus)
                return Result.Success();

            if (Status == TaskStatus.Done)
                return Result.Failure(TaskErrors.CannotChangeStatusOfCompletedTask);

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;

            return Result.Success();
        }

        private static Result Validate(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                return Result.Failure(TaskErrors.TitleRequired);

            if (title.Length > 50)
                return Result.Failure(TaskErrors.TitleTooLong);

            if (description.Length > 500)
                return Result.Failure(TaskErrors.DescriptionTooLong);

            return Result.Success();
        }

    }
}
