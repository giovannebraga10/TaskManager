"use client";

import { useCallback, useEffect, useState, useTransition } from "react";
import { ApiError } from "@/lib/api/http";
import * as tasksApi from "@/lib/api/tasksApi";
import type { CreateTaskInput, Task, TaskStatus } from "@/types/task";

export type StatusFilterValue = TaskStatus | "all";

export function useTasks() {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [statusFilter, setStatusFilter] = useState<StatusFilterValue>("all");
  const [isLoading, startTransition] = useTransition();

  const refresh = useCallback(() => {
    startTransition(async () => {
      setError(null);

      try {
        const result = await tasksApi.getTasks(statusFilter === "all" ? undefined : statusFilter);
        setTasks(result);
      } catch (err) {
        setError(err instanceof ApiError ? err.message : "Não foi possível carregar as tarefas.");
      }
    });
  }, [statusFilter]);

  useEffect(() => {
    refresh();
  }, [refresh]);

  const applyUpdate = useCallback(
    (updated: Task) => {
      setTasks((current) => {
        if (statusFilter !== "all" && updated.status !== statusFilter) {
          return current.filter((task) => task.id !== updated.id);
        }
        return current.map((task) => (task.id === updated.id ? updated : task));
      });
    },
    [statusFilter],
  );

  const createTask = useCallback(
    async (input: CreateTaskInput) => {
      const created = await tasksApi.createTask(input);

      setTasks((current) => {
        if (statusFilter !== "all" && created.status !== statusFilter) return current;
        return [created, ...current];
      });

      return created;
    },
    [statusFilter],
  );

  const editTask = useCallback(
    async (task: Task, input: { title: string; description: string }) => {
      const updated = await tasksApi.updateTask(task.id, {
        title: input.title,
        description: input.description,
        status: task.status,
      });

      applyUpdate(updated);
      return updated;
    },
    [applyUpdate],
  );

  const completeTask = useCallback(
    async (task: Task) => {
      const updated = await tasksApi.updateTask(task.id, {
        title: task.title,
        description: task.description,
        status: "done",
      });

      applyUpdate(updated);
      return updated;
    },
    [applyUpdate],
  );

  const removeTask = useCallback(async (id: string) => {
    await tasksApi.deleteTask(id);
    setTasks((current) => current.filter((task) => task.id !== id));
  }, []);

  return {
    tasks,
    isLoading,
    error,
    statusFilter,
    setStatusFilter,
    refresh,
    createTask,
    editTask,
    completeTask,
    removeTask,
  };
}
