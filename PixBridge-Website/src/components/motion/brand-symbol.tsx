import { useId } from "react";
import { motion, useTransform, type MotionValue } from "framer-motion";

export type BrandMotionValues = {
  focus: MotionValue<number>;
  pointerX: MotionValue<number>;
  pointerY: MotionValue<number>;
};

const trail = [
  { x: 158, y: 112, r: 1.8, fill: "#d6b7ff" },
  { x: 152, y: 117, r: 1.2, fill: "#a97bff" },
  { x: 146, y: 125, r: 1.5, fill: "#76c9ff" },
  { x: 142, y: 124, r: 0.9, fill: "#ffffff" },
  { x: 136, y: 130, r: 1.1, fill: "#a97bff" },
];

export function BrandSymbol({ focus, pointerX, pointerY }: BrandMotionValues) {
  const instance = useId();
  const id = (name: string) => `${instance}-${name}`;
  const ref = (name: string) => `url(#${id(name)})`;
  const ringScale = useTransform(focus, [0, 1], [1, 1.08]);
  const reflectionX = useTransform(pointerX, [-1, 1], [-4, 4]);
  const reflectionY = useTransform(pointerY, [-1, 1], [-4, 4]);

  return (
    <svg aria-hidden="true" focusable="false" viewBox="20 40 196 196" className="block size-full overflow-visible" data-brand-symbol>
      <defs>
        <linearGradient id={id("bridge")} x1="60" y1="68" x2="174" y2="221" gradientUnits="userSpaceOnUse">
          <stop stopColor="#8f9cf3" />
          <stop offset=".48" stopColor="#4f5cda" />
          <stop offset="1" stopColor="#9458ff" />
        </linearGradient>
        <linearGradient id={id("arrow")} x1="210" y1="44" x2="138" y2="126" gradientUnits="userSpaceOnUse">
          <stop stopColor="#7bd5ff" />
          <stop offset=".48" stopColor="#3586ff" />
          <stop offset="1" stopColor="#5552ed" />
        </linearGradient>
        <radialGradient id={id("glass")} cx="44%" cy="35%" r="60%">
          <stop stopColor="#47b9ff" />
          <stop offset=".48" stopColor="#2446b4" />
          <stop offset=".76" stopColor="#4e20b1" />
          <stop offset="1" stopColor="#0b102b" />
        </radialGradient>
        <linearGradient id={id("scan")} x2="0%" y2="100%">
          <stop stopColor="#64bfff" stopOpacity="0" />
          <stop offset=".86" stopColor="#64bfff" stopOpacity=".45" />
          <stop offset="1" stopColor="#c8edff" />
        </linearGradient>
        <radialGradient id={id("pulse")}>
          <stop stopColor="#ba83ff" stopOpacity=".7" />
          <stop offset="1" stopColor="#7466ff" stopOpacity="0" />
        </radialGradient>
        <clipPath id={id("optics")}>
          <circle cx="126" cy="137" r="23" />
        </clipPath>
        <mask id={id("bridge-mask")} maskUnits="userSpaceOnUse" x="20" y="40" width="196" height="196">
          <rect data-bridge-reveal x="20" y="40" width="200" height="196" fill="white" />
        </mask>
        <mask id={id("arrow-mask")} maskUnits="userSpaceOnUse" x="20" y="40" width="196" height="196">
          <g transform="translate(138 126) rotate(-45)">
            <rect data-arrow-reveal x="-28" y="-85" width="168" height="170" fill="white" />
          </g>
        </mask>
      </defs>

      <g mask={ref("bridge-mask")}>
        <path fill="#4c56a9" d="M37 222h13c6 0 11-2 15-7l19-24H52z" />
        <path fill={ref("bridge")} d="M35 88l11-18c3-5 8-7 14-7h34c6 0 10 2 14 7l19 24-19 18-21-24z" />
        <path fill={ref("bridge")} d="M35 88h28l41 43 2 12-61 71c-7 8-13 8-18 2-6-7-5-16 1-24l45-54-35-39c-3-4-4-7-3-11z" />
        <path fill={ref("bridge")} d="M148 137l48 53c12 13 5 32-13 32h-35c-6 0-10-2-14-7l-40-45 18-16 33 42h20l-32-37z" />
        <motion.path data-bridge-light initial={false} opacity={0} d="M41 204 93 141M105 170l39 39h40" fill="none" stroke="#b8c5ff" strokeWidth="1.8" strokeLinecap="round" />
      </g>
      <path data-brand-arrow mask={ref("arrow-mask")} fill={ref("arrow")} d="M170 58l42-14-8 53-11-10-35 42-24-20 45-45z" />

      <motion.g data-match initial={false} opacity={0} style={{ transformOrigin: "center", transformBox: "fill-box" }}>
        <circle cx="126" cy="137" r="43" fill={ref("pulse")} />
        <circle cx="126" cy="137" r="26" fill="none" stroke="#c5a5ff" strokeWidth="1.5" />
      </motion.g>
      <circle cx="126" cy="137" r="32" fill="#121229" stroke="#a4adf5" strokeWidth="2" />
      <circle cx="126" cy="137" r="26" fill="#090e25" />
      <motion.g style={{ scale: ringScale, transformOrigin: "center", transformBox: "fill-box" }}>
        <circle cx="126" cy="137" r="22.5" fill="none" stroke="#4c61a1" strokeWidth="1.5" />
        <circle cx="126" cy="137" r="18" fill="#0e1740" stroke="#364779" />
        <circle cx="126" cy="137" r="14" fill={ref("glass")} />
        <circle cx="126" cy="137" r="6" fill="#040b29" />
      </motion.g>
      <g clipPath={ref("optics")}>
        <g data-lens-rotor>
        <motion.g style={{ x: reflectionX, y: reflectionY }}>
          <path d="M116 132a11 11 0 0 1 11-6" fill="none" stroke="#a4d8ff" strokeLinecap="round" strokeWidth="2" />
          <path d="M133 143a9 9 0 0 1-10 3" fill="none" stroke="#a271ff" strokeLinecap="round" strokeWidth="2" />
          <circle cx="124" cy="134" r="1.8" fill="#8acaff" />
        </motion.g>
        </g>
        <circle data-shutter cx="126" cy="137" r="23" fill="#070a15" opacity="0" />
        <motion.path data-glint initial={false} opacity={0} d="M118 155l14-36" stroke="#d5ecff" strokeWidth="3" strokeLinecap="round" />
        <motion.rect data-scan initial={false} opacity={0} x="102" y="126" width="48" height="12" fill={ref("scan")} />
        <motion.g data-scan-dot initial={false} opacity={0} fill="#75d7ff">
          <circle cx="116" cy="141" r="1.5" />
          <circle cx="130" cy="131" r="1.3" />
          <circle cx="137" cy="142" r="1.7" />
        </motion.g>
      </g>
      <motion.g data-delivery-trail initial={false} opacity={0}>
        {trail.map(({ x, y, r, fill }) => <circle key={x} cx={x} cy={y} r={r} fill={fill} />)}
      </motion.g>
    </svg>
  );
}