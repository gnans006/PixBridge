"use client";

import { useEffect, useRef, useSyncExternalStore, type PointerEvent } from "react";
import dynamic from "next/dynamic";
import { animate, motion, useAnimate, useInView, useMotionValue, useScroll, useSpring, useTransform } from "framer-motion";
import { BrandSymbol } from "./brand-symbol";

const BrandLensScene = dynamic(() => import("@/components/three/brand-lens-scene").then((m) => m.BrandLensScene), { ssr: false });
const motionQuery = "(prefers-reduced-motion: no-preference)";
const desktopQuery = "(min-width: 1024px) and (hover: hover) and (pointer: fine)";
const ease = [0.16, 1, 0.3, 1] as const;
const spring = { stiffness: 180, damping: 24, mass: 0.65 };

// Render the finished, motionless mark in the server HTML and until preferences are known.
const serverPreference = () => false;
function mediaPreference(condition: string) {
  return {
    subscribe(notify: () => void) {
      const query = window.matchMedia(condition);
      query.addEventListener("change", notify);
      return () => query.removeEventListener("change", notify);
    },
    read: () => window.matchMedia(condition).matches,
  };
}
const motionPreference = mediaPreference(motionQuery);
const desktopPreference = mediaPreference(desktopQuery);

export function BrandHero() {
  const enabled = useSyncExternalStore(motionPreference.subscribe, motionPreference.read, serverPreference);
  return <BrandHeroMark key={enabled ? "motion" : "static"} enabled={enabled} />;
}

function BrandHeroMark({ enabled }: { enabled: boolean }) {
  const target = useRef<HTMLDivElement>(null);
  const desktop = useSyncExternalStore(desktopPreference.subscribe, desktopPreference.read, serverPreference);
  const hasEntered = useInView(target, { amount: 0.6, once: true });
  const [scope, play] = useAnimate<HTMLDivElement>();
  const { scrollYProgress } = useScroll({ target, offset: ["start 90%", "start 18%"] });
  const revealY = useTransform(scrollYProgress, [0, 1], [12, 0]);
  const revealMask = useTransform(scrollYProgress, [0, 1], ["inset(12% 0% 0% 0%)", "inset(0% 0% 0% 0%)"]);
  const x = useSpring(0, spring);
  const y = useSpring(0, spring);
  const rotateY = useTransform(x, [-1, 1], [-9, 9]);
  const rotateX = useTransform(y, [-1, 1], [8, -8]);
  const focus = useMotionValue(0);

  useEffect(() => {
    if (!enabled || !hasEntered) return;
    let sequence: ReturnType<typeof play> | undefined;
    let focusRun: ReturnType<typeof animate> | undefined;
    const frame = requestAnimationFrame(() => {
      focusRun = animate(focus, [1, 0], { duration: 0.28, ease });
      sequence = play([
        ["[data-glint]", { x: [-18, 19], opacity: [0, 0.85, 0] }, { at: 0, duration: 0.34, ease }],
        ["[data-bridge-reveal]", { x: [-215, -215, 0] }, { at: 0, duration: 0.54, times: [0, 0.41, 1], ease: ["linear", [0.66, 0, 0.25, 1]] }],
        ["[data-bridge-light]", { pathLength: [0, 1], opacity: [0, 0.9, 0] }, { at: 0.22, duration: 0.38, ease }],
        ["[data-scan]", { y: [-25, 25], opacity: [0, 0.9, 0] }, { at: 0.48, duration: 0.37, ease: "linear" }],
        ["[data-scan-dot]", { opacity: [0, 0.65, 0] }, { at: 0.58, duration: 0.24 }],
        ["[data-match]", { scale: [0.5, 1.35], opacity: [0, 1, 0] }, { at: 0.69, duration: 0.31, ease }],
        ["[data-arrow-reveal]", { x: [-170, -170, 0] }, { at: 0, duration: 1.2, times: [0, 0.65, 1], ease: ["linear", ease] }],
        ["[data-delivery-trail]", { x: [0, 35], y: [0, -35], opacity: [0, 1, 0] }, { at: 0.91, duration: 0.29, ease: "linear" }],
      ]);
    });
    return () => {
      cancelAnimationFrame(frame);
      sequence?.stop();
      focusRun?.stop();
    };
  }, [enabled, focus, hasEntered, play]);

  function move(event: PointerEvent<HTMLDivElement>) {
    if (!enabled || event.pointerType !== "mouse" || !window.matchMedia("(any-pointer: fine)").matches) return;
    const { left, top, width, height } = event.currentTarget.getBoundingClientRect();
    x.set((event.clientX - left) / width * 2 - 1);
    y.set((event.clientY - top) / height * 2 - 1);
  }

  function reset() {
    x.set(0);
    y.set(0);
  }

  return (
    <div ref={target} onPointerMove={enabled ? move : undefined} onPointerLeave={reset} onPointerCancel={reset} className="group relative mx-auto mb-4 w-fit" data-brand-hero>
      <motion.div style={enabled ? { y: revealY, clipPath: revealMask } : undefined}>
        <div ref={scope} className="px-3 py-1 [perspective:420px]">
          <motion.div style={enabled ? { rotateX, rotateY } : undefined} className="flex items-center gap-2.5 sm:gap-3">
            <div className={enabled ? "relative size-16 shrink-0 sm:size-20 transition-[filter] duration-200 group-hover:drop-shadow-[0_0_10px_#887aff80]" : "relative size-16 shrink-0 sm:size-20"}>
              <BrandSymbol focus={focus} pointerX={x} pointerY={y} />
              {enabled && hasEntered && desktop && (
                <BrandLensScene focus={focus} pointerX={x} pointerY={y} />
              )}
            </div>
            <span className="text-[1.8rem] leading-none font-extrabold tracking-[-0.06em] text-ink sm:text-[2.4rem]">
              Pix<span className="bg-linear-to-br from-[#70c0ff] via-[#9192ff] to-[#bc83ff] bg-clip-text text-transparent forced-colors:text-[CanvasText]">Bridge</span>
            </span>
          </motion.div>
        </div>
      </motion.div>
    </div>
  );
}