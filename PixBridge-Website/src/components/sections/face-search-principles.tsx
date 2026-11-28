"use client";

import { motion } from "framer-motion";
import { StaggerGroup, staggerItem } from "@/components/motion/reveal";
import { Card, CardTitle, CardDescription } from "@/components/ui/card";

const PRINCIPLES = [
  {
    title: "Privacy by design",
    description:
      "Face embeddings are mathematical vectors, not photos of faces — they can't be reverse-engineered into an image, and guests control when a scan runs.",
  },
  {
    title: "Sub-second matching",
    description:
      "Vector search returns ranked matches against thousands of event photos in well under a second, even on mobile data.",
  },
  {
    title: "No manual tagging",
    description:
      "Faces are indexed automatically at ingestion — editors never spend time labeling who's in which photo.",
  },
];

export function FaceSearchPrinciples() {
  return (
    <section className="mx-auto max-w-6xl px-6 py-20">
      <StaggerGroup className="grid gap-5 sm:grid-cols-3">
        {PRINCIPLES.map((p) => (
          <motion.div key={p.title} variants={staggerItem}>
            <Card className="h-full">
              <CardTitle>{p.title}</CardTitle>
              <CardDescription>{p.description}</CardDescription>
            </Card>
          </motion.div>
        ))}
      </StaggerGroup>
    </section>
  );
}
