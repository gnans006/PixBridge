# PixBridge Studio OS

A Next.js 15 product launch for photography studios. The homepage is a nine-chapter experience, not a feature grid. Start locally with `npm ci` and `npm run dev`. Run `npm run lint` and `npm run build` before deploying; `npm start` serves the production build.

## Structure

| Location | Responsibility |
| --- | --- |
| `src/app/` | App Router routes, metadata, global styling, and homepage chapter order |
| `src/components/sections/` | Interactive and editorial chapters; each owns its content and UI state |
| `src/components/layout/` and `src/components/ui/` | Shared navigation, footer, and accessible primitives |
| `src/components/motion/launch-experience.tsx` | Scoped scroll progress, parallax, chapter transitions, and motion preferences |
| `src/components/three/photo-field.tsx` | Lazy desktop WebGL scene with textured photo planes and pointer depth |
| `src/lib/photography.ts` and `public/photography/` | Local WebP photo catalog and accessible descriptions |

## Component breakdown

1. `Hero`: full-screen introduction and layered photo reel. Static photos appear before WebGL loads and on small or reduced-motion screens.
2. `ScrollStory`: Capture → Index → AI Recognition → Gallery Creation → Photo Search → Memory Delivery. A sticky desktop preview follows the reader; mobile uses a vertical, illustrated sequence.
3. `FaceSearchDemo`: sample or local selfie → scan animation → sample results. Files never leave the browser. Results are fixed, not inferred from the selfie.
4. `StudioOsShowcase`: keyboard-navigable Events, Gallery, AI Search, and Deliveries tabs with sample data.
5. `BrandShowcase`: four themes and an editable gallery name with instant preview.
6. `AiVisualization`: an illustrative vector network, animated matching lines, and pulsing nodes.
7. `PhotoWall`: seamless, independent masonry tracks with hover zoom and a pause button.
8. `PricingTable`: billing-period switching and pointer spotlights.
9. `CtaSection`: photographic closing scene and contact handoff.

## Animation architecture

- **GSAP ScrollTrigger:** Owns document scroll progress, the workflow’s active stage, and scrubbed parallax on dedicated wrappers. Triggers are disposed on unmount.
- **Framer Motion:** Owns state transitions, image swaps, staggered results, and chapter rules. Parallax and component animations target different elements so they do not overwrite each other’s transforms.
- **React Three Fiber:** Owns hero perspective and eased pointer movement. The scene loads separately and stops continuous rendering out of view. A static image composition keeps the hero usable without WebGL.
- **CSS:** Owns hover feedback and the masonry loop. Reduced-motion mode removes parallax and continuous loops while preserving all interactive content.

## Launch boundaries

The website implements the front-end launch, not the PixBridge application. No recognition API, gallery storage, payment integration, or CRM is connected. The contact form opens an email draft; confirm the destination in `src/lib/constants.ts` before publishing. The included sample imagery is sourced from [Unsplash](https://unsplash.com/license); use approved studio imagery for the public launch.

## Five plain-text prompts for future iterations

1. Build only the hero: compose a full-screen photography reel in 3D with readable typography, pointer depth, and a static fallback.
2. Build only the workflow: make scrolling move through all six stages, with a sticky image on desktop and a readable timeline on mobile.
3. Build only Find My Photos: make the local upload and sample flows playable, animate the scan and results, and label simulation clearly.
4. Build only Brand Experience: build a live gallery preview with four themes and an editable gallery name.
5. Assemble the nine chapters in order. Check production styling, keyboard interactions, mobile layout, and reduced motion. Keep the product mockup inside its own chapter.