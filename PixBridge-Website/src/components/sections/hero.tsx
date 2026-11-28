"use client";

import { Component, useState, type ReactNode } from "react";
import dynamic from "next/dynamic";
import Image from "next/image";
import Link from "next/link";
import { motion, useReducedMotion } from "framer-motion";
import { ArrowDown, ArrowUpRight, Aperture } from "lucide-react";
import { BrandHero } from "@/components/motion/brand-hero";
import { heroFrames } from "@/lib/photography";

const PhotoFieldCanvas = dynamic(() => import("@/components/three/photo-field").then((m) => m.PhotoFieldCanvas), { ssr: false });

class SceneBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  state = { failed: false };
  static getDerivedStateFromError() { return { failed: true }; }
  render() { return this.state.failed ? null : this.props.children; }
}

export function Hero() {
  const [canvasReady, setCanvasReady] = useState(false);
  const reduce = useReducedMotion();

  return (
    <section className="launch-hero relative isolate flex min-h-svh flex-col items-center overflow-hidden px-5 text-center" aria-labelledby="launch-headline">
      <motion.div className="relative z-10" initial={reduce ? false : { opacity: 0.75, y: 18 }} animate={{ opacity: 1, y: 0 }} transition={{ duration: 0.8, ease: [0.16, 1, 0.3, 1] }}>
        <BrandHero />
        <p className="launch-kicker inline-flex items-center gap-2 rounded-full border border-white/12 bg-white/5 px-3 py-1.5"><Aperture size={13} /> THE PHOTOGRAPHY STUDIO OS</p>
        <h1 id="launch-headline" className="launch-title mt-5">The moments you capture.<br /><span>Back with the people in them.</span></h1>
        <p className="mx-auto mt-5 max-w-lg text-sm leading-relaxed text-ink-muted sm:text-lg">From the first shutter click to the photo they’ll keep forever. PixBridge connects your entire studio workflow.</p>
        <div className="mt-7 flex flex-wrap items-center justify-center gap-3">
          <Link className="launch-button launch-button-primary" href="/#find">Try Find My Photos <ArrowUpRight size={16} /></Link>
          <Link className="launch-button launch-button-secondary" href="/#workflow">Explore the workflow <ArrowDown size={15} /></Link>
        </div>
      </motion.div>
      <div data-parallax className="launch-reel relative mt-5 w-full max-w-[88rem]" aria-hidden="true">
        <div className="launch-orbit" />
        <div className="absolute inset-0 transition-opacity duration-500" style={{ opacity: canvasReady && !reduce ? 0 : 1 }}>
          {heroFrames.map(({ photo, x, y, angle, width }, i) => (
            <div key={photo.src} className="launch-frame" style={{ left: `${50 + x * 100}%`, top: `${50 - y * 100}%`, width: `${width * 100}%`, rotate: `${angle}rad`, zIndex: i === 2 ? 3 : i % 2 + 1 }}>
              <Image src={photo.src} alt="" fill priority={i === 2} sizes="(max-width: 640px) 57vw, 40vw" />
            </div>
          ))}
        </div>
        {!reduce && <SceneBoundary><PhotoFieldCanvas onReady={setCanvasReady} /></SceneBoundary>}
      </div>
      <div className="launch-kicker relative mt-auto flex w-full max-w-6xl items-center justify-between gap-2 border-t border-white/10 py-4 text-ink-muted">
        <span>PIXBRIDGE / STUDIO OS</span><Link href="/#workflow" className="inline-flex items-center gap-2 transition-colors hover:text-white">SCROLL TO EXPLORE <ArrowDown size={13} /></Link>
      </div>
    </section>
  );
}