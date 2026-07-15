"use client";

import { ClipboardList } from "lucide-react";
import { ErrorBanner } from "@/components/ui/ErrorBanner";
import { TaskItem } from "@/components/tasks/TaskItem";
import type { Task } from "@/types/task";

interface TaskListProps {
  tasks: Task[];
  isLoading: boolean;
  error: string | null;
  onRetry: () => void;
  onEdit: (task: Task, input: { title: string; description: string }) => Promise<unknown>;
  onComplete: (task: Task) => Promise<unknown>;
  onDelete: (id: string) => Promise<unknown>;
}

function TaskCardSkeleton() {
  return (
    <div className="flex animate-pulse flex-col gap-3 rounded-2xl bg-blue-50 p-4 shadow-sm shadow-slate-900/5 ring-1 ring-blue-100">
      <div className="flex items-center gap-2">
        <div className="h-4 w-40 rounded bg-slate-200" />
        <div className="h-5 w-16 rounded-full bg-slate-100" />
      </div>
      <div className="h-3 w-64 rounded bg-slate-100" />
      <div className="h-2.5 w-32 rounded bg-slate-100" />
    </div>
  );
}

export function TaskList({ tasks, isLoading, error, onRetry, onEdit, onComplete, onDelete }: TaskListProps) {
  if (isLoading) {
    return (
      <div className="flex flex-col gap-3">
        <TaskCardSkeleton />
        <TaskCardSkeleton />
        <TaskCardSkeleton />
      </div>
    );
  }

  if (error) {
    return <ErrorBanner message={error} onRetry={onRetry} />;
  }

  if (tasks.length === 0) {
    return (
      <div className="flex flex-col items-center gap-3 rounded-2xl border border-dashed border-slate-300 py-12 text-center">
        <span className="flex h-11 w-11 items-center justify-center rounded-full bg-slate-100 text-slate-400">
          <ClipboardList className="h-5 w-5" />
        </span>
        <p className="text-sm text-slate-500">Nenhuma tarefa encontrada.</p>
      </div>
    );
  }

  return (
    <ul className="flex flex-col gap-3">
      {tasks.map((task) => (
        <TaskItem key={task.id} task={task} onEdit={onEdit} onComplete={onComplete} onDelete={onDelete} />
      ))}
    </ul>
  );
}
