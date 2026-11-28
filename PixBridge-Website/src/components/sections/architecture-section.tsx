"use client";

import { motion } from "framer-motion";
import { SectionHeading } from "@/components/sections/section-heading";
import { ARCHITECTURE_LAYERS } from "@/lib/constants";

export function ArchitectureSection() {
  return (
    <section className="mx-auto max-w-6xl px-6 py-28">
      <SectionHeading
        kicker="Product Architecture"
        title="One platform, four connected layers"
        description="Every layer is built on the same event-sourced core — so capture, AI, branding, and operations never drift out of sync."
      />

      <div className="relative mt-16 space-y-4">
        {ARCHITECTURE_LAYERS.map((layer, i) => (
          <motion.div
            key={layer.name}
            initial={{ opacity: 0, x: -20 }}
            whileInView={{ opacity: 1, x: 0 }}
            viewport={{ once: true, margin: "-80px" }}
            transition={{ duration: 0.6, delay: i * 0.08, ease: [0.16, 1, 0.3, 1] }}
            className="glass flex flex-col gap-4 rounded-lg p-6 sm:flex-row sm:items-center sm:gap-8"
          >
            <span className="font-mono text-xs text-ink-subtle sm:w-8">0{i + 1}</span>
            <div className="sm:w-64">
              <h3 className="text-lg font-semibold text-ink">{layer.name}</h3>
            </div>
            <div className="h-px w-full bg-border sm:h-10 sm:w-px" />
            <p className="text-sm leading-relaxed text-ink-muted">{layer.detail}</p>
          </motion.div>
        ))}
      </div>
    </section>
  );
}
