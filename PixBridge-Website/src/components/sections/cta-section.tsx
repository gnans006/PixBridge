import Link from "next/link";
import Image from "next/image";
import { ArrowUpRight } from "lucide-react";
import { Reveal } from "@/components/motion/reveal";
import { photos } from "@/lib/photography";

export function CtaSection() {
  return (
    <section className="relative mx-auto max-w-7xl px-6 py-24 sm:py-32">
      <div className="launch-cta relative isolate grid place-items-center overflow-hidden rounded-3xl border border-white/12 px-6 py-20 text-center sm:px-16">
        <div data-parallax className="group absolute -inset-y-12 inset-x-0 -z-10">
          <Image {...photos.coast} alt="" fill sizes="(min-width: 1280px) 1180px, 95vw" className="object-cover" />
          <div className="absolute inset-0 bg-gradient-to-br from-[#0c071d]/90 via-[#150b30]/75 to-[#090912]/95" />
        </div>
        <div>
        <Reveal>
          <p className="launch-kicker mb-5">08 / YOUR NEXT EVENT</p>
          <h2 className="launch-chapter-title">Make the next delivery<br />as good as the shoot.</h2>
        </Reveal>
        <Reveal delay={0.1}>
          <p className="relative mx-auto mt-6 max-w-xl text-balance text-base leading-relaxed text-ink-muted">
            See how PixBridge could fit your studio, from first import to final download.
          </p>
        </Reveal>
        <Reveal delay={0.2}>
          <div className="relative mt-10 flex justify-center">
            <Link href="/contact" className="launch-button launch-button-primary">Request a demo <ArrowUpRight size={16} /></Link>
          </div>
        </Reveal>
        </div>
      </div>
    </section>
  );
}
