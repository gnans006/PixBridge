"use client";

import { Suspense, useEffect, useRef, useState } from "react";
import { Canvas, useFrame, useLoader, useThree } from "@react-three/fiber";
import { Mesh, TextureLoader, SRGBColorSpace, MathUtils, Vector3 } from "three";
import { heroFrames } from "@/lib/photography";

function Frame({ frame, index, pointer }: { frame: typeof heroFrames[number]; index: number; pointer: { x: number; y: number } }) {
  const ref = useRef<Mesh>(null);
  const { viewport, camera } = useThree();
  const texture = useLoader(TextureLoader, frame.photo.src);
  const { width, height } = viewport.getCurrentViewport(camera, new Vector3(0, 0, frame.z));
  const center = index === 2;
  const w = width * frame.width;
  const h = Math.min(w * (center ? 0.68 : 1.14), height * 0.84);
  const cover = Math.max(w / texture.image.width, h / texture.image.height);
  const rx = w / (texture.image.width * cover);
  const ry = h / (texture.image.height * cover);

  useEffect(() => {
    texture.colorSpace = SRGBColorSpace;
    texture.repeat.set(rx, ry);
    texture.offset.set((1 - rx) / 2, (1 - ry) / 2);
    texture.needsUpdate = true;
  }, [texture, rx, ry]);

  useFrame(({ clock }, delta) => {
    if (!ref.current) return;
    const time = clock.elapsedTime * 0.7 + index * 1.7;
    const mesh = ref.current;
    mesh.position.x = MathUtils.damp(mesh.position.x, frame.x * width + pointer.x * (0.13 + index * 0.025), 4, delta);
    mesh.position.y = MathUtils.damp(mesh.position.y, frame.y * height + Math.sin(time) * 0.045 + pointer.y * 0.12, 4, delta);
    mesh.rotation.y = MathUtils.damp(mesh.rotation.y, pointer.x * 0.14 - frame.angle * 1.1, 4, delta);
    mesh.rotation.x = MathUtils.damp(mesh.rotation.x, pointer.y * 0.12, 4, delta);
  });

  return (
    <mesh ref={ref} position={[frame.x * width, frame.y * height, frame.z]} rotation={[0, 0, frame.angle]}>
      <planeGeometry args={[w, h]} />
      <meshBasicMaterial map={texture} color={center ? "#ffffff" : "#d5cde4"} toneMapped={false} />
      <mesh position={[0, 0, -0.012]}>
        <planeGeometry args={[w + 0.035, h + 0.035]} />
        <meshBasicMaterial color="#494052" />
      </mesh>
    </mesh>
  );
}

function Scene({ onReady }: { onReady: (ready: boolean) => void }) {
  const pointer = useRef({ x: 0, y: 0 });
  useEffect(() => {
    const move = (event: PointerEvent) => {
      pointer.current.x = event.clientX / window.innerWidth * 2 - 1;
      pointer.current.y = 1 - event.clientY / window.innerHeight * 2;
    };
    onReady(true);
    window.addEventListener("pointermove", move, { passive: true });
    return () => { window.removeEventListener("pointermove", move); onReady(false); };
  }, [onReady]);
  return heroFrames.map((frame, index) => <Frame key={frame.photo.src} frame={frame} index={index} pointer={pointer.current} />);
}

export function PhotoFieldCanvas({ onReady }: { onReady: (ready: boolean) => void }) {
  const host = useRef<HTMLDivElement>(null);
  const [enabled, setEnabled] = useState(false);
  const [visible, setVisible] = useState(false);
  useEffect(() => {
    const element = host.current;
    if (!element) return;
    const query = window.matchMedia("(min-width: 768px) and (prefers-reduced-motion: no-preference)");
    const update = () => setEnabled(query.matches);
    update();
    query.addEventListener("change", update);
    const observer = new IntersectionObserver(([entry]) => setVisible(entry.isIntersecting));
    observer.observe(element);
    return () => { observer.disconnect(); query.removeEventListener("change", update); };
  }, []);
  return (
    <div ref={host} className="pointer-events-none absolute inset-0">
      {enabled && <Canvas fallback={null} frameloop={visible ? "always" : "demand"} dpr={[1, 1.5]} camera={{ position: [0, 0, 6], fov: 40 }}>
        <Suspense fallback={null}><Scene onReady={onReady} /></Suspense>
      </Canvas>}
    </div>
  );
}