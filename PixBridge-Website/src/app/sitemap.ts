import type { MetadataRoute } from "next";
import { SITE } from "@/lib/constants";

const ROUTES = [
  "",
  "/features",
  "/find-my-photos",
  "/brand-experience",
  "/pricing",
  "/about",
  "/contact",
];

export default function sitemap(): MetadataRoute.Sitemap {
  const now = new Date();
  return ROUTES.map((path) => ({
    url: `${SITE.url}${path}`,
    lastModified: now,
    changeFrequency: path === "" ? "weekly" : "monthly",
    priority: path === "" ? 1 : 0.7,
  }));
}
