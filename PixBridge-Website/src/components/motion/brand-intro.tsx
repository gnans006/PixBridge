"use client";

import { useEffect, useRef } from "react";
import { useMotionValue } from "framer-motion";
import gsap from "gsap";
import { MotionPathPlugin } from "gsap/MotionPathPlugin";
import { BrandSymbol } from "./brand-symbol";

const reduceMotion = "(prefers-reduced-motion: reduce)";
// Match vertex counts so GSAP can interpolate the two SVG silhouettes directly.
const logoArrow = "M 4 8 L 41 8 L 41 1 L 62 12 L 41 23 L 41 16 L 4 16 L 4 14 L 4 12 L 4 10 Z";
const flightArrow = "M 13 11 L 47 11 L 44 6 L 62 12 L 44 18 L 47 13 L 13 13 L 5 17 L 8 12 L 5 7 Z";

export function BrandIntro({ onActiveChange }: { onActiveChange: (active: boolean) => void }) {
  const layer = useRef<HTMLDivElement>(null);
  const mark = useRef<HTMLDivElement>(null);
  const arrow = useRef<HTMLDivElement>(null);
  const flash = useRef<HTMLDivElement>(null);
  const focus = useMotionValue(0);
  const neutral = useMotionValue(0);

  useEffect(() => {
    const root = layer.current;
    const symbol = mark.current;
    const flyer = arrow.current;
    const exposure = flash.current;
    const destination = document.querySelector<HTMLElement>("[data-navbar-brand-symbol]");
    const preference = window.matchMedia(reduceMotion);
    if (!root || !symbol || !flyer || !exposure || !destination || preference.matches || window.scrollY > 24 || window.location.hash) return;

    const from = symbol.getBoundingClientRect();
    const to = destination.getBoundingClientRect();
    if (!from.width || !to.width) return;

    gsap.registerPlugin(MotionPathPlugin);
    const x = from.left + from.width / 2;
    const y = from.top + from.height / 2;
    const endX = to.left + to.width / 2;
    const endY = to.top + to.height / 2;
    const startX = from.left + from.width * 0.77;
    const startY = from.top + from.height * 0.24;
    const launchX = startX - 18;
    const launchY = startY + 13;
    const crest = Math.max(12, Math.min(startY - 38, endY + 12));
    const arc = `M ${launchX},${launchY} C ${startX + 68},${crest} ${endX + (x - endX) * 0.42},${endY + 85} ${endX},${endY}`;
    const select = gsap.utils.selector(symbol);
    const optics = { focus: 0 };
    let active = true;

    // Let GSAP own positioning and SVG effects; React only gets the start/end signal.
    const context = gsap.context(() => {
      gsap.set(root, { visibility: "visible" });
      gsap.set(flyer, { x: startX, y: startY, rotation: -48 });
      gsap.set(exposure, { x, y, xPercent: -50, yPercent: -50 });
      gsap.set(select("[data-shutter]"), { svgOrigin: "126 137", scale: 0 });

      gsap.timeline({ onComplete: finish })
        .addLabel("capture", 0)
        .fromTo(symbol, { opacity: 0, scale: 1.035, filter: "blur(5px)" }, { opacity: 1, scale: 1, filter: "blur(0px)", duration: 0.36, ease: "power3.out" }, "capture")
        .to(optics, { focus: 1, duration: 0.28, ease: "sine.inOut", onUpdate: () => focus.set(optics.focus) }, 0.12)
        .to(optics, { focus: 0, duration: 0.35, ease: "power3.out", onUpdate: () => focus.set(optics.focus) }, 0.4)
        .to(select("[data-lens-rotor]"), { svgOrigin: "126 137", rotation: 17, duration: 0.68, ease: "power2.out" }, 0.13)
        .fromTo(select("[data-match]"), { opacity: 0 }, { opacity: 0.72, duration: 0.23, yoyo: true, repeat: 1 }, 0.48)
        .to(select("[data-shutter]"), { opacity: 0.94, scale: 1, duration: 0.055, ease: "power2.in" }, 0.77)
        .to(select("[data-shutter]"), { opacity: 0, scale: 0, duration: 0.14, ease: "power3.out" }, 0.83)
        .fromTo(exposure, { opacity: 0 }, { opacity: 0.38, duration: 0.055, yoyo: true, repeat: 1 }, 0.8)
        .addLabel("process", 0.98)
        .to(select("[data-brand-arrow]"), { opacity: 0, duration: 0.24 }, "process")
        .to(flyer, { opacity: 1, duration: 0.24 }, "process")
        .to("[data-flight-shape]", { attr: { d: flightArrow }, duration: 0.32, ease: "power2.inOut" }, "process")
        .to(flyer, { x: launchX, y: launchY, duration: 0.31, ease: "power2.inOut" }, 1.12)
        .to("[data-arrow-light]", { opacity: 0.9, attr: { "stroke-width": 2.4 }, duration: 0.3 }, 1.13)
        .addLabel("deliver", 1.43)
        .to(flyer, { duration: 0.78, motionPath: { path: arc, autoRotate: true }, ease: "power2.inOut" }, "deliver")
        .to(symbol, { scale: 0.81, duration: 0.42, ease: "power2.inOut" }, "deliver")
        .to(flyer, { scale: 0.5, opacity: 0, duration: 0.21, ease: "power2.in" }, 2.0)
        .to(destination, { filter: "drop-shadow(0px 0px 10px #6689ff)", duration: 0.17, yoyo: true, repeat: 1 }, 2.13)
        .to(symbol, { x: endX - x, y: endY - y, scale: to.width / from.width, duration: 0.49, ease: "power3.inOut" }, 1.86)
        .to(symbol, { opacity: 0, filter: "blur(1.5px)", duration: 0.15 }, 2.2);
    }, root);

    onActiveChange(true);

    function finish() {
      if (!active) return;
      active = false;
      context.revert();
      focus.set(0);
      removeListeners();
      onActiveChange(false);
    }
    function keydown(event: KeyboardEvent) {
      if (event.key === "Tab" || event.key === "Escape") finish();
    }
    function removeListeners() {
      window.removeEventListener("resize", finish);
      window.removeEventListener("scroll", finish);
      window.removeEventListener("keydown", keydown);
      preference.removeEventListener("change", finish);
    }
    window.addEventListener("resize", finish);
    window.addEventListener("scroll", finish, { passive: true });
    window.addEventListener("keydown", keydown);
    preference.addEventListener("change", finish);
    return finish;
  }, [focus, onActiveChange]);

  return (
    <div ref={layer} aria-hidden="true" data-brand-intro className="pointer-events-none invisible fixed inset-0 z-60">
      <div ref={mark} data-brand-intro-mark className="absolute top-[clamp(7.5rem,25svh,17rem)] left-1/2 -ml-[clamp(3rem,8vw,5rem)] size-[clamp(6rem,16vw,10rem)]">
        <BrandSymbol focus={focus} pointerX={neutral} pointerY={neutral} />
      </div>
      <div ref={flash} className="absolute top-0 left-0 size-64 rounded-full bg-[radial-gradient(circle,#d0e7ff_0%,#91afff66_28%,transparent_68%)] opacity-0" />
      <div ref={arrow} data-brand-flight className="absolute top-0 left-0 size-0 opacity-0">
        <svg viewBox="0 0 64 24" className="absolute top-[-12px] left-[-32px] h-6 w-16 overflow-visible drop-shadow-[0_0_6px_#5899ffaa]">
          <path data-flight-shape d={logoArrow} fill="#92cbff" />
          <path data-arrow-light d="M4 12h52" stroke="#72b7ff" strokeWidth="1" opacity=".35" />
        </svg>
      </div>
    </div>
  );
}