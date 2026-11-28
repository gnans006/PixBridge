"use client";

import { useRef, useState } from "react";
import Image from "next/image";
import { AnimatePresence, motion, useAnimate, useReducedMotion } from "framer-motion";
import { photos, workflowPhoto } from "@/lib/photography";

export type WorkflowStage = "capture" | "index" | "recognition" | "gallery" | "search" | "delivery";

const stagePhotos = {
  capture: photos.wedding,
  index: photos.reception,
  recognition: photos.portrait,
  gallery: photos.couple,
  search: workflowPhoto,
  delivery: photos.coast,
} satisfies Record<WorkflowStage, { src: string; alt: string }>;

const framing = {
  capture: { inset: "0% 0% 0% 0%", radius: 0 },
  index: { inset: "19% 23% 32% 23%", radius: 6 },
  recognition: { inset: "7% 7% 18% 7%", radius: 10 },
  gallery: { inset: "29% 15% 16% 15%", radius: 2 },
  search: { inset: "25% 7% 18% 33%", radius: 8 },
  delivery: { inset: "0% 0% 0% 0%", radius: 0 },
};

// The sample is a crop of the source frame, not a second unverified portrait.
export function WorkflowSampleCrop({ decorative = false }: { decorative?: boolean }) {
  return (
    <span className="relative block size-full overflow-hidden" role={decorative ? undefined : "img"} aria-label={decorative ? undefined : "Sample portrait cropped from the wedding photograph"}>
      <span className="absolute top-1/2 left-1/2 aspect-[960/641] w-[800%] -translate-x-[73.7%] -translate-y-[42.4%]">
        <Image src={workflowPhoto.src} alt="" fill sizes="(max-width: 640px) 90vw, 55vw" />
      </span>
    </span>
  );
}

function FaceBracket() {
  return (
    <svg aria-hidden="true" viewBox="0 0 960 1440" className="pointer-events-none absolute inset-0 size-full text-violet-100">
      <path d="M330 364v-36h36m166 0h36v36m0 216v36h-36m-166 0h-36v-36" fill="none" stroke="currentColor" strokeWidth="1.5" vectorEffect="non-scaling-stroke" />
    </svg>
  );
}

function StagePhoto({ stage, sizes }: { stage: WorkflowStage; sizes: string }) {
  const photo = stagePhotos[stage];
  if (stage === "recognition") {
    return <div className="absolute inset-x-0 -top-1/4 aspect-[2/3]">
      <Image src={photo.src} alt={photo.alt} fill sizes={sizes} />
      <FaceBracket />
    </div>;
  }
  if (stage === "search") {
    return <Image src={photo.src} alt={photo.alt} fill sizes={sizes} className="scale-[1.4] object-cover object-[72%_45%] origin-[74%_45%]" />;
  }
  return <Image src={photo.src} alt={photo.alt} fill sizes={sizes} className="object-cover" />;
}

const caption = "absolute inset-x-0 bottom-0 bg-linear-to-t from-black/95 via-black/70 to-transparent px-3 pt-7 pb-3 text-xs text-white lg:px-5 lg:pb-5";
const header = "absolute inset-x-0 top-0 flex items-center justify-between gap-2 bg-black/75 px-3 py-2 text-xs text-white lg:bg-transparent lg:px-5 lg:py-4";

const stageSurface: Record<WorkflowStage, string> = {
  capture: "#15151d", index: "#10131c", recognition: "#12101b",
  gallery: "#eee5d9", search: "#151221", delivery: "#15151d",
};

function StageChrome({ stage, compact = false }: { stage: WorkflowStage; compact?: boolean }) {
  switch (stage) {
    case "capture":
      return <>
        <div aria-hidden="true" className="absolute inset-[8%] bg-[linear-gradient(white,white),linear-gradient(white,white),linear-gradient(white,white),linear-gradient(white,white)] bg-size-[12px_1px] bg-position-[left_top,right_top,left_bottom,right_bottom] bg-no-repeat opacity-65 before:absolute before:inset-0 before:bg-[linear-gradient(white,white),linear-gradient(white,white),linear-gradient(white,white),linear-gradient(white,white)] before:bg-size-[1px_12px] before:bg-position-[left_top,right_top,left_bottom,right_bottom] before:bg-no-repeat" />
        <div className={caption}><span className="font-mono">#0140</span><span className="ml-2 rounded-full bg-white/15 px-2 py-1">Captured</span></div>
      </>;
    case "index":
      return <>
        <div className={header}><strong>Wedding Event Library</strong>{!compact && <span className="font-mono text-ink-muted">CONTACT SHEET</span>}</div>
        {!compact && <div aria-hidden="true" className="absolute inset-x-[5%] top-[19%] bottom-[32%] flex justify-between">
          {[["0140", "0141"], ["0143", "0144"]].map(([first, second]) => <div key={first} className="grid w-[16%] grid-rows-2 gap-2">
            {[first, second].map((frame) => <span key={frame} className="grid place-items-center rounded-md border border-white/10 bg-white/5 font-mono text-[0.65rem] text-ink-muted">{frame}</span>)}
          </div>)}
        </div>}
        <div className={compact ? caption : "absolute inset-x-5 bottom-[12%] text-xs text-white"}>
          {!compact && <span className="mb-2 inline-block rounded border border-violet-300/45 bg-violet-300/15 px-2 py-1 font-mono text-violet-100">Selected · {workflowPhoto.id}</span>}
          <dl className="flex flex-wrap gap-x-4 gap-y-1"><div><dt className="inline text-white/75">Frame ID </dt><dd className="inline font-mono">{workflowPhoto.id}</dd></div><div><dt className="inline text-white/75">Capture time </dt><dd className="inline font-mono">{workflowPhoto.time}</dd></div><div><dt className="inline text-white/75">Event </dt><dd className="inline">{workflowPhoto.event}</dd></div></dl>
        </div>
      </>;
    case "recognition":
      return <div className={caption}><strong>Guest Matched</strong><span className="ml-2 text-violet-100">12 Related Photos Found</span><span className="ml-2 text-white/75">· Sample event</span></div>;
    case "gallery":
      if (!compact) return <>
        <div className="absolute inset-x-[9%] top-[6%] border-b border-[#765d49]/30 pb-2 text-center text-[#29211e]">
          <p className="text-[0.625rem] font-semibold tracking-[0.22em] text-[#76513f] uppercase">{workflowPhoto.studio} · Guest Gallery</p>
          <p className="mt-1 font-serif text-[clamp(1rem,2vw,1.8rem)] leading-tight">{workflowPhoto.event}</p>
        </div>
        <p className="absolute inset-x-[15%] bottom-[8%] flex justify-between border-t border-[#765d49]/30 pt-1.5 text-xs text-[#392f2a]"><span>Wedding collection</span><strong>Published</strong></p>
      </>;
      return <div className={header}><div className="border-l-2 border-amber-200/75 pl-2"><p className="text-[0.65rem] tracking-[0.15em] text-amber-100 uppercase">{workflowPhoto.studio}</p><p className="font-serif text-base">{workflowPhoto.event}</p></div><span className="rounded-full border border-amber-200/40 px-2 py-1 text-amber-100">Published</span></div>;
    case "search":
      if (!compact) return <>
        <div className={header}><strong>Photos of you</strong><span className="rounded-full border border-violet-300/30 bg-violet-300/10 px-2 py-1 text-violet-100">1 sample match</span></div>
        <div className="absolute top-[29%] right-[70%] left-[5%] text-center text-xs text-white">
          <span className="mx-auto block aspect-square w-[68%] overflow-hidden rounded-full border border-white/25"><WorkflowSampleCrop decorative /></span>
          <strong className="mt-2 block">Selfie input</strong><span className="text-ink-muted">Sample crop</span>
        </div>
        <span aria-hidden="true" className="absolute top-1/2 left-[29%] -translate-y-1/2 text-violet-200">→</span>
        <p className="absolute right-[7%] bottom-[9%] left-[33%] border-t border-white/15 pt-2 text-xs text-white"><strong>Matching event photo</strong> · #{workflowPhoto.id}</p>
      </>;
      return <><div className={header}><span className="flex items-center gap-2"><span className="block size-7 shrink-0 overflow-hidden rounded-full border border-white/25"><WorkflowSampleCrop decorative /></span><span>Selfie input <span className="text-white/75">· sample crop</span></span></span><strong className="text-violet-100">1 sample match</strong></div><div className={caption}>Matching event photo · #{workflowPhoto.id}</div></>;
    case "delivery":
      return <div className={caption}><p><strong>Guest gallery</strong><span className="ml-2 rounded-full bg-white/15 px-2 py-1">Delivered</span></p><p className="mt-2">The photo found the person it belonged to.</p></div>;
  }
}

export function WorkflowVisual({ stage, index, label }: { stage: WorkflowStage; index: number; label: string }) {
  const reduce = useReducedMotion();
  const [scope, animate] = useAnimate<HTMLDivElement>();
  const captureSeen = useRef(false);
  const [inspect, setInspect] = useState(false);
  const inspecting = stage === "recognition" && inspect;
  const { inset, radius } = framing[stage];

  function onViewportEnter() {
    if (captureSeen.current) return;
    captureSeen.current = true;
    if (reduce || stage !== "capture" || window.location.hash.startsWith("#workflow-step-")) return;
    void animate([
      ["[data-capture-focus]", { filter: ["blur(2px)", "blur(0px)"] }, { at: 0, duration: 0.24 }],
      ["[data-capture-flash]", { opacity: [0, 0.12, 0] }, { at: 0.09, duration: 0.19 }],
    ]);
  }

  return <>
    <motion.div aria-hidden="true" className="absolute inset-0" initial={false} animate={{ backgroundColor: stageSurface[stage] }} transition={{ duration: reduce ? 0 : 0.24 }} />
    <motion.div ref={scope} data-workflow-photo className="absolute overflow-hidden" initial={false} animate={{ inset, borderRadius: radius }} transition={{ duration: reduce ? 0 : 0.42, ease: [0.22, 1, 0.36, 1] }} viewport={{ amount: 0.75 }} onViewportEnter={onViewportEnter}>
      <motion.div className="absolute inset-0 origin-[47%_42%]" initial={false} animate={{ scale: inspecting ? 1.45 : 1 }} transition={{ duration: reduce ? 0 : 0.28, ease: "easeOut" }}>
        <div data-capture-focus className="absolute inset-0">
          <AnimatePresence initial={false}>
            <motion.div key={stage} className="absolute inset-0" initial={reduce ? false : { opacity: 0 }} animate={{ opacity: 1 }} exit={{ opacity: 0 }} transition={{ duration: reduce ? 0 : 0.24 }}>
              <StagePhoto stage={stage} sizes="(min-width: 1280px) 610px, 52vw" />
            </motion.div>
          </AnimatePresence>
        </div>
      </motion.div>
      <div data-capture-flash aria-hidden="true" hidden={stage !== "capture" || !!reduce} className="pointer-events-none absolute inset-0 bg-white opacity-0" />
    </motion.div>
    <AnimatePresence initial={false}>
      <motion.div key={stage} data-workflow-scene={stage} className="pointer-events-none absolute inset-0" initial={reduce ? false : { opacity: 0 }} animate={{ opacity: 1 }} exit={{ opacity: 0 }} transition={{ duration: reduce ? 0 : 0.18 }}>
        <StageChrome stage={stage} />
      </motion.div>
    </AnimatePresence>
    {stage === "recognition" && <button type="button" aria-pressed={inspecting} onClick={() => setInspect(!inspect)} className="launch-step-link absolute top-[10%] right-[10%] cursor-pointer bg-black/80 text-white">Inspect match</button>}
    <div className="pointer-events-none absolute right-3 bottom-1 rounded bg-black/70 px-1.5 font-mono text-[0.625rem] text-white" aria-label={`${label}, stage ${index + 1} of 6`}>{String(index + 1).padStart(2, "0")} / 06</div>
  </>;
}

export function WorkflowMobileVisual({ stage }: { stage: WorkflowStage }) {
  return <>
    <StagePhoto stage={stage} sizes="90vw" />
    <StageChrome stage={stage} compact />
  </>;
}