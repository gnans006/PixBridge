"use client";

import * as React from "react";
import Image from "next/image";
import { motion, useInView, useReducedMotion } from "framer-motion";
import { SectionHeading } from "@/components/sections/section-heading";
import { photos } from "@/lib/photography";

type Node = { id: number; x: number; y: number; matched: boolean };

const NODES: Node[] = Array.from({ length: 22 }, (_, i) => ({
  id: i,
  x: 8 + ((i * 37) % 84),
  y: 10 + ((i * 53) % 80),
  matched: i % 4 === 0,
}));

const CENTER = { x: 50, y: 48 };

/** Futuristic AI visualization — floating face-vector nodes with pulsing match lines to a central scan point. */
export function AiVisualization() {
  const ref = React.useRef<HTMLElement>(null);
  const visual = React.useRef<HTMLDivElement>(null);
  const inView = useInView(visual, { amount: 0.2 });
  const reduced = useReducedMotion();
  const gradient = React.useId();

  return (
    <section ref={ref} className="relative mx-auto max-w-6xl px-6 py-28">
      <SectionHeading
        kicker="05 / The AI Layer"
        title="A face becomes a search."
        description="This visualization shows how face vectors connect a selfie to candidate photos in an event gallery."
      />

      <div ref={visual} data-parallax className="group relative mt-12 aspect-[16/10] min-h-64 overflow-hidden rounded-3xl border border-border bg-surface/60 transition-colors hover:border-violet-300/40" aria-hidden="true">
        <div className="absolute inset-0 bg-grid opacity-20" />
        <div className="absolute inset-0 bg-[radial-gradient(ellipse_55%_55%_at_50%_48%,rgba(110,92,255,0.22),transparent)]" />

        <svg className="absolute inset-0 size-full" viewBox="0 0 100 100" preserveAspectRatio="none">
          {NODES.filter((n) => n.matched).map((n) => (
            <motion.line
              key={n.id}
              x1={n.x}
              y1={n.y}
              x2={CENTER.x}
              y2={CENTER.y}
              stroke={`url(#${gradient})`}
              strokeWidth={0.25}
              initial={reduced ? false : { pathLength: 0, opacity: 0 }}
              animate={inView || reduced ? { pathLength: 1, opacity: 0.7 } : {}}
              transition={{ duration: reduced ? 0 : 1.2, delay: reduced ? 0 : 0.3 + n.id * 0.04, ease: "easeOut" }}
            />
          ))}
          <defs>
            <linearGradient id={gradient} x1="0" y1="0" x2="1" y2="1">
              <stop offset="0%" stopColor="#22d3ee" />
              <stop offset="100%" stopColor="#6e5cff" />
            </linearGradient>
          </defs>
        </svg>

        {NODES.map((n) => (
          <motion.span
            key={n.id}
            className={`absolute flex items-center justify-center rounded-full ${
              n.matched
                ? "size-2.5 bg-cyan shadow-[0_0_14px_3px_rgba(34,211,238,0.6)]"
                : "size-1.5 bg-ink-subtle/50"
            }`}
            style={{ left: `${n.x}%`, top: `${n.y}%` }}
            initial={reduced ? false : { opacity: 0, scale: 0 }}
            animate={inView || reduced ? { opacity: 1, scale: 1 } : {}}
            transition={{ duration: reduced ? 0 : 0.5, delay: reduced ? 0 : n.id * 0.03 }}
          >
            {n.matched && inView && !reduced && (
              <motion.span
                className="absolute size-2.5 rounded-full bg-cyan"
                animate={{ scale: [1, 2.4], opacity: [0.6, 0] }}
                transition={{ duration: 1.8, repeat: Infinity, ease: "easeOut", delay: n.id * 0.1 }}
              />
            )}
          </motion.span>
        ))}

        <div
          className="absolute size-20 overflow-hidden rounded-full border-2 border-violet-300 shadow-[0_0_34px_#8867ffb0] transition-shadow group-hover:shadow-[0_0_48px_#a08bff] sm:size-28"
          style={{ left: `${CENTER.x}%`, top: `${CENTER.y}%`, translate: "-50% -50%" }}
        >
          <Image {...photos.portrait} alt="" fill sizes="112px" className="object-cover" />
        </div>
      </div>
    </section>
  );
}
