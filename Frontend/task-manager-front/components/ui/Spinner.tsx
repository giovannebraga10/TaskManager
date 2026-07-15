import { Loader2 } from "lucide-react";

interface SpinnerProps {
  size?: "sm" | "md";
  className?: string;
}

export function Spinner({ size = "md", className = "" }: SpinnerProps) {
  const dimension = size === "sm" ? "h-4 w-4" : "h-6 w-6";

  return <Loader2 className={`animate-spin ${dimension} ${className}`} aria-label="Carregando" />;
}
