import * as React from "react";
import { cn } from "@/lib/utils";

function Textarea({ className, ...props }: React.ComponentProps<"textarea">) {
  return (
    <textarea
      className={cn(
        "min-h-32 w-full rounded-md border border-border bg-white/[0.03] px-4 py-3 text-sm text-ink placeholder:text-ink-subtle outline-none transition-colors focus:border-indigo focus:bg-white/[0.05]",
        className,
      )}
      {...props}
    />
  );
}

export { Textarea };
