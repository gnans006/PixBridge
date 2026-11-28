"use client";

import { useEffect, useRef, useState } from "react";
import Image from "next/image";
import gsap from "gsap";
import { ScrollTrigger } from "gsap/ScrollTrigger";
import { AnimatePresence, motion, useReducedMotion } from "framer-motion";
import { photos } from "@/lib/photography";

const stages = [
  { label: "Capture", title: "It starts with the shutter.", copy: "Import the event into one workspace and keep shooting. The photos have a place to land.", photo: photos.wedding },
  { label: "Index", title: "A thousand frames, in order.", copy: "Organize the shoot into a searchable event library without rebuilding a folder tree.", photo: photos.reception },
  { label: "AI Recognition", title: "Find the faces in the crowd.", copy: "Face recognition connects photos that feature the same guest across the event.", photo: photos.portrait },
  { label: "Gallery Creation", title: "Make it unmistakably yours.", copy: "Publish a gallery with your studio’s visual identity, not someone else’s template.", photo: photos.couple },
  { label: "Photo Search", title: "One selfie replaces the scroll.", copy: "Guests can look for their own photos without sorting through the entire event.", photo: photos.corporate },
  { label: "Memory Delivery", title: "The photos find their people.", copy: "Send guests back to the moments they came for, in a gallery they can keep coming back to.", photo: photos.coast },
] as const;

export function ScrollStory() {
  const root = useRef<HTMLElement>(null);
  const [active, setActive] = useState(0);
  const reduce = useReducedMotion();

  useEffect(() => {
    const node = root.current;
    if (!node) return;
    gsap.registerPlugin(ScrollTrigger);
    const context = gsap.context(() => {
      node.querySelectorAll<HTMLElement>("[data-story-step]").forEach((step, index) => {
        ScrollTrigger.create({ trigger: step, start: "top 55%", end: "bottom 55%", onToggle: (trigger) => { if (trigger.isActive) setActive(index); } });
      });
    }, node);
    return () => context.revert();
  }, []);

  return (
    <section ref={root} className="mx-auto max-w-7xl px-6 py-24 sm:py-32" aria-labelledby="story-title">
      <p className="launch-kicker">01 / THE WORKFLOW</p>
      <h2 id="story-title" className="launch-chapter-title mt-4 max-w-3xl">From shutter click<br />to a memory delivered.</h2>
      <div className="mt-12 grid gap-12 lg:grid-cols-[1.2fr_0.8fr] lg:gap-20">
        <div className="hidden self-start lg:sticky lg:top-28 lg:block">
          <div data-parallax className="launch-story-visual relative isolate aspect-[4/3] overflow-hidden rounded-3xl border border-white/10 bg-surface">
            <AnimatePresence initial={false}>
              <motion.div key={active} className="absolute inset-0" initial={reduce ? false : { opacity: 0, scale: 1.07 }} animate={{ opacity: 1, scale: 1 }} exit={{ opacity: 0 }} transition={{ duration: reduce ? 0 : 0.6 }}>
                <Image src={stages[active].photo.src} alt={stages[active].photo.alt} fill sizes="(min-width: 1024px) 55vw, 95vw" className="object-cover" />
              </motion.div>
            </AnimatePresence>
            <div className="absolute inset-x-0 bottom-0 flex justify-between bg-gradient-to-t from-black/85 to-transparent px-6 pt-20 pb-6 font-mono text-xs tracking-widest"><span>{stages[active].label.toUpperCase()}</span><span>{String(active + 1).padStart(2, "0")} / 06</span></div>
          </div>
          <nav aria-label="Workflow stages" className="mt-4 flex flex-wrap gap-2">
            {stages.map(({ label }, index) => <a key={label} href={`#workflow-step-${index + 1}`} aria-current={active === index ? "step" : undefined} onClick={() => setActive(index)} className="launch-step-link">{label}</a>)}
          </nav>
        </div>
        <ol className="border-l border-white/12 pl-6 sm:pl-10">
          {stages.map(({ label, title, copy, photo }, index) => (
            <li key={label} id={`workflow-step-${index + 1}`} data-story-step className="group relative flex scroll-mt-44 flex-col justify-center py-8 lg:min-h-[36svh]">
              <span className="absolute top-11 -left-[29px] size-2.5 rounded-full border border-violet-300 bg-void transition-colors group-hover:bg-violet-300 sm:-left-[45px] lg:top-1/2" />
              <p className="launch-kicker">0{index + 1} / {label}</p>
              <h3 className="mt-3 text-balance text-3xl font-semibold tracking-tight sm:text-4xl">{title}</h3>
              <p className="mt-4 max-w-sm leading-relaxed text-ink-muted">{copy}</p>
              <div data-parallax className="relative mt-5 aspect-video overflow-hidden rounded-xl lg:hidden"><Image src={photo.src} alt={photo.alt} fill sizes="90vw" className="object-cover" /></div>
            </li>
          ))}
        </ol>
      </div>
    </section>
  );
}