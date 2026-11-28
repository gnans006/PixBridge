import * as React from "react";
import { cn } from "@/lib/utils";

function Input({ className, ...props }: React.ComponentProps<"input">) {
  return (
    <input
      className={cn(
        "h-12 w-full rounded-md border border-border bg-white/[0.03] px-4 text-sm text-ink placeholder:text-ink-subtle outline-none transition-colors focus:border-indigo focus:bg-white/[0.05]",
        className,
      )}
      {...props}
    />
  );
}

export { Input };
