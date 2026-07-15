"use client";

import { ListTodo } from "lucide-react";
import { StatusFilter } from "@/components/tasks/StatusFilter";
import { TaskForm } from "@/components/tasks/TaskForm";
import { TaskList } from "@/components/tasks/TaskList";
import { useTasks } from "@/hooks/useTasks";

export function TasksPage() {
  const {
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
  } = useTasks();

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-6 px-4 py-10 sm:px-6">
      <header className="flex items-center gap-3">
        <span className="flex h-11 w-11 items-center justify-center rounded-2xl bg-blue-600 text-white shadow-sm shadow-blue-600/30">
          <ListTodo className="h-5 w-5" />
        </span>
        <div>
          <h1 className="text-xl font-semibold tracking-tight text-slate-900">
            Gerenciador de Tarefas
          </h1>
          <p className="text-sm text-slate-500">Crie, acompanhe e conclua suas tarefas.</p>
        </div>
      </header>

      <TaskForm onCreate={createTask} />

      <StatusFilter value={statusFilter} onChange={setStatusFilter} />

      <TaskList
        tasks={tasks}
        isLoading={isLoading}
        error={error}
        onRetry={refresh}
        onEdit={editTask}
        onComplete={completeTask}
        onDelete={removeTask}
      />
    </div>
  );
}
