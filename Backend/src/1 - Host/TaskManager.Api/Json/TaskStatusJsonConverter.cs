using System.Text.Json;
using System.Text.Json.Serialization;
using TaskManager.Api.Common;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Api.Json
{
    public sealed class TaskStatusJsonConverter : JsonConverter<TaskStatus>
    {
        public override TaskStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();

            if (!TaskStatusParser.TryParse(value, out var status))
                throw new JsonException($"Invalid task status '{value}'.");

            return status;
        }

        public override void Write(Utf8JsonWriter writer, TaskStatus value, JsonSerializerOptions options)
        {
            var text = value switch
            {
                TaskStatus.Pending => "pending",
                TaskStatus.InProgress => "in_progress",
                TaskStatus.Done => "done",
                _ => throw new JsonException($"Invalid task status '{value}'."),
            };

            writer.WriteStringValue(text);
        }
    }
}
