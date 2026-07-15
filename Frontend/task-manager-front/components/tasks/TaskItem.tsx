"use client";

import { useState } from "react";
import { Check, Clock, Pencil, Trash2 } from "lucide-react";
import { Button } from "@/components/ui/Button";
import { StatusBadge } from "@/components/tasks/StatusBadge";
import { TaskEditForm } from "@/components/tasks/TaskEditForm";
import { ApiError } from "@/lib/api/http";
import type { Task } from "@/types/task";

interface TaskItemProps {
  task: Task;
  onEdit: (task: Task, input: { title: string; description: string }) => Promise<unknown>;
  onComplete: (task: Task) => Promise<unknown>;
  onDelete: (id: string) => Promise<unknown>;
}

function formatDate(value: string) {
  return new Date(value).toLocaleString("pt-BR", { dateStyle: "short", timeStyle: "short" });
}

export function TaskItem({ task, onEdit, onComplete, onDelete }: TaskItemProps) {
  const [isEditing, setIsEditing] = useState(false);
  const [isCompleting, setIsCompleting] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);

  const isDone = task.status === "done";

  async function handleComplete() {
    setIsCompleting(true);
    setActionError(null);

    try {
      await onComplete(task);
    } catch (err) {
      setActionError(err instanceof ApiError ? err.message : "Não foi possível concluir a tarefa.");
    } finally {
      setIsCompleting(false);
    }
  }

  async function handleDelete() {
    if (!window.confirm(`Excluir a tarefa "${task.title}"?`)) return;

    setIsDeleting(true);
    setActionError(null);

    try {
      await onDelete(task.id);
    } catch (err) {
      setActionError(err instanceof ApiError ? err.message : "Não foi possível excluir a tarefa.");
      setIsDeleting(false);
    }
  }

  async function handleSaveEdit(input: { title: string; description: string }) {
    await onEdit(task, input);
    setIsEditing(false);
  }

  if (isEditing) {
    return (
      <li className="rounded-2xl bg-blue-50 p-4 shadow-sm shadow-slate-900/5 ring-1 ring-blue-100">
        <TaskEditForm
          initialTitle={task.title}
          initialDescription={task.description}
          onSave={handleSaveEdit}
          onCancel={() => setIsEditing(false)}
        />
      </li>
    );
  }

  return (
    <li
      className={`group flex flex-col gap-3 rounded-2xl bg-blue-50 p-4 shadow-sm shadow-slate-900/5 ring-1 ring-blue-100 transition-shadow hover:shadow-md sm:flex-row sm:items-start sm:justify-between ${isDone ? "opacity-70" : ""}`}
    >
      <div className="flex flex-1 flex-col gap-1.5">
        <div className="flex flex-wrap items-center gap-2">
          <h3 className={`font-medium text-slate-900 ${isDone ? "line-through decoration-slate-400" : ""}`}>
            {task.title}
          </h3>
          <StatusBadge status={task.status} />
        </div>

        {task.description && (
          <p className="text-sm text-slate-500">{task.description}</p>
        )}

        <p className="flex items-center gap-1 text-xs text-slate-400">
          <Clock className="h-3 w-3" />
          Criada em {formatDate(task.createdAt)}
          {task.updatedAt && ` · Atualizada em ${formatDate(task.updatedAt)}`}
        </p>

        {actionError && <p className="text-sm text-red-600">{actionError}</p>}
      </div>

      <div className="flex shrink-0 flex-wrap gap-2">
        {!isDone && (
          <>
            <Button variant="secondary" size="sm" onClick={() => setIsEditing(true)}>
              <Pencil className="h-3.5 w-3.5" />
              Editar
            </Button>
            <Button variant="primary" size="sm" onClick={handleComplete} isLoading={isCompleting}>
              {!isCompleting && <Check className="h-3.5 w-3.5" />}
              Concluir
            </Button>
          </>
        )}
        <Button variant="danger" size="sm" onClick={handleDelete} isLoading={isDeleting}>
          {!isDeleting && <Trash2 className="h-3.5 w-3.5" />}
          Excluir
        </Button>
      </div>
    </li>
  );
}
