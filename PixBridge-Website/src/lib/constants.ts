/**
 * Centralized marketing content & navigation data.
 * Keeping this isolated from components makes copy edits + future CMS wiring trivial.
 */

export const SITE = {
  name: "PixBridge",
  tagline: "The Operating System for Photography Studios",
  description:
    "PixBridge Studio OS unifies event capture, AI face search, branded galleries, and delivery into one platform built for wedding, event, and corporate photography studios.",
  url: "https://pixbridge.studio",
  email: "hello@pixbridge.studio",
};

export type NavItem = { label: string; href: string };

export const NAV_ITEMS: NavItem[] = [
  { label: "Features", href: "/features" },
  { label: "Find My Photos", href: "/find-my-photos" },
  { label: "Brand Experience", href: "/brand-experience" },
  { label: "Pricing", href: "/pricing" },
  { label: "About", href: "/about" },
];

export const FOOTER_LINKS = {
  product: [
    { label: "Features", href: "/features" },
    { label: "Find My Photos", href: "/find-my-photos" },
    { label: "Brand Experience", href: "/brand-experience" },
    { label: "Pricing", href: "/pricing" },
  ],
  company: [
    { label: "About", href: "/about" },
    { label: "Contact", href: "/contact" },
  ],
  legal: [
    { label: "Privacy Policy", href: "/privacy" },
    { label: "Terms of Service", href: "/terms" },
  ],
};

export const STATS = [
  { value: 4200000, suffix: "+", label: "Photos processed" },
  { value: 980000, suffix: "+", label: "Faces matched" },
  { value: 1200, suffix: "+", label: "Events delivered" },
  { value: 99.98, suffix: "%", label: "Uptime", decimals: 2 },
];

export const WORKFLOW_STEPS = [
  {
    step: "01",
    title: "Create the event",
    description:
      "Spin up a branded event in seconds — set the date, studio, and delivery window.",
  },
  {
    step: "02",
    title: "Drop photos into the watch folder",
    description:
      "Shoot and import as usual. PixBridge watches your folder and ingests RAW/JPEG automatically.",
  },
  {
    step: "03",
    title: "AI processes every frame",
    description:
      "Faces are indexed, thumbnails generated, and watermarks applied — no manual culling required.",
  },
  {
    step: "04",
    title: "Guests find themselves instantly",
    description:
      "A selfie scan or QR code surfaces every photo a guest appears in, in under a second.",
  },
  {
    step: "05",
    title: "Deliver the branded gallery",
    description:
      "Guests download full-resolution photos from a gallery wearing your studio's brand, not ours.",
  },
] as const;

export const FEATURES = [
  {
    title: "AI Face Search",
    description:
      "Guests scan a selfie and instantly find every photo they appear in across thousands of frames.",
    icon: "ScanFace",
  },
  {
    title: "Hot-Folder Ingestion",
    description:
      "Point PixBridge at your capture folder. New files are detected, processed, and published automatically.",
    icon: "FolderSync",
  },
  {
    title: "Branded Galleries",
    description:
      "Custom domain, logo, colors, and watermark — every gallery looks like it was built in-house.",
    icon: "Palette",
  },
  {
    title: "QR Guest Access",
    description:
      "Printable event QR codes give guests instant, passwordless access from any phone.",
    icon: "QrCode",
  },
  {
    title: "Smart Watermarking",
    description:
      "Position, opacity, and tiling are configurable per studio and applied at delivery time.",
    icon: "Stamp",
  },
  {
    title: "Team & Role Management",
    description:
      "Invite photographers, editors, and studio managers with granular role-based permissions.",
    icon: "Users",
  },
  {
    title: "Usage-Based Licensing",
    description:
      "Transparent plans that scale with events and storage — no surprise overage fees.",
    icon: "ShieldCheck",
  },
  {
    title: "Download Analytics",
    description:
      "See which photos resonate — downloads, views, and shares, broken down per event.",
    icon: "BarChart3",
  },
] as const;

export const ARCHITECTURE_LAYERS = [
  {
    name: "Capture & Ingestion",
    detail: "Hot-folder watchers, RAW/JPEG pipeline, duplicate detection.",
  },
  {
    name: "AI Engine",
    detail: "Face embedding, vector search, auto-tagging, thumbnail generation.",
  },
  {
    name: "Brand & Delivery",
    detail: "Custom domains, watermarking, responsive galleries, guest downloads.",
  },
  {
    name: "Studio Operations",
    detail: "Teams, roles, audit trail, licensing, multi-event dashboards.",
  },
] as const;

export type PricingPlan = {
  name: string;
  price: { monthly: number; annual: number };
  description: string;
  cta: string;
  highlighted?: boolean;
  features: string[];
};

export const PRICING_PLANS: PricingPlan[] = [
  {
    name: "Starter",
    price: { monthly: 0, annual: 0 },
    description: "Try PixBridge on a single event, no credit card required.",
    cta: "Start free trial",
    features: [
      "1 active event",
      "Up to 500 photos",
      "AI face search",
      "PixBridge-branded gallery",
      "Community support",
    ],
  },
  {
    name: "Professional",
    price: { monthly: 49, annual: 39 },
    description: "For independent studios running events every week.",
    cta: "Start free trial",
    highlighted: true,
    features: [
      "Unlimited events",
      "Up to 25,000 photos / event",
      "AI face search & QR guest access",
      "Custom branding & watermark",
      "3 team seats",
      "Priority email support",
    ],
  },
  {
    name: "Premium",
    price: { monthly: 129, annual: 99 },
    description: "For growing studios and multi-photographer teams.",
    cta: "Start free trial",
    features: [
      "Everything in Professional",
      "Unlimited photos / event",
      "Custom domain",
      "Unlimited team seats",
      "Download analytics",
      "Priority chat support",
    ],
  },
  {
    name: "Enterprise",
    price: { monthly: -1, annual: -1 },
    description: "Self-hosted or multi-branch studio groups with custom SLAs.",
    cta: "Talk to sales",
    features: [
      "Self-hosted deployment option",
      "Multi-branch management",
      "Custom integrations",
      "Dedicated onboarding",
      "SLA-backed support",
    ],
  },
];

export const TESTIMONIALS = [
  {
    quote:
      "Guests used to email us for weeks asking 'where's my photo?' Now they scan a selfie and it's there in a second. It's the single biggest support-load reducer we've shipped.",
    name: "Ava Thornton",
    role: "Studio Owner, Thornton & Co. Weddings",
  },
  {
    quote:
      "We run four photographers across three venues on the same Saturday. PixBridge's hot folder + team roles means nothing gets missed and nothing gets delivered under the wrong brand.",
    name: "Marcus Lee",
    role: "Operations Director, Framewright Studios",
  },
  {
    quote:
      "The branded gallery alone paid for the subscription — clients think we built a custom web app for them.",
    name: "Priya Nandakumar",
    role: "Founder, Lumen Event Photography",
  },
  {
    quote:
      "Licensing and watermarking used to be a spreadsheet nightmare. Now it's a setting. I don't think about it anymore.",
    name: "Daniel Osei",
    role: "Creative Director, Osei Visuals",
  },
] as const;

export const FAQS = [
  {
    question: "How does AI Face Search work?",
    answer:
      "When photos are ingested, PixBridge detects faces and generates privacy-preserving embeddings. When a guest uploads a selfie, we compare embeddings in milliseconds and return every photo above the match confidence threshold — no manual tagging required.",
  },
  {
    question: "Can I use my own domain for guest galleries?",
    answer:
      "Yes. Professional and Premium plans support a fully custom domain (e.g. photos.yourstudio.com) with your logo, colors, and watermark applied automatically to every gallery.",
  },
  {
    question: "Do you support RAW files?",
    answer:
      "PixBridge ingests common RAW formats (CR2, NEF, ARW, DNG) alongside JPEG/TIFF via the hot-folder watcher, generating web-optimized previews while preserving full-resolution originals for download.",
  },
  {
    question: "What happens if I exceed my plan's photo limit?",
    answer:
      "We'll notify you before any limits are enforced — nothing is deleted or blocked automatically. You can upgrade instantly, and the new limits apply immediately.",
  },
  {
    question: "Is there a self-hosted option?",
    answer:
      "Yes — Enterprise plans support self-hosted deployment for studio groups with strict data residency or multi-branch requirements, with the same licensing model used across our hosted platform.",
  },
  {
    question: "How long does setup take?",
    answer:
      "Most studios are creating their first event within 10 minutes — create the event, point the watch folder, and share the QR code. No professional services required.",
  },
] as const;
