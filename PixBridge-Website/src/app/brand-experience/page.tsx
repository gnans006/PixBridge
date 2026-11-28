import type { Metadata } from "next";
import { Reveal } from "@/components/motion/reveal";
import { BrandShowcase } from "@/components/sections/brand-showcase";
import { CtaSection } from "@/components/sections/cta-section";

export const metadata: Metadata = {
  title: "Brand Experience",
  description:
    "Custom domains, logos, colors, and watermarking — PixBridge galleries carry your studio's brand, not ours.",
  alternates: { canonical: "/brand-experience" },
};

export default function BrandExperiencePage() {
  return (
    <>
      <section className="pt-40 pb-10">
        <div className="mx-auto max-w-4xl px-6 text-center">
          <Reveal>
            <span className="mb-4 inline-block text-xs font-semibold uppercase tracking-[0.2em] text-gradient-gold">
              Brand Experience
            </span>
          </Reveal>
          <Reveal delay={0.05}>
            <h1 className="text-balance text-4xl font-semibold tracking-tight text-ink sm:text-6xl">
              Clients should remember your studio, not ours
            </h1>
          </Reveal>
          <Reveal delay={0.1}>
            <p className="mx-auto mt-6 max-w-2xl text-balance text-base leading-relaxed text-ink-muted sm:text-lg">
              Every gallery your guests see is wearing your logo, your colors, your domain,
              and your watermark — applied automatically at delivery time.
            </p>
          </Reveal>
        </div>
      </section>

      <BrandShowcase />
      <CtaSection />
    </>
  );
}
