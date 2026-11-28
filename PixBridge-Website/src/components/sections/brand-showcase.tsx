"use client";

import * as React from "react";
import Image from "next/image";
import { AnimatePresence, motion, useReducedMotion } from "framer-motion";
import { photos } from "@/lib/photography";
import { cn } from "@/lib/utils";

const THEMES = [
  {
    id: "wedding",
    label: "Wedding",
    studio: "Harper & Dean Weddings",
    domain: "photos.harperdean.love",
    palette: "from-rose-400/25 via-surface to-indigo/20",
    accent: "#f0a7c2",
  },
  {
    id: "birthday",
    label: "Birthday",
    studio: "Ada's 7th Birthday",
    domain: "photos.adaturns7.com",
    palette: "from-gold/30 via-surface to-cyan/20",
    accent: "#f2b544",
  },
  {
    id: "corporate",
    label: "Corporate",
    studio: "Lumen Corp Summit",
    domain: "gallery.lumencorp.com",
    palette: "from-indigo/30 via-surface to-surface-3",
    accent: "#6e5cff",
  },
  {
    id: "outdoor",
    label: "Outdoor",
    studio: "Trailhead Sessions",
    domain: "photos.trailheadsessions.com",
    palette: "from-cyan/25 via-surface to-gold/15",
    accent: "#22d3ee",
  },
] as const;

/** Live theme switcher — instantly re-skins a gallery preview across Wedding / Birthday / Corporate / Outdoor branding. Visual-first, no copy blocks. */
export function BrandShowcase() {
  const [active, setActive] = React.useState<(typeof THEMES)[number]["id"]>("wedding");
  const [name, setName] = React.useState("");
  const reduced = useReducedMotion();
  const frameRef = React.useRef<HTMLDivElement>(null);
  const [tilt, setTilt] = React.useState({ x: 0, y: 0 });
  const theme = THEMES.find((t) => t.id === active)!;

  const handleMove = (e: React.MouseEvent<HTMLDivElement>) => {
    const el = frameRef.current;
    if (!el || reduced) return;
    const rect = el.getBoundingClientRect();
    const px = (e.clientX - rect.left) / rect.width - 0.5;
    const py = (e.clientY - rect.top) / rect.height - 0.5;
    setTilt({ x: px * 6, y: py * -6 });
  };

  return (
    <section className="mx-auto max-w-7xl px-6 py-24 sm:py-32" aria-labelledby="brand-title">
      <p className="launch-kicker">04 / BRAND EXPERIENCE</p>
      <h2 id="brand-title" className="launch-chapter-title mt-4">Your work. Your name.</h2>
      <p className="mt-4 max-w-xl text-lg text-ink-muted">Change the theme or rename the gallery. The guest view updates as you type.</p>

      <div className="mt-8 flex flex-wrap items-end justify-between gap-5">
        <div className="flex flex-wrap gap-2" role="group" aria-label="Gallery theme">
        {THEMES.map((t) => (
          <button
            key={t.id}
            type="button"
            aria-pressed={active === t.id}
            onClick={() => { setActive(t.id); setName(""); }}
            className={cn(
              "rounded-full border px-5 py-2 text-sm font-medium transition-all",
              active === t.id
                ? "border-transparent bg-ink text-void"
                : "border-border text-ink-muted hover:border-border-strong hover:text-ink",
            )}
          >
            {t.label}
          </button>
        ))}
        </div>
        <label className="flex flex-col gap-2 text-sm text-ink-muted">Gallery name
          <input value={name} onChange={(event) => setName(event.target.value)} placeholder={theme.studio} maxLength={54} className="rounded-lg border border-white/15 bg-white/5 px-3 py-2 text-white placeholder:text-ink-muted" />
        </label>
      </div>

      <div
        data-parallax
        ref={frameRef}
        onMouseMove={handleMove}
        onMouseLeave={() => setTilt({ x: 0, y: 0 })}
        className="relative mt-6 h-[380px] select-none [perspective:1200px] sm:h-[530px]"
      >
        <motion.div
          animate={{ rotateX: tilt.y, rotateY: tilt.x }}
          transition={{ type: "spring", stiffness: 120, damping: 14 }}
          className="relative size-full overflow-hidden rounded-2xl border border-border"
        >
          <AnimatePresence mode="wait">
            <motion.div
              key={theme.id}
              initial={reduced ? false : { opacity: 0, scale: 1.03 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.98 }}
              transition={{ duration: reduced ? 0 : 0.45, ease: [0.16, 1, 0.3, 1] }}
              className={cn("absolute inset-0 isolate flex flex-col justify-between bg-gradient-to-br p-5 sm:p-9", theme.palette)}
            >
              <Image src={photos[theme.id].src} alt={photos[theme.id].alt} fill sizes="(min-width: 1280px) 1180px, 95vw" className="-z-20 object-cover" />
              <div className="absolute inset-0 -z-10 bg-gradient-to-b from-black/75 via-black/10 to-black/85" />
              <div className="flex flex-wrap items-center justify-between gap-2">
                <span
                  className="rounded-full px-4 py-1 text-xs font-semibold text-void"
                  style={{ backgroundColor: theme.accent }}
                >
                  {theme.studio}
                </span>
                <span className="font-mono text-xs text-white/85">{theme.domain}</span>
              </div>
              <div>
                <p className="font-mono text-xs tracking-[0.25em] text-white/90">PRIVATE COLLECTION</p>
                <p className="mt-2 max-w-4xl break-words font-serif text-4xl text-white sm:text-7xl">{name.trim() || theme.studio}</p>
              </div>
            </motion.div>
          </AnimatePresence>
        </motion.div>
      </div>
    </section>
  );
}
