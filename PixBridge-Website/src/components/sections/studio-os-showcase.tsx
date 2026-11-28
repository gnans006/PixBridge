"use client";

import * as React from "react";
import Image from "next/image";
import { AnimatePresence, motion } from "framer-motion";
import {
  Calendar,
  Camera,
  CheckCircle2,
  Download,
  Image as ImageIcon,
  LayoutGrid,
  Scan,
  Send,
  Settings,
  Users,
} from "lucide-react";
import { SectionHeading } from "@/components/sections/section-heading";
import { Tabs, TabsList, TabsTrigger, TabsContent } from "@/components/ui/tabs";
import { cn } from "@/lib/utils";
import { photos } from "@/lib/photography";

const SIDEBAR_ICONS = [LayoutGrid, Calendar, Camera, Scan, Users, Settings];
const thumbnails = [photos.wedding, photos.reception, photos.couple, photos.portrait, photos.coast, photos.birthday, photos.corporate, photos.outdoor];

const EVENTS = [
  { name: "Harper & Dean Wedding", date: "Nov 22", photos: 2140, status: "Delivered" },
  { name: "Lumen Corp Summit", date: "Nov 18", photos: 864, status: "Processing" },
  { name: "Ada's 7th Birthday", date: "Nov 12", photos: 312, status: "Delivered" },
  { name: "Outdoor Trailhead Session", date: "Nov 06", photos: 96, status: "Delivered" },
];

const DELIVERIES = [
  { name: "Harper & Dean Wedding", downloads: 1842, prints: 64 },
  { name: "Ada's 7th Birthday", downloads: 288, prints: 12 },
  { name: "Outdoor Trailhead Session", downloads: 90, prints: 4 },
];

/** Realistic product-window mockup: browser chrome + sidebar + tabbed app screens (Events / Gallery / AI Search / Deliveries). */
export function StudioOsShowcase() {
  return (
    <section className="mx-auto max-w-6xl px-6 py-28">
      <SectionHeading
        kicker="03 / Studio Operating System"
        title="The quiet part of a busy studio."
        description="Open a sample workspace. Follow an event from its first import to its last download."
      />

      <Tabs defaultValue="events" className="mt-16">
        <div className="flex justify-center">
          <TabsList className="h-auto flex-wrap justify-center">
            <TabsTrigger value="events">Events</TabsTrigger>
            <TabsTrigger value="gallery">Gallery</TabsTrigger>
            <TabsTrigger value="search">AI Search</TabsTrigger>
            <TabsTrigger value="deliveries">Deliveries</TabsTrigger>
          </TabsList>
        </div>

        <div data-parallax className="relative mt-10 overflow-hidden rounded-2xl border border-border bg-surface shadow-[0_40px_120px_-40px_rgba(0,0,0,0.8)]">
          {/* Browser chrome */}
          <div className="flex items-center gap-3 border-b border-border bg-surface-2 px-5 py-3">
            <div className="flex gap-1.5">
              <span className="size-2.5 rounded-full bg-[#ff5f57]" />
              <span className="size-2.5 rounded-full bg-[#febc2e]" />
              <span className="size-2.5 rounded-full bg-[#28c840]" />
            </div>
            <div className="mx-auto flex items-center gap-2 rounded-md bg-void/50 px-4 py-1 text-xs text-ink-subtle">
              <span className="size-1.5 rounded-full bg-cyan" />
              app.pixbridge.studio
            </div>
          </div>

          <div className="flex">
            {/* Sidebar */}
            <div className="hidden w-16 shrink-0 flex-col items-center gap-5 border-r border-border bg-surface-2/60 py-6 sm:flex">
              {SIDEBAR_ICONS.map((Icon, i) => (
                <span
                  key={i}
                  className={cn(
                    "flex size-9 items-center justify-center rounded-lg",
                    i === 0 ? "bg-gradient-to-br from-indigo to-cyan text-void" : "text-ink-subtle",
                  )}
                >
                  <Icon className="size-4" />
                </span>
              ))}
            </div>

            {/* Content */}
            <div className="min-h-[350px] min-w-0 flex-1 p-3 sm:p-8">
              <TabsContent value="events" className="mt-0">
                <EventsScreen />
              </TabsContent>
              <TabsContent value="gallery" className="mt-0">
                <GalleryScreen />
              </TabsContent>
              <TabsContent value="search" className="mt-0">
                <SearchScreen />
              </TabsContent>
              <TabsContent value="deliveries" className="mt-0">
                <DeliveriesScreen />
              </TabsContent>
            </div>
          </div>
        </div>
      </Tabs>
    </section>
  );
}

function ScreenShell({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <motion.div
      initial={{ opacity: 0, y: 10 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.4, ease: [0.16, 1, 0.3, 1] }}
    >
      <h3 className="mb-5 text-sm font-semibold uppercase tracking-wider text-ink-subtle">{title}</h3>
      {children}
    </motion.div>
  );
}

function EventsScreen() {
  return (
    <ScreenShell title="Active Events">
      <div className="space-y-2">
        {EVENTS.map((e, i) => (
          <motion.div
            key={e.name}
            initial={{ opacity: 0, x: -12 }}
            animate={{ opacity: 1, x: 0 }}
            transition={{ duration: 0.35, delay: i * 0.06 }}
            className="flex items-center justify-between gap-2 rounded-lg border border-border bg-surface-2/50 px-3 py-3 transition-colors hover:bg-white/10 sm:px-4"
          >
            <div>
              <p className="text-sm font-medium text-ink">{e.name}</p>
              <p className="text-xs text-ink-subtle">{e.date} · {e.photos.toLocaleString()} photos</p>
            </div>
            <span
              className={cn(
                "rounded-full px-3 py-1 text-xs font-medium",
                e.status === "Delivered"
                  ? "bg-cyan/10 text-cyan"
                  : "bg-gold/10 text-gold",
              )}
            >
              {e.status}
            </span>
          </motion.div>
        ))}
      </div>
    </ScreenShell>
  );
}

function GalleryScreen() {
  return (
    <ScreenShell title="Harper & Dean Wedding — 2,140 photos">
      <div className="grid grid-cols-5 gap-2 sm:grid-cols-8">
        {Array.from({ length: 24 }).map((_, i) => (
          <motion.div
            key={i}
            initial={{ opacity: 0, scale: 0.85 }}
            animate={{ opacity: 1, scale: 1 }}
            transition={{ duration: 0.3, delay: i * 0.015 }}
            className="group relative aspect-square overflow-hidden rounded-md border border-white/10"
          ><Image src={thumbnails[i % thumbnails.length].src} alt={thumbnails[i % thumbnails.length].alt} fill sizes="120px" className="object-cover transition-transform group-hover:scale-110" /></motion.div>
        ))}
      </div>
    </ScreenShell>
  );
}

function SearchScreen() {
  const matches = [0, 3, 8, 12, 17, 22];
  return (
    <ScreenShell title="AI Face Search — Query: Guest Selfie">
      <div className="mb-5 flex items-center gap-3 rounded-lg border border-cyan/30 bg-cyan/5 px-4 py-3">
        <ImageIcon className="size-4 text-cyan" />
        <span className="text-xs text-ink-muted">Sample search across 2,140 indexed photos</span>
        <CheckCircle2 className="ml-auto size-4 text-cyan" />
        <span className="text-xs font-medium text-cyan">{matches.length} found</span>
      </div>
      <div className="grid grid-cols-5 gap-2 sm:grid-cols-8">
        {Array.from({ length: 24 }).map((_, i) => {
          const isMatch = matches.includes(i);
          return (
            <div
              key={i}
              className={cn(
                "relative aspect-square overflow-hidden rounded-md border bg-gradient-to-br from-surface-2 to-surface-3",
                isMatch ? "border-cyan" : "border-white/10 opacity-40",
              )}
            >
              <Image src={thumbnails[i % thumbnails.length].src} alt={thumbnails[i % thumbnails.length].alt} fill sizes="120px" className="object-cover" />
              <AnimatePresence>
                {isMatch && (
                  <motion.div
                    initial={{ opacity: 0 }}
                    animate={{ opacity: 1 }}
                    className="absolute inset-0 flex items-center justify-center bg-cyan/10"
                  >
                    <CheckCircle2 className="size-4 text-cyan" />
                  </motion.div>
                )}
              </AnimatePresence>
            </div>
          );
        })}
      </div>
    </ScreenShell>
  );
}

function DeliveriesScreen() {
  return (
    <ScreenShell title="Delivery Performance">
      <div className="space-y-2">
        {DELIVERIES.map((d, i) => (
          <motion.div
            key={d.name}
            initial={{ opacity: 0, x: -12 }}
            animate={{ opacity: 1, x: 0 }}
            transition={{ duration: 0.35, delay: i * 0.06 }}
            className="flex items-center justify-between rounded-lg border border-border bg-surface-2/50 px-4 py-3"
          >
            <p className="text-sm font-medium text-ink">{d.name}</p>
            <div className="flex items-center gap-5 text-xs text-ink-subtle">
              <span className="flex items-center gap-1.5">
                <Download className="size-3.5" /> {d.downloads.toLocaleString()}
              </span>
              <span className="flex items-center gap-1.5">
                <Send className="size-3.5" /> {d.prints} prints
              </span>
            </div>
          </motion.div>
        ))}
      </div>
    </ScreenShell>
  );
}
