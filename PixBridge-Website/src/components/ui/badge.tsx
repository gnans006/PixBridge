import * as React from "react";
import { cn } from "@/lib/utils";

function Badge({ className, ...props }: React.ComponentProps<"span">) {
  return (
    <span
      className={cn(
        "inline-flex items-center gap-1.5 rounded-full border border-border-strong bg-white/[0.04] px-3 py-1 text-xs font-medium text-ink-muted",
        className,
      )}
      {...props}
    />
  );
}

export { Badge };
