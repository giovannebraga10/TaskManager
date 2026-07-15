import { http } from "@/lib/api/http";
import type { CreateTaskInput, Task, TaskStatus, UpdateTaskInput } from "@/types/task";

export function getTasks(status?: TaskStatus, signal?: AbortSignal): Promise<Task[]> {
  const query = status ? `?status=${status}` : "";
  return http.get<Task[]>(`/tasks${query}`, signal);
}

export function createTask(input: CreateTaskInput, signal?: AbortSignal): Promise<Task> {
  return http.post<Task>("/tasks", input, signal);
}

export function updateTask(id: string, input: UpdateTaskInput, signal?: AbortSignal): Promise<Task> {
  return http.put<Task>(`/tasks/${id}`, input, signal);
}

export function deleteTask(id: string, signal?: AbortSignal): Promise<void> {
  return http.delete<void>(`/tasks/${id}`, signal);
}
