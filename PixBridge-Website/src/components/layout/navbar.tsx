"use client";

import * as React from "react";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { motion, AnimatePresence } from "framer-motion";
import { Menu, X, ArrowUpRight, Aperture } from "lucide-react";
import { Button } from "@/components/ui/button";
import { NAV_ITEMS, SITE } from "@/lib/constants";
import { cn } from "@/lib/utils";

const launchLinks = [
  { href: "/#workflow", label: "Workflow" },
  { href: "/#studio", label: "Studio OS" },
  { href: "/#brand", label: "Brand" },
  { href: "/#plans", label: "Pricing" },
];

export function Navbar() {
  const pathname = usePathname();
  const links = pathname === "/" ? launchLinks : NAV_ITEMS;
  const [scrolled, setScrolled] = React.useState(false);
  const [open, setOpen] = React.useState(false);

  React.useEffect(() => {
    const onScroll = () => setScrolled(window.scrollY > 8);
    onScroll();
    window.addEventListener("scroll", onScroll, { passive: true });
    return () => window.removeEventListener("scroll", onScroll);
  }, []);

  React.useEffect(() => setOpen(false), [pathname]);

  return (
    <header
      className={cn(
        "fixed inset-x-0 top-0 z-50 transition-all duration-300",
        scrolled ? "py-3" : "py-6",
      )}
    >
      <div className="mx-auto flex max-w-7xl items-center justify-between px-6">
        <div
          className={cn(
            "flex w-full items-center justify-between rounded-full px-5 py-2.5 transition-all duration-300",
            scrolled && "glass",
          )}
        >
          <Link href="/" className="flex items-center gap-2 text-base font-semibold tracking-tight text-ink">
            <span className="relative flex size-7 items-center justify-center rounded-full border border-violet-300/30 bg-violet-400/15 text-violet-200">
              <Aperture size={17} />
            </span>
            <span>{pathname === "/" ? "PixBridge" : SITE.name}</span>
          </Link>

          <nav aria-label="Primary" className="hidden items-center gap-1 lg:flex">
            {links.map((item) => (
              <Link
                key={item.href}
                href={item.href}
                className={cn(
                  "rounded-full px-4 py-2 text-sm font-medium text-ink-muted transition-colors hover:text-ink",
                  pathname === item.href && "text-ink",
                )}
              >
                {item.label}
              </Link>
            ))}
          </nav>

          <div className="hidden items-center gap-3 lg:flex">
            <Link href="/contact" className="launch-button launch-button-secondary">Request a demo <ArrowUpRight size={15} /></Link>
          </div>

          <button
            aria-label="Toggle menu"
            aria-expanded={open}
            className="flex size-9 items-center justify-center rounded-full text-ink lg:hidden"
            onClick={() => setOpen((v) => !v)}
          >
            {open ? <X className="size-5" /> : <Menu className="size-5" />}
          </button>
        </div>
      </div>

      <AnimatePresence>
        {open && (
          <motion.div
            initial={{ opacity: 0, y: -10 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -10 }}
            transition={{ duration: 0.2 }}
            className="glass mx-6 mt-3 rounded-2xl p-4 lg:hidden"
          >
            <nav aria-label="Mobile" className="flex flex-col">
              {links.map((item) => (
                <Link
                  key={item.href}
                  href={item.href}
                  onClick={() => setOpen(false)}
                  className="rounded-lg px-4 py-3 text-sm font-medium text-ink-muted hover:bg-white/5 hover:text-ink"
                >
                  {item.label}
                </Link>
              ))}
            </nav>
            <div className="mt-3 flex flex-col gap-2 border-t border-border pt-3">
              <Button variant="primary" size="sm" asChild>
                <Link href="/contact">Request a demo</Link>
              </Button>
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </header>
  );
}
