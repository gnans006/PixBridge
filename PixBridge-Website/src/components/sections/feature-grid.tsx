"use client";

import {
  ScanFace,
  FolderSync,
  Palette,
  QrCode,
  Stamp,
  Users,
  ShieldCheck,
  BarChart3,
  type LucideIcon,
} from "lucide-react";
import { Card, CardTitle, CardDescription } from "@/components/ui/card";
import { StaggerGroup, staggerItem } from "@/components/motion/reveal";
import { motion } from "framer-motion";
import { SectionHeading } from "@/components/sections/section-heading";
import { FEATURES } from "@/lib/constants";

const ICONS: Record<string, LucideIcon> = {
  ScanFace,
  FolderSync,
  Palette,
  QrCode,
  Stamp,
  Users,
  ShieldCheck,
  BarChart3,
};

export function FeatureGrid() {
  return (
    <section className="mx-auto max-w-7xl px-6 py-28">
      <SectionHeading
        kicker="Platform"
        title="Everything a studio needs, nothing it doesn't"
        description="PixBridge replaces the stack of spreadsheets, delivery tools, and manual culling with one connected system."
      />

      <StaggerGroup className="mt-16 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
        {FEATURES.map((feature) => {
          const Icon = ICONS[feature.icon];
          return (
            <motion.div key={feature.title} variants={staggerItem}>
              <Card className="group h-full hover:-translate-y-1">
                <div className="flex size-11 items-center justify-center rounded-md bg-gradient-to-br from-indigo/20 to-cyan/10 text-cyan transition-transform group-hover:scale-110">
                  <Icon className="size-5" />
                </div>
                <CardTitle className="mt-5">{feature.title}</CardTitle>
                <CardDescription>{feature.description}</CardDescription>
              </Card>
            </motion.div>
          );
        })}
      </StaggerGroup>
    </section>
  );
}
