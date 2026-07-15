import { TASK_STATUS_LABELS, type TaskStatus } from "@/types/task";

const statusClasses: Record<TaskStatus, string> = {
  pending:
    "bg-amber-50 text-amber-700 ring-1 ring-inset ring-amber-600/20",
  in_progress:
    "bg-blue-50 text-blue-700 ring-1 ring-inset ring-blue-600/20",
  done: "bg-emerald-50 text-emerald-700 ring-1 ring-inset ring-emerald-600/20",
};

const dotClasses: Record<TaskStatus, string> = {
  pending: "bg-amber-500",
  in_progress: "bg-blue-500",
  done: "bg-emerald-500",
};

export function StatusBadge({ status }: { status: TaskStatus }) {
  return (
    <span
      className={`inline-flex items-center gap-1.5 rounded-full px-2.5 py-1 text-xs font-medium ${statusClasses[status]}`}
    >
      <span className={`h-1.5 w-1.5 rounded-full ${dotClasses[status]}`} />
      {TASK_STATUS_LABELS[status]}
    </span>
  );
}
