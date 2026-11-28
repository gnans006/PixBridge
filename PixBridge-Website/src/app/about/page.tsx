import type { Metadata } from "next";
import { Reveal } from "@/components/motion/reveal";
import { StatsCounter } from "@/components/sections/stats-counter";
import { ValuesGrid } from "@/components/sections/values-grid";
import { CtaSection } from "@/components/sections/cta-section";

export const metadata: Metadata = {
  title: "About",
  description:
    "PixBridge Studio OS was built by photographers and engineers tired of stitching together five tools to deliver one event.",
  alternates: { canonical: "/about" },
};

export default function AboutPage() {
  return (
    <>
      <section className="pt-40 pb-10">
        <div className="mx-auto max-w-3xl px-6 text-center">
          <Reveal>
            <span className="mb-4 inline-block text-xs font-semibold uppercase tracking-[0.2em] text-gradient-bridge">
              About PixBridge
            </span>
          </Reveal>
          <Reveal delay={0.05}>
            <h1 className="text-balance text-4xl font-semibold tracking-tight text-ink sm:text-6xl">
              Built by people who&apos;ve shot the Saturday wedding
            </h1>
          </Reveal>
          <Reveal delay={0.1}>
            <p className="mx-auto mt-6 max-w-2xl text-balance text-base leading-relaxed text-ink-muted sm:text-lg">
              PixBridge started as an internal tool for a multi-photographer studio
              drowning in delivery spreadsheets and &quot;where&apos;s my photo&quot; emails. It&apos;s now
              the operating system behind studios delivering thousands of events a year.
            </p>
          </Reveal>
        </div>
      </section>

      <StatsCounter />
      <ValuesGrid />
      <CtaSection />
    </>
  );
}
