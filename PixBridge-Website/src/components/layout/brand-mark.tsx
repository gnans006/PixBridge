import Image from "next/image";
import { cn } from "@/lib/utils";

export function BrandMark({ full = false }: { full?: boolean }) {
  return (
    <span
      className={cn(
        "inline-flex items-center gap-1.5 rounded-md bg-white text-[#041438]",
        full ? "px-2.5 py-2 sm:gap-2 sm:px-3" : "px-2 py-1",
      )}
    >
      <Image
        data-navbar-brand-symbol={!full ? "" : undefined}
        src="/logo/pixbridge-symbol.svg"
        alt=""
        width={80}
        height={80}
        className={cn("shrink-0", full ? "size-14 sm:size-20" : "size-8 sm:size-9")}
      />
      <span className="block">
        <span
          className={cn(
            "block whitespace-nowrap leading-none font-extrabold tracking-[-0.06em]",
            full ? "text-[1.85rem] sm:text-[2.55rem]" : "text-[1.4rem] sm:text-[1.55rem]",
          )}
        >
          Pix<span className="bg-[linear-gradient(155deg,#016afb_10%,#1b2af9_55%,#3f00dc_95%)] bg-clip-text text-transparent">Bridge</span>
        </span>
        {full && (
          <span aria-hidden="true" className="mt-1.5 block">
            <span className="flex items-center justify-between gap-1 whitespace-nowrap text-[0.5rem] leading-none font-bold tracking-[0.12em] uppercase sm:text-[0.6rem] sm:tracking-[0.16em]">
              <span className="h-px min-w-1.5 flex-1 bg-current" />
              Connect <span className="text-[#1b2af9]">•</span> Share <span className="text-[#3f00dc]">•</span> Preserve
              <span className="h-px min-w-1.5 flex-1 bg-current" />
            </span>
            <span className="mt-1 block whitespace-nowrap text-center text-[0.47rem] leading-tight font-medium tracking-[0.09em] text-[#414653] sm:text-[0.6rem]">
              Your Moments. Delivered Seamlessly.
            </span>
          </span>
        )}
      </span>
    </span>
  );
}