"use client";

import { useState, type FormEvent } from "react";
import { Plus } from "lucide-react";
import { Button } from "@/components/ui/Button";
import { ApiError } from "@/lib/api/http";
import type { CreateTaskInput } from "@/types/task";

interface TaskFormProps {
  onCreate: (input: CreateTaskInput) => Promise<unknown>;
}

const TITLE_MAX_LENGTH = 50;
const DESCRIPTION_MAX_LENGTH = 500;

const fieldClasses =
  "rounded-lg border-0 bg-slate-50 px-3.5 py-2.5 text-sm text-slate-900 ring-1 ring-inset ring-blue-100 transition-shadow placeholder:text-slate-400 focus:outline-none focus:ring-2 focus:ring-blue-500";

export function TaskForm({ onCreate }: TaskFormProps) {
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const trimmedTitle = title.trim();
    if (!trimmedTitle) {
      setError("O título é obrigatório.");
      return;
    }

    setIsSubmitting(true);
    setError(null);

    try {
      await onCreate({ title: trimmedTitle, description: description.trim() });
      setTitle("");
      setDescription("");
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Não foi possível criar a tarefa.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <form
      onSubmit={handleSubmit}
      className="flex flex-col gap-4 rounded-2xl bg-blue-50 p-5 shadow-sm shadow-slate-900/5 ring-1 ring-blue-100"
    >
      <div className="flex items-center gap-2">
        <span className="flex h-7 w-7 items-center justify-center rounded-lg bg-blue-100 text-blue-600">
          <Plus className="h-4 w-4" />
        </span>
        <h2 className="text-sm font-semibold text-slate-900">Nova tarefa</h2>
      </div>

      <div className="flex flex-col gap-1.5">
        <label htmlFor="task-title" className="text-xs font-medium text-slate-500">
          Título
        </label>
        <input
          id="task-title"
          value={title}
          onChange={(event) => setTitle(event.target.value)}
          maxLength={TITLE_MAX_LENGTH}
          placeholder="Ex: Revisar proposta comercial"
          className={fieldClasses}
        />
        <span className="self-end text-xs text-slate-400">
          {title.length}/{TITLE_MAX_LENGTH}
        </span>
      </div>

      <div className="flex flex-col gap-1.5">
        <label htmlFor="task-description" className="text-xs font-medium text-slate-500">
          Descrição
        </label>
        <textarea
          id="task-description"
          value={description}
          onChange={(event) => setDescription(event.target.value)}
          maxLength={DESCRIPTION_MAX_LENGTH}
          rows={3}
          placeholder="Detalhes da tarefa (opcional)"
          className={`resize-none ${fieldClasses}`}
        />
        <span className="self-end text-xs text-slate-400">
          {description.length}/{DESCRIPTION_MAX_LENGTH}
        </span>
      </div>

      {error && <p className="text-sm text-red-600">{error}</p>}

      <Button type="submit" isLoading={isSubmitting} className="self-start">
        {!isSubmitting && <Plus className="h-4 w-4" />}
        Adicionar tarefa
      </Button>
    </form>
  );
}
