import type { Metadata } from "next";
import { Reveal } from "@/components/motion/reveal";
import { FaceSearchDemo } from "@/components/sections/face-search-demo";
import { FaceSearchPrinciples } from "@/components/sections/face-search-principles";
import { CtaSection } from "@/components/sections/cta-section";

export const metadata: Metadata = {
  title: "Find My Photos",
  description:
    "AI-powered face search lets event guests scan a selfie and instantly find every photo they appear in — no manual tagging, no waiting.",
  alternates: { canonical: "/find-my-photos" },
};

export default function FindMyPhotosPage() {
  return (
    <>
      <section className="pt-40 pb-10">
        <div className="mx-auto max-w-4xl px-6 text-center">
          <Reveal>
            <span className="mb-4 inline-block text-xs font-semibold uppercase tracking-[0.2em] text-gradient-bridge">
              Find My Photos
            </span>
          </Reveal>
          <Reveal delay={0.05}>
            <h1 className="text-balance text-4xl font-semibold tracking-tight text-ink sm:text-6xl">
              “Where&apos;s my photo?” stops being a support ticket
            </h1>
          </Reveal>
          <Reveal delay={0.1}>
            <p className="mx-auto mt-6 max-w-2xl text-balance text-base leading-relaxed text-ink-muted sm:text-lg">
              Guests scan a selfie at the gallery entrance — PixBridge returns every photo
              they appear in, ranked by confidence, instantly.
            </p>
          </Reveal>
        </div>
      </section>

      <FaceSearchDemo />
      <FaceSearchPrinciples />
      <CtaSection />
    </>
  );
}
