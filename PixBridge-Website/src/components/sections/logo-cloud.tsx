import { Marquee } from "@/components/motion/marquee";

const SEGMENTS = [
  "Wedding Studios",
  "Event Photographers",
  "Corporate Photography Teams",
  "Photo Delivery Businesses",
  "Destination Wedding Collectives",
  "Conference & Summit Photographers",
];

export function LogoCloud() {
  return (
    <section className="border-y border-border bg-surface/50 py-10">
      <p className="mb-6 text-center text-xs font-medium uppercase tracking-[0.2em] text-ink-subtle">
        Built for every kind of studio
      </p>
      <Marquee>
        {SEGMENTS.map((segment) => (
          <span
            key={segment}
            className="shrink-0 text-lg font-medium tracking-tight text-ink-subtle/70"
          >
            {segment}
          </span>
        ))}
      </Marquee>
    </section>
  );
}
