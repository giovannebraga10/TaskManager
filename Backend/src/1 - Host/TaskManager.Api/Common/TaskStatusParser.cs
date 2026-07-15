using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Api.Common
{
    public static class TaskStatusParser
    {
        public static bool TryParse(string? value, out TaskStatus status)
        {
            switch (value)
            {
                case "pending":
                    status = TaskStatus.Pending;
                    return true;
                case "in_progress":
                    status = TaskStatus.InProgress;
                    return true;
                case "done":
                    status = TaskStatus.Done;
                    return true;
                default:
                    status = default;
                    return false;
            }
        }
    }
}
