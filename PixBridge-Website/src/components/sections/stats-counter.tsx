"use client";

import { AnimatedCounter } from "@/components/motion/animated-counter";
import { StaggerGroup, staggerItem } from "@/components/motion/reveal";
import { motion } from "framer-motion";
import { STATS } from "@/lib/constants";

export function StatsCounter() {
  return (
    <section className="border-b border-border">
      <StaggerGroup className="mx-auto grid max-w-6xl grid-cols-2 gap-8 px-6 py-16 sm:grid-cols-4">
        {STATS.map((stat) => (
          <motion.div key={stat.label} variants={staggerItem} className="text-center">
            <p className="text-3xl font-semibold tracking-tight text-ink sm:text-4xl">
              <AnimatedCounter value={stat.value} suffix={stat.suffix} decimals={"decimals" in stat ? stat.decimals : 0} />
            </p>
            <p className="mt-2 text-sm text-ink-muted">{stat.label}</p>
          </motion.div>
        ))}
      </StaggerGroup>
    </section>
  );
}
