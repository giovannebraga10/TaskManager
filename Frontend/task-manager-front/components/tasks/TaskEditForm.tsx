"use client";

import { useState, type FormEvent } from "react";
import { Check, X } from "lucide-react";
import { Button } from "@/components/ui/Button";
import { ApiError } from "@/lib/api/http";

interface TaskEditFormProps {
  initialTitle: string;
  initialDescription: string;
  onSave: (input: { title: string; description: string }) => Promise<unknown>;
  onCancel: () => void;
}

const TITLE_MAX_LENGTH = 50;
const DESCRIPTION_MAX_LENGTH = 500;

const fieldClasses =
  "rounded-lg border-0 bg-slate-50 px-3.5 py-2.5 text-sm text-slate-900 ring-1 ring-inset ring-slate-200 transition-shadow focus:outline-none focus:ring-2 focus:ring-blue-500";

export function TaskEditForm({ initialTitle, initialDescription, onSave, onCancel }: TaskEditFormProps) {
  const [title, setTitle] = useState(initialTitle);
  const [description, setDescription] = useState(initialDescription);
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
      await onSave({ title: trimmedTitle, description: description.trim() });
    } catch (err) {
      setError(err instanceof ApiError ? err.message : "Não foi possível salvar a tarefa.");
      setIsSubmitting(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-2.5">
      <input
        value={title}
        onChange={(event) => setTitle(event.target.value)}
        maxLength={TITLE_MAX_LENGTH}
        aria-label="Título"
        className={fieldClasses}
      />
      <textarea
        value={description}
        onChange={(event) => setDescription(event.target.value)}
        maxLength={DESCRIPTION_MAX_LENGTH}
        rows={2}
        aria-label="Descrição"
        className={`resize-none ${fieldClasses}`}
      />

      {error && <p className="text-sm text-red-600">{error}</p>}

      <div className="flex gap-2">
        <Button type="submit" variant="primary" size="sm" isLoading={isSubmitting}>
          {!isSubmitting && <Check className="h-3.5 w-3.5" />}
          Salvar
        </Button>
        <Button type="button" variant="ghost" size="sm" onClick={onCancel} disabled={isSubmitting}>
          <X className="h-3.5 w-3.5" />
          Cancelar
        </Button>
      </div>
    </form>
  );
}
