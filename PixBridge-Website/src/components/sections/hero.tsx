"use client";

import { Component, useState, type ReactNode } from "react";
import dynamic from "next/dynamic";
import Image from "next/image";
import Link from "next/link";
import { motion, useReducedMotion, type Variants } from "framer-motion";
import { ArrowDown, ArrowUpRight, Aperture } from "lucide-react";
import { BrandIntro } from "@/components/motion/brand-intro";
import { heroFrames } from "@/lib/photography";

const PhotoFieldCanvas = dynamic(() => import("@/components/three/photo-field").then((m) => m.PhotoFieldCanvas), { ssr: false });
const revealGroup: Variants = { hidden: {}, shown: { transition: { staggerChildren: 0.085 } } };
const revealItem: Variants = {
  hidden: { opacity: 0, y: 12, filter: "blur(4px)", transition: { duration: 0 } },
  shown: { opacity: 1, y: 0, filter: "blur(0px)", transition: { duration: 0.5, ease: [0.16, 1, 0.3, 1] } },
};

class SceneBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  state = { failed: false };
  static getDerivedStateFromError() { return { failed: true }; }
  render() { return this.state.failed ? null : this.props.children; }
}

export function Hero() {
  const [canvasReady, setCanvasReady] = useState(false);
  const [introActive, setIntroActive] = useState(false);
  const reduce = useReducedMotion();

  return (
    <>
    <BrandIntro onActiveChange={setIntroActive} />
    <section className="launch-hero relative isolate flex min-h-svh flex-col items-center overflow-hidden px-5 text-center" aria-labelledby="launch-headline">
      <motion.div className="relative z-10" initial={false} animate={introActive ? "hidden" : "shown"} variants={reduce ? undefined : revealGroup} inert={introActive}>
        <motion.p variants={reduce ? undefined : revealItem} className="launch-kicker inline-flex items-center gap-2 rounded-full border border-white/12 bg-white/5 px-3 py-1.5"><Aperture size={13} /> THE PHOTOGRAPHY STUDIO OS</motion.p>
        <motion.h1 variants={reduce ? undefined : revealItem} id="launch-headline" className="launch-title mt-5">The moments you capture.<br /><span>Back with the people in them.</span></motion.h1>
        <motion.p variants={reduce ? undefined : revealItem} className="mx-auto mt-5 max-w-lg text-sm leading-relaxed text-ink-muted sm:text-lg">From the first shutter click to the photo they’ll keep forever. PixBridge connects your entire studio workflow.</motion.p>
        <div className="mt-7 flex flex-wrap items-center justify-center gap-3">
          <motion.div variants={reduce ? undefined : revealItem}><Link className="launch-button launch-button-primary" href="/#find">Try Find My Photos <ArrowUpRight size={16} /></Link></motion.div>
          <motion.div variants={reduce ? undefined : revealItem}><Link className="launch-button launch-button-secondary" href="/#workflow">Explore the workflow <ArrowDown size={15} /></Link></motion.div>
        </div>
      </motion.div>
      <div data-parallax className="launch-reel relative mt-5 w-full max-w-[88rem] motion-safe:transition-opacity motion-safe:duration-500" style={{ opacity: introActive ? 0.14 : 1 }} aria-hidden="true">
        <div className="launch-orbit" />
        <div className="absolute inset-0 transition-opacity duration-500" style={{ opacity: canvasReady && !reduce ? 0 : 1 }}>
          {heroFrames.map(({ photo, x, y, angle, width }, i) => (
            <div key={photo.src} className="launch-frame" style={{ left: `${50 + x * 100}%`, top: `${50 - y * 100}%`, width: `${width * 100}%`, rotate: `${angle}rad`, zIndex: i === 2 ? 3 : i % 2 + 1 }}>
              <Image src={photo.src} alt="" fill priority={i === 2} sizes="(max-width: 640px) 57vw, 40vw" />
            </div>
          ))}
        </div>
        {!reduce && !introActive && <SceneBoundary><PhotoFieldCanvas onReady={setCanvasReady} /></SceneBoundary>}
      </div>
      <div className="launch-kicker relative mt-auto flex w-full max-w-6xl items-center justify-between gap-2 border-t border-white/10 py-4 text-ink-muted">
        <span>PIXBRIDGE / STUDIO OS</span><Link href="/#workflow" className="inline-flex items-center gap-2 transition-colors hover:text-white">SCROLL TO EXPLORE <ArrowDown size={13} /></Link>
      </div>
    </section>
    </>
  );
}