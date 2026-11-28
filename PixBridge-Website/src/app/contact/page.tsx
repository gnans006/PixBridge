import type { Metadata } from "next";
import { Mail, MessageCircle, MapPin } from "lucide-react";
import { Reveal } from "@/components/motion/reveal";
import { DemoForm } from "@/components/sections/demo-form";
import { SITE } from "@/lib/constants";

export const metadata: Metadata = {
  title: "Contact",
  description:
    "Contact PixBridge to request a walkthrough for your photography studio.",
  alternates: { canonical: "/contact" },
};

const CHANNELS = [
  { icon: Mail, label: SITE.email, detail: "General & sales inquiries" },
  { icon: MessageCircle, label: "Live chat", detail: "In-app for Premium & Enterprise plans" },
  { icon: MapPin, label: "Remote-first", detail: "Supporting studios worldwide" },
];

export default function ContactPage() {
  return (
    <section className="pt-40 pb-28">
      <div className="mx-auto grid max-w-6xl gap-16 px-6 lg:grid-cols-[1fr_1.2fr]">
        <div>
          <Reveal>
            <span className="mb-4 inline-block text-xs font-semibold uppercase tracking-[0.2em] text-gradient-bridge">
              Contact
            </span>
          </Reveal>
          <Reveal delay={0.05}>
            <h1 className="text-balance text-4xl font-semibold tracking-tight text-ink sm:text-5xl">
              Let&apos;s get your studio on PixBridge
            </h1>
          </Reveal>
          <Reveal delay={0.1}>
            <p className="mt-6 max-w-md text-balance text-base leading-relaxed text-ink-muted">
              Tell us about your events and we&apos;ll tailor a walkthrough of PixBridge to
              your workflow — AI face search, branding, licensing, or all three.
            </p>
          </Reveal>

          <div className="mt-10 space-y-6">
            {CHANNELS.map(({ icon: Icon, label, detail }) => (
              <div key={label} className="flex items-start gap-4">
                <span className="flex size-10 shrink-0 items-center justify-center rounded-full bg-white/[0.05] text-cyan">
                  <Icon className="size-4" />
                </span>
                <div>
                  <p className="text-sm font-medium text-ink">{label}</p>
                  <p className="text-sm text-ink-muted">{detail}</p>
                </div>
              </div>
            ))}
          </div>
        </div>

        <Reveal delay={0.1}>
          <DemoForm />
        </Reveal>
      </div>
    </section>
  );
}
