"use client";

import * as React from "react";
import Link from "next/link";
import { Check } from "lucide-react";
import { Card } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Tabs, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { StaggerGroup, staggerItem } from "@/components/motion/reveal";
import { SpotlightCard } from "@/components/motion/spotlight-card";
import { motion } from "framer-motion";
import { SectionHeading } from "@/components/sections/section-heading";
import { PRICING_PLANS } from "@/lib/constants";
import { cn } from "@/lib/utils";

export function PricingTable() {
  const [cycle, setCycle] = React.useState<"monthly" | "annual">("annual");

  return (
    <section className="mx-auto max-w-7xl px-6 py-28">
      <SectionHeading
        kicker="07 / Pricing"
        title="Room for the next shoot."
        description="Start free on a single event. Upgrade when you're ready to run every event through PixBridge."
      />

      <div className="mt-10 flex justify-center">
        <Tabs value={cycle} onValueChange={(v) => setCycle(v as "monthly" | "annual")}>
          <TabsList>
            <TabsTrigger value="monthly">Monthly</TabsTrigger>
            <TabsTrigger value="annual">Annual — save 20%</TabsTrigger>
          </TabsList>
        </Tabs>
      </div>

      <div data-parallax>
      <StaggerGroup className="mt-12 grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-4">
        {PRICING_PLANS.map((plan) => {
          const price = plan.price[cycle];
          return (
            <motion.div key={plan.name} variants={staggerItem}>
              <SpotlightCard glowing={plan.highlighted} className="rounded-xl">
              <Card
                className={cn(
                  "flex h-full flex-col",
                  plan.highlighted
                    ? "border-transparent shadow-[0_20px_60px_-20px_rgba(110,92,255,0.45)]"
                    : undefined,
                )}
              >
                {plan.highlighted && (
                  <span className="mb-4 inline-flex w-fit rounded-full bg-gradient-to-r from-indigo to-cyan px-3 py-1 text-xs font-semibold text-void">
                    Most popular
                  </span>
                )}
                <h3 className="text-xl font-semibold text-ink">{plan.name}</h3>
                <p className="mt-2 text-sm text-ink-muted">{plan.description}</p>

                <div className="mt-6">
                  {price < 0 ? (
                    <span className="text-3xl font-semibold text-ink">Custom</span>
                  ) : (
                    <>
                      <span className="text-3xl font-semibold text-ink">${price}</span>
                      <span className="text-sm text-ink-muted"> / month</span>
                    </>
                  )}
                </div>

                <ul className="mt-6 flex-1 space-y-3">
                  {plan.features.map((feature) => (
                    <li key={feature} className="flex items-start gap-2 text-sm text-ink-muted">
                      <Check className="mt-0.5 size-4 shrink-0 text-cyan" />
                      {feature}
                    </li>
                  ))}
                </ul>

                <Button
                  variant={plan.highlighted ? "primary" : "outline"}
                  className="mt-8 w-full"
                  asChild
                >
                  <Link href="/contact">{plan.cta}</Link>
                </Button>
              </Card>
              </SpotlightCard>
            </motion.div>
          );
        })}
      </StaggerGroup>
      </div>
    </section>
  );
}
