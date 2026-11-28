"use client";

import { useEffect, useRef, type ReactNode } from "react";
import { motion, MotionConfig, useReducedMotion } from "framer-motion";
import gsap from "gsap";
import { ScrollTrigger } from "gsap/ScrollTrigger";

export function LaunchExperience({ children }: { children: ReactNode }) {
  const root = useRef<HTMLDivElement>(null);
  const progress = useRef<HTMLDivElement>(null);
  useEffect(() => {
    const node = root.current;
    if (!node) return;
    gsap.registerPlugin(ScrollTrigger);
    const media = gsap.matchMedia(node);
    media.add("(prefers-reduced-motion: no-preference)", () => {
      gsap.to(progress.current, { scaleX: 1, ease: "none", scrollTrigger: { trigger: node, start: "top top", end: "bottom bottom", scrub: true } });
      node.querySelectorAll<HTMLElement>("[data-parallax]").forEach((target) => {
        gsap.fromTo(target, { y: 18 }, {
          y: -18,
          ease: "none",
          scrollTrigger: { trigger: target.closest("[data-chapter]") ?? target, start: "top bottom", end: "bottom top", scrub: 0.8 },
        });
      });
    });
    return () => media.revert();
  }, []);

  return <MotionConfig reducedMotion="user"><div ref={root} className="launch-experience"><div ref={progress} aria-hidden="true" className="launch-progress" />{children}</div></MotionConfig>;
}

export function LaunchChapter({ id, children }: { id: string; children: ReactNode }) {
  const reduced = useReducedMotion();
  return (
    <div id={id} data-chapter className="launch-chapter scroll-mt-20">
      {id !== "intro" && <motion.div aria-hidden="true" className="launch-chapter-rule" initial={reduced ? false : { scaleX: 0.08 }} whileInView={{ scaleX: 1 }} viewport={{ once: true }} transition={{ duration: reduced ? 0 : 0.85, ease: [0.16, 1, 0.3, 1] }} />}
      {children}
    </div>
  );
}