import type { Metadata } from "next";
import { Reveal } from "@/components/motion/reveal";
import { PricingTable } from "@/components/sections/pricing-table";
import { FaqAccordion } from "@/components/sections/faq-accordion";
import { CtaSection } from "@/components/sections/cta-section";

export const metadata: Metadata = {
  title: "Pricing",
  description:
    "Transparent, usage-based pricing for studios of any size — from a single event trial to multi-branch self-hosted deployments.",
  alternates: { canonical: "/pricing" },
};

export default function PricingPage() {
  return (
    <>
      <section className="pt-40 pb-4">
        <div className="mx-auto max-w-3xl px-6 text-center">
          <Reveal>
            <h1 className="text-balance text-4xl font-semibold tracking-tight text-ink sm:text-6xl">
              Simple pricing, no surprise overages
            </h1>
          </Reveal>
          <Reveal delay={0.1}>
            <p className="mx-auto mt-6 max-w-xl text-balance text-base leading-relaxed text-ink-muted sm:text-lg">
              Start free. Upgrade only when your studio is ready to run every event
              through PixBridge.
            </p>
          </Reveal>
        </div>
      </section>

      <PricingTable />
      <FaqAccordion />
      <CtaSection />
    </>
  );
}
