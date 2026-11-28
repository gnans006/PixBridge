export const photos = {
  wedding: { src: "/photography/wedding.webp", alt: "Newlyweds at their wedding" },
  portrait: { src: "/photography/portrait.webp", alt: "Portrait in soft natural light" },
  coast: { src: "/photography/coast.webp", alt: "A landscape at golden hour" },
  reception: { src: "/photography/reception.webp", alt: "A warmly lit event reception" },
  birthday: { src: "/photography/birthday.webp", alt: "A festive celebration table" },
  corporate: { src: "/photography/corporate.webp", alt: "Guests at a corporate event" },
  couple: { src: "/photography/couple.webp", alt: "A couple on their wedding day" },
  outdoor: { src: "/photography/outdoor.webp", alt: "Wildlife in an outdoor landscape" },
} as const;

export const workflowPhoto = {
  ...photos.couple,
  alt: "A bride and groom beside a pool as their wedding guests release red balloons",
  id: "0142",
  event: "The Garden Wedding",
  time: "17:42:08",
  studio: "Aster Studio",
} as const;

export const heroFrames = [
  { photo: photos.coast, x: -0.44, y: -0.04, z: -2.4, angle: -0.23, width: 0.19 },
  { photo: photos.portrait, x: -0.27, y: 0.06, z: -1.1, angle: -0.13, width: 0.22 },
  { photo: photos.wedding, x: 0, y: 0, z: 0, angle: -0.018, width: 0.38 },
  { photo: photos.reception, x: 0.27, y: 0.05, z: -1.1, angle: 0.13, width: 0.22 },
  { photo: photos.couple, x: 0.44, y: -0.055, z: -2.4, angle: 0.23, width: 0.19 },
] as const;