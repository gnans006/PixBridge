"use client";

import { motion } from "framer-motion";
import { StaggerGroup, staggerItem } from "@/components/motion/reveal";
import { Card, CardTitle, CardDescription } from "@/components/ui/card";

const VALUES = [
  {
    title: "Operators first",
    description:
      "Every feature ships because a studio owner asked for it on a real Saturday, not because it looked good on a roadmap slide.",
  },
  {
    title: "Automation over admin",
    description:
      "If a human has to repeat a task twice, it belongs in the product — not in a spreadsheet.",
  },
  {
    title: "Brand belongs to the studio",
    description:
      "PixBridge is infrastructure. The client experience is 100% your studio's identity, always.",
  },
];

export function ValuesGrid() {
  return (
    <section className="mx-auto max-w-6xl px-6 py-28">
      <h2 className="text-center text-3xl font-semibold tracking-tight text-ink sm:text-4xl">
        What we believe
      </h2>
      <StaggerGroup className="mt-14 grid gap-5 sm:grid-cols-3">
        {VALUES.map((value) => (
          <motion.div key={value.title} variants={staggerItem}>
            <Card className="h-full">
              <CardTitle>{value.title}</CardTitle>
              <CardDescription>{value.description}</CardDescription>
            </Card>
          </motion.div>
        ))}
      </StaggerGroup>
    </section>
  );
}
