import type { Metadata } from "next";
import { Hero } from "@/components/sections/hero";
import { ScrollStory } from "@/components/sections/scroll-story";
import { FaceSearchDemo } from "@/components/sections/face-search-demo";
import { StudioOsShowcase } from "@/components/sections/studio-os-showcase";
import { BrandShowcase } from "@/components/sections/brand-showcase";
import { AiVisualization } from "@/components/sections/ai-visualization";
import { PhotoWall } from "@/components/sections/photo-wall";
import { PricingTable } from "@/components/sections/pricing-table";
import { CtaSection } from "@/components/sections/cta-section";
import { LaunchChapter, LaunchExperience } from "@/components/motion/launch-experience";

export const metadata: Metadata = {
  title: "PixBridge Studio OS — The Operating System for Photography Studios",
  alternates: { canonical: "/" },
};

export default function Home() {
  return (
    <LaunchExperience>
      <LaunchChapter id="intro"><Hero /></LaunchChapter>
      <LaunchChapter id="workflow"><ScrollStory /></LaunchChapter>
      <LaunchChapter id="find"><FaceSearchDemo /></LaunchChapter>
      <LaunchChapter id="studio"><StudioOsShowcase /></LaunchChapter>
      <LaunchChapter id="brand"><BrandShowcase /></LaunchChapter>
      <LaunchChapter id="ai"><AiVisualization /></LaunchChapter>
      <LaunchChapter id="photography"><PhotoWall /></LaunchChapter>
      <LaunchChapter id="plans"><PricingTable /></LaunchChapter>
      <LaunchChapter id="get-started"><CtaSection /></LaunchChapter>
    </LaunchExperience>
  );
}
