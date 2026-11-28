import * as React from "react";
import { Slot } from "@radix-ui/react-slot";
import { cva, type VariantProps } from "class-variance-authority";
import { cn } from "@/lib/utils";

const buttonVariants = cva(
  "inline-flex items-center justify-center gap-2 whitespace-nowrap rounded-full text-sm font-medium transition-all duration-300 disabled:pointer-events-none disabled:opacity-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-offset-2 focus-visible:ring-offset-surface focus-visible:ring-indigo [&_svg]:pointer-events-none [&_svg]:size-4 [&_svg]:shrink-0",
  {
    variants: {
      variant: {
        primary:
          "bg-gradient-to-r from-indigo to-cyan text-void shadow-[0_0_0_1px_rgba(255,255,255,0.08),0_8px_30px_-6px_rgba(110,92,255,0.55)] hover:shadow-[0_0_0_1px_rgba(255,255,255,0.12),0_12px_40px_-6px_rgba(110,92,255,0.75)] hover:-translate-y-0.5",
        gold:
          "bg-gradient-to-r from-gold to-[#ffd789] text-void shadow-[0_8px_30px_-6px_rgba(242,181,68,0.55)] hover:shadow-[0_12px_40px_-6px_rgba(242,181,68,0.75)] hover:-translate-y-0.5",
        outline:
          "border border-border-strong text-ink bg-white/[0.03] hover:bg-white/[0.07] hover:-translate-y-0.5",
        ghost: "text-ink-muted hover:text-ink hover:bg-white/[0.05]",
        link: "text-ink underline-offset-4 hover:underline",
      },
      size: {
        sm: "h-9 px-4",
        md: "h-11 px-6",
        lg: "h-14 px-8 text-base",
        icon: "size-10",
      },
    },
    defaultVariants: {
      variant: "primary",
      size: "md",
    },
  },
);

export interface ButtonProps
  extends React.ButtonHTMLAttributes<HTMLButtonElement>,
    VariantProps<typeof buttonVariants> {
  asChild?: boolean;
}

function Button({ className, variant, size, asChild = false, ...props }: ButtonProps) {
  const Comp = asChild ? Slot : "button";
  return (
    <Comp className={cn(buttonVariants({ variant, size, className }))} {...props} />
  );
}

export { Button, buttonVariants };
