using MediatR;
using TaskManager.Application.Tasks.Dtos;
using TaskManager.Domain.Common;

namespace TaskManager.Application.Tasks.Commands.CreateTask
{
    public sealed record CreateTaskCommand(string Title, string Description) : IRequest<Result<TaskDto>>;
}
