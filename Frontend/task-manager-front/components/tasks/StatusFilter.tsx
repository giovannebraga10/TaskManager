"use client";

import { CheckCircle2, Circle, ListFilter, Loader2 } from "lucide-react";
import type { ComponentType } from "react";
import type { StatusFilterValue } from "@/hooks/useTasks";
import { TASK_STATUSES, TASK_STATUS_LABELS } from "@/types/task";

interface StatusFilterProps {
  value: StatusFilterValue;
  onChange: (value: StatusFilterValue) => void;
}

const icons: Record<StatusFilterValue, ComponentType<{ className?: string }>> = {
  all: ListFilter,
  pending: Circle,
  in_progress: Loader2,
  done: CheckCircle2,
};

const options: { value: StatusFilterValue; label: string }[] = [
  { value: "all", label: "Todas" },
  ...TASK_STATUSES.map((status) => ({ value: status, label: TASK_STATUS_LABELS[status] })),
];

export function StatusFilter({ value, onChange }: StatusFilterProps) {
  return (
    <div
      className="inline-flex w-full flex-wrap gap-1 rounded-xl bg-slate-900/5 p-1"
      role="group"
      aria-label="Filtrar por status"
    >
      {options.map((option) => {
        const isActive = option.value === value;
        const Icon = icons[option.value];

        return (
          <button
            key={option.value}
            type="button"
            onClick={() => onChange(option.value)}
            className={`inline-flex flex-1 items-center justify-center gap-1.5 rounded-lg px-3 py-1.5 text-sm font-medium transition-all sm:flex-initial ${
              isActive
                ? "bg-white text-slate-900 shadow-sm"
                : "text-slate-500 hover:text-slate-700"
            }`}
          >
            <Icon className="h-3.5 w-3.5" />
            {option.label}
          </button>
        );
      })}
    </div>
  );
}
