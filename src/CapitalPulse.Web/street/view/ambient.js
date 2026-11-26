// Khach nen (DEC-142, T1): CHI o client, sinh tu `ambientMilli` do Sim dua kem frame. Ham THUAN cua (so luong, game-giay):
// khong la su kien, khong co agentId trong reducer, khong cham So cai/hash (T1: "khach nen khong cham so").
// Duong di: via he phia A (z = +0.9, tranh lan di cua khach intent z ~ 0) va via he phia B (z = +12.2), di doc cua so trinh dien, vong lai o hai mep (nam ngoai khung hinh/da mo dan).

export const AMBIENT_MAX = 20;       // tran khach nen (VS1.4 cong: <= 20)
const MPS = 1.2;                     // cung toc do voi khach intent (m / game-giay)

export function ambientCount(ambientMilli) {
  const m = Math.min(1000, Math.max(0, ambientMilli));
  return Math.floor((AMBIENT_MAX * m + 500) / 1000); // round(AMBIENT_MAX * milli / 1000), so nguyen
}

function h32(i) {
  let x = (Math.imul(i + 1, 0x9e3779b1) ^ 0x85ebca6b) >>> 0;
  x = Math.imul(x ^ (x >>> 15), 0x2c1b3c6d) >>> 0;
  x = Math.imul(x ^ (x >>> 12), 0x297a2d39) >>> 0;
  return (x ^ (x >>> 15)) >>> 0;
}

/** Danh sach khach nen tai t: [{i, x, z, fx, fz, kind}] (kind 0..3 = C1,C2,C3,C4). */
export function ambientAt(count, t, x0, x1) {
  const span = x1 - x0;
  const out = [];
  for (let i = 0; i < count; i++) {
    const h = h32(i);
    const dir = (h & 1) ? 1 : -1;
    const sideB = ((h >>> 1) & 1) === 1;
    const phase = ((h >>> 3) % 10000) / 10000 * span;
    const mps = MPS * (0.75 + (((h >>> 17) % 100) / 100) * 0.5);
    let u = (phase + dir * mps * t) % span;
    if (u < 0) u += span;
    out.push({
      i,
      x: x0 + u,
      z: (sideB ? 12.2 : 0.9) + (((h >>> 9) % 7) - 3) * 0.12,
      fx: dir, fz: 0,
      kind: (h >>> 24) & 3,
    });
  }
  return out;
}
