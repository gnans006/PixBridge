"use client";

import * as React from "react";
import { Quote } from "lucide-react";
import { SectionHeading } from "@/components/sections/section-heading";
import { Marquee } from "@/components/motion/marquee";
import { TESTIMONIALS } from "@/lib/constants";

/** Infinite marquee of testimonial cards — smooth continuous motion, pauses on hover. */
export function TestimonialsCarousel() {
  return (
    <section className="py-28">
      <div className="mx-auto max-w-4xl px-6">
        <SectionHeading
          kicker="Studios on PixBridge"
          title="Trusted by studios that can't afford to miss a delivery"
        />
      </div>

      <div className="relative mt-16 [mask-image:linear-gradient(to_right,transparent,black_8%,black_92%,transparent)]">
        <Marquee className="py-2">
          {TESTIMONIALS.map((t) => (
            <div
              key={t.name}
              className="glass flex w-[22rem] shrink-0 flex-col rounded-xl p-8 text-left"
            >
              <Quote className="size-6 text-cyan/60" />
              <p className="mt-5 text-balance text-sm leading-relaxed text-ink sm:text-base">
                “{t.quote}”
              </p>
              <div className="mt-6">
                <p className="text-sm font-semibold text-ink">{t.name}</p>
                <p className="text-xs text-ink-muted">{t.role}</p>
              </div>
            </div>
          ))}
        </Marquee>
      </div>
    </section>
  );
}
