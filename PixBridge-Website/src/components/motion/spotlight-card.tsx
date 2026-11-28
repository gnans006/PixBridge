"use client";

import * as React from "react";
import { cn } from "@/lib/utils";

/** Wraps a card with a cursor-following radial spotlight and (optionally) an animated gradient border. */
export function SpotlightCard({
  children,
  className,
  glowing = false,
}: {
  children: React.ReactNode;
  className?: string;
  glowing?: boolean;
}) {
  const ref = React.useRef<HTMLDivElement>(null);

  const handleMove = (e: React.MouseEvent<HTMLDivElement>) => {
    const el = ref.current;
    if (!el) return;
    const rect = el.getBoundingClientRect();
    el.style.setProperty("--spot-x", `${e.clientX - rect.left}px`);
    el.style.setProperty("--spot-y", `${e.clientY - rect.top}px`);
  };

  return (
    <div
      ref={ref}
      onMouseMove={handleMove}
      className={cn("group/spotlight relative h-full", glowing && "p-px", className)}
    >
      {glowing && (
        <div className="absolute inset-0 rounded-[inherit] bg-[conic-gradient(from_var(--border-angle),#6e5cff,#22d3ee,#f2b544,#6e5cff)] opacity-70 [animation:border-spin_6s_linear_infinite]" />
      )}
      <div
        className={cn(
          "relative h-full rounded-[inherit]",
          glowing ? "bg-surface" : "",
        )}
      >
        <div
          className="pointer-events-none absolute inset-0 rounded-[inherit] opacity-0 transition-opacity duration-300 group-hover/spotlight:opacity-100"
          style={{
            background:
              "radial-gradient(360px circle at var(--spot-x, 50%) var(--spot-y, 50%), rgba(110,92,255,0.18), transparent 70%)",
          }}
        />
        {children}
      </div>
    </div>
  );
}
