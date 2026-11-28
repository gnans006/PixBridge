"use client";

import { useEffect, useRef, useState } from "react";
import Image from "next/image";
import { AnimatePresence, motion, useReducedMotion } from "framer-motion";
import { ArrowUpRight, ScanFace, Upload } from "lucide-react";
import { photos } from "@/lib/photography";

const results = [photos.wedding, photos.reception, photos.couple];
const accepted = ["image/jpeg", "image/png", "image/webp"];

export function FaceSearchDemo() {
  const [stage, setStage] = useState<"idle" | "scan" | "results">("idle");
  const [preview, setPreview] = useState(photos.portrait.src as string);
  const [error, setError] = useState("");
  const input = useRef<HTMLInputElement>(null);
  const objectUrl = useRef<string | null>(null);
  const requestId = useRef(0);
  const reduced = useReducedMotion();

  useEffect(() => () => { requestId.current++; if (objectUrl.current) URL.revokeObjectURL(objectUrl.current); }, []);
  useEffect(() => {
    if (stage !== "scan") return;
    const timer = window.setTimeout(() => setStage("results"), reduced ? 180 : 1850);
    return () => window.clearTimeout(timer);
  }, [stage, reduced]);

  async function start(file?: File) {
    const request = ++requestId.current;
    setError("");
    if (file && (!accepted.includes(file.type) || file.size > 10 * 1024 * 1024)) {
      setError("Choose a JPG, PNG, or WebP under 10 MB.");
      return;
    }
    const next = file ? URL.createObjectURL(file) : null;
    if (next) {
      try {
        const image = new window.Image();
        image.src = next;
        await image.decode();
      } catch {
        URL.revokeObjectURL(next);
        if (request === requestId.current) setError("This image couldn’t be opened. Try another file.");
        return;
      }
    }
    if (request !== requestId.current) {
      if (next) URL.revokeObjectURL(next);
      return;
    }
    if (objectUrl.current) URL.revokeObjectURL(objectUrl.current);
    objectUrl.current = next;
    setPreview(next ?? photos.portrait.src);
    setStage("scan");
  }

  function reset() {
    if (objectUrl.current) URL.revokeObjectURL(objectUrl.current);
    objectUrl.current = null;
    setPreview(photos.portrait.src);
    setStage("idle");
  }

  return (
    <section className="mx-auto grid max-w-7xl items-center gap-10 px-6 py-24 sm:py-32 lg:grid-cols-[0.8fr_1.2fr] lg:gap-20" aria-labelledby="find-title">
      <div>
        <p className="launch-kicker">02 / FIND MY PHOTOS</p>
        <h2 id="find-title" className="launch-chapter-title mt-4">One selfie.<br />No endless scroll.</h2>
        <p className="mt-5 max-w-sm text-lg leading-relaxed text-ink-muted">See what a guest experiences when they look for their photos after an event.</p>
        <p className="mt-6 max-w-sm text-sm leading-relaxed text-ink-muted">This preview simulates matching and shows the same sample photos every time. Your selfie stays in this browser.</p>
      </div>
      <div data-parallax className="launch-demo relative overflow-hidden rounded-3xl border border-white/12">
        <div className="flex items-center justify-between border-b border-white/10 px-5 py-4 sm:px-7"><span className="inline-flex items-center gap-2 text-sm font-medium"><ScanFace size={18} /> Guest gallery</span><span className="launch-kicker">INTERACTIVE DEMO</span></div>
        <input ref={input} type="file" accept={accepted.join(",")} hidden onChange={(event) => { const file = event.currentTarget.files?.[0]; event.currentTarget.value = ""; if (file) void start(file); }} />
        <p className="sr-only" role="status">{stage === "scan" ? "Simulating a scan" : stage === "results" ? "Three sample results are ready" : "Ready for a selfie or the sample photo"}</p>
        <div className="grid min-h-[360px] place-items-center px-5 py-8 sm:px-8">
          <AnimatePresence mode="wait" initial={false}>
            <motion.div key={stage} className="w-full text-center" initial={reduced ? false : { opacity: 0, y: 10 }} animate={{ opacity: 1, y: 0 }} exit={{ opacity: 0 }} transition={{ duration: reduced ? 0 : 0.2 }}>
              {stage === "idle" && <>
                <div className="mx-auto grid size-20 place-items-center rounded-2xl border border-violet-300/25 bg-violet-400/10 text-violet-200"><ScanFace size={36} strokeWidth={1.4} /></div>
                <h3 className="mt-5 text-2xl font-semibold tracking-tight">Find your photos</h3>
                <div className="mt-6 flex flex-wrap justify-center gap-2">
                  <button type="button" className="launch-button launch-button-primary" onClick={() => input.current?.click()}><Upload size={15} /> Choose a selfie</button>
                  <button type="button" className="launch-button launch-button-secondary" onClick={() => void start()}>Use sample <ArrowUpRight size={15} /></button>
                </div>
                {error && <p role="alert" className="mt-4 text-sm text-rose-300">{error}</p>}
              </>}
              {stage === "scan" && <>
                <div className="relative mx-auto aspect-[4/5] w-40 overflow-hidden rounded-2xl border border-violet-300/50">
                  <Image src={preview} alt="Selfie preview" fill sizes="160px" unoptimized className="object-cover" />
                  {!reduced && <motion.div className="absolute inset-x-0 h-0.5 bg-violet-200 shadow-[0_0_24px_5px_#a88dff]" initial={{ top: "4%" }} animate={{ top: ["4%", "96%", "25%"] }} transition={{ duration: 1.7 }} />}
                </div>
                <p className="launch-kicker mt-6">SIMULATING FACE SEARCH…</p>
              </>}
              {stage === "results" && <>
                <h3 className="mb-5 text-xl font-semibold">3 sample photos</h3>
                <div className="grid grid-cols-3 gap-2 sm:gap-3">{results.map((photo, index) => (
                  <motion.div key={photo.src} className="group relative aspect-[3/4] overflow-hidden rounded-lg border border-white/15" initial={reduced ? false : { opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: reduced ? 0 : index * 0.09 }}><Image src={photo.src} alt={photo.alt} fill sizes="(min-width: 640px) 170px, 30vw" className="object-cover transition-transform duration-500 group-hover:scale-105" /></motion.div>
                ))}</div>
                <button type="button" className="launch-button launch-button-secondary mt-6" onClick={reset}>Try again</button>
              </>}
            </motion.div>
          </AnimatePresence>
        </div>
      </div>
    </section>
  );
}