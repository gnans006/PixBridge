"use client";

import { useState } from "react";
import Image from "next/image";
import { Pause, Play } from "lucide-react";
import { photos } from "@/lib/photography";

const columns = [
  [photos.portrait, photos.coast, photos.couple, photos.birthday],
  [photos.reception, photos.wedding, photos.outdoor, photos.corporate],
  [photos.couple, photos.birthday, photos.portrait, photos.coast],
  [photos.wedding, photos.corporate, photos.reception, photos.outdoor],
  [photos.coast, photos.couple, photos.birthday, photos.portrait],
];

export function PhotoWall() {
  const [paused, setPaused] = useState(false);
  return (
    <section className="overflow-hidden py-24 sm:py-32" aria-labelledby="wall-title">
      <div className="mx-auto flex max-w-7xl flex-wrap items-end justify-between gap-6 px-6">
        <div><p className="launch-kicker">06 / THE PHOTO WALL</p><h2 id="wall-title" className="launch-chapter-title mt-4">Every frame has a story.</h2></div>
        <button type="button" className="launch-button launch-button-secondary launch-wall-control" onClick={() => setPaused(!paused)}>{paused ? <Play size={16} /> : <Pause size={16} />}{paused ? "Play wall" : "Pause wall"}</button>
      </div>
      <div data-parallax className="launch-wall mt-9" data-paused={paused}>
        {columns.map((column, index) => (
          <div className="launch-wall-column" key={index}>
            <div className="launch-wall-track" style={{ animationDuration: `${34 + index * 6}s`, animationDirection: index % 2 ? "reverse" : "normal" }}>
              {[0, 1].map((copy) => <div key={copy} className="launch-wall-set" aria-hidden={copy === 1 || undefined}>
                {column.map((photo, i) => <div key={photo.src} className="launch-wall-image" style={{ aspectRatio: (i + index) % 3 === 0 ? "3 / 4" : "5 / 4" }}><Image src={photo.src} alt={copy ? "" : photo.alt} fill sizes="(min-width: 1024px) 20vw, 36vw" className="object-cover" /></div>)}
              </div>)}
            </div>
          </div>
        ))}
      </div>
    </section>
  );
}