"use client";

import { Component, useEffect, useRef, type ReactNode } from "react";
import { Canvas, useFrame, useThree } from "@react-three/fiber";
import { AdditiveBlending, type Group, type MeshBasicMaterial } from "three";
import type { BrandMotionValues } from "@/components/motion/brand-symbol";

class LensBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  state = { failed: false };
  static getDerivedStateFromError() { return { failed: true }; }
  render() { return this.state.failed ? null : this.props.children; }
}

function LensReflection({ focus, pointerX, pointerY }: BrandMotionValues) {
  const reflection = useRef<Group>(null);
  const rim = useRef<MeshBasicMaterial>(null);
  const invalidate = useThree((state) => state.invalidate);

  useEffect(() => {
    const unsubscribe = [focus, pointerX, pointerY].map((value) => value.on("change", () => invalidate()));
    invalidate();
    return () => unsubscribe.forEach((dispose) => dispose());
  }, [focus, invalidate, pointerX, pointerY]);

  useFrame(() => {
    if (!reflection.current || !rim.current) return;
    const x = pointerX.get();
    const y = pointerY.get();
    const zoom = focus.get();
    reflection.current.position.set(x * 0.14, -y * 0.14, 0);
    reflection.current.rotation.set(y * 0.32, x * 0.32, -0.3 + x * 0.2);
    reflection.current.scale.setScalar(1 + zoom * 0.08);
    rim.current.opacity = 0.19 + zoom * 0.35;
  });

  return (
    <group ref={reflection}>
      <mesh position={[0, 0, 0.1]}>
        <torusGeometry args={[0.72, 0.023, 6, 32, Math.PI * 0.8]} />
        <meshBasicMaterial ref={rim} color="#80cbff" opacity={0.19} transparent blending={AdditiveBlending} depthWrite={false} toneMapped={false} />
      </mesh>
      <mesh rotation={[0, 0, Math.PI * 1.15]}>
        <torusGeometry args={[0.48, 0.028, 6, 24, Math.PI * 0.57]} />
        <meshBasicMaterial color="#b776ff" opacity={0.23} transparent blending={AdditiveBlending} depthWrite={false} toneMapped={false} />
      </mesh>
    </group>
  );
}

export function BrandLensScene(props: BrandMotionValues) {
  return (
    <div aria-hidden="true" data-brand-lens className="pointer-events-none absolute top-[49.49%] left-[54.08%] aspect-square w-[19%] -translate-x-1/2 -translate-y-1/2 overflow-hidden rounded-full">
      <LensBoundary>
        <Canvas fallback={null} frameloop="demand" dpr={[1, 1.25]} orthographic camera={{ position: [0, 0, 4], zoom: 8 }} gl={{ alpha: true, antialias: true, powerPreference: "low-power" }}>
          <LensReflection {...props} />
        </Canvas>
      </LensBoundary>
    </div>
  );
}