using MediatR;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Domain.Aggregates.TaskItem.Interfaces;
using TaskManager.Domain.Common;
using TaskManager.Domain.Dtos;

namespace TaskManager.Application.Tasks.Queries.GetTasks
{
    public sealed class GetTasksQueryHandler(ITaskRepository taskRepository)
        : IRequestHandler<GetTasksQuery, Result<IEnumerable<TaskDto>>>
    {
        public async Task<Result<IEnumerable<TaskDto>>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
        {
            var filter = new FilterDto(request.Name, request.Status);

            var tasks = await taskRepository.GetAllAsync(cancellationToken, filter);

            return Result<IEnumerable<TaskDto>>.Success(tasks.Select(t => t.ToDto()));
        }
    }
}
