using MediatR;
using TaskManager.Domain.Common;

namespace TaskManager.Application.Tasks.Commands.DeleteTask
{
    public sealed record DeleteTaskCommand(Guid Id) : IRequest<Result>;
}
