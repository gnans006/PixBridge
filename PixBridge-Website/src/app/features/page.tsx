import type { Metadata } from "next";
import Link from "next/link";
import { ArrowUpRight } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Reveal } from "@/components/motion/reveal";
import { FeatureGrid } from "@/components/sections/feature-grid";
import { ArchitectureSection } from "@/components/sections/architecture-section";
import { ScrollStory } from "@/components/sections/scroll-story";
import { StudioOsShowcase } from "@/components/sections/studio-os-showcase";
import { CtaSection } from "@/components/sections/cta-section";

export const metadata: Metadata = {
  title: "Features",
  description:
    "Explore PixBridge's AI face search, hot-folder ingestion, branded galleries, QR guest access, watermarking, and studio operations tooling.",
  alternates: { canonical: "/features" },
};

export default function FeaturesPage() {
  return (
    <>
      <section className="relative overflow-hidden pt-40 pb-20">
        <div className="absolute inset-0 bg-grid opacity-30 [mask-image:radial-gradient(ellipse_70%_60%_at_50%_0%,black,transparent)]" />
        <div className="relative mx-auto max-w-4xl px-6 text-center">
          <Reveal>
            <h1 className="text-balance text-4xl font-semibold tracking-tight text-ink sm:text-6xl">
              Every feature a studio&apos;s operations team actually needs
            </h1>
          </Reveal>
          <Reveal delay={0.1}>
            <p className="mx-auto mt-6 max-w-2xl text-balance text-base leading-relaxed text-ink-muted sm:text-lg">
              Not a gallery plugin — a complete operating system for event capture,
              AI processing, branding, and delivery.
            </p>
          </Reveal>
          <Reveal delay={0.2}>
            <div className="mt-10 flex justify-center">
              <Button size="lg" asChild>
                <Link href="/contact">
                  Request a demo <ArrowUpRight />
                </Link>
              </Button>
            </div>
          </Reveal>
        </div>
      </section>

      <FeatureGrid />
      <ScrollStory />
      <StudioOsShowcase />
      <ArchitectureSection />
      <CtaSection />
    </>
  );
}
