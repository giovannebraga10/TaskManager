using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Common;
using TaskManager.Api.Contracts;
using TaskManager.Application.Tasks.Commands.CreateTask;
using TaskManager.Application.Tasks.Commands.DeleteTask;
using TaskManager.Application.Tasks.Commands.UpdateTask;
using TaskManager.Application.Tasks.Queries.GetTasks;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Api.Controllers
{
    [ApiController]
    [Route("tasks")]
    public sealed class TasksController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new CreateTaskCommand(request.Title, request.Description), cancellationToken);

            if (result.IsFailure)
                return result.ToProblem();

            return Created($"/tasks/{result.Value.Id}", result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? name, [FromQuery] string? status, CancellationToken cancellationToken)
        {
            TaskStatus? parsedStatus = null;

            if (!string.IsNullOrEmpty(status))
            {
                if (!TaskStatusParser.TryParse(status, out var value))
                    return BadRequest(new ProblemDetails
                    {
                        Title = "Task.InvalidStatus",
                        Detail = $"Invalid task status '{status}'.",
                        Status = StatusCodes.Status400BadRequest,
                    });

                parsedStatus = value;
            }

            var result = await sender.Send(new GetTasksQuery(name, parsedStatus), cancellationToken);

            return Ok(result.Value);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateTaskRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateTaskCommand(id, request.Title, request.Description, request.Status);
            var result = await sender.Send(command, cancellationToken);

            if (result.IsFailure)
                return result.ToProblem();

            return Ok(result.Value);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new DeleteTaskCommand(id), cancellationToken);

            if (result.IsFailure)
                return result.ToProblem();

            return NoContent();
        }
    }
}
