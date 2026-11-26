// Kieu mau khach (Designer 02 Sec 3.1): persona (ma Sim 0..4, 04 Sec 20.8.2a) -> silhouette. Ham thuan, khong float ngoai ve.
// persona 0,1 -> C2 sinh vien (ba lo); 2 -> C1 nhan vien van phong (cap/tui); 3 -> C4 nguoi lon tuoi (non la); 4 -> C3 du khach (mu rong vanh).

export const ARCH = Object.freeze({ C1: 0, C2: 1, C3: 2, C4: 3 });

export function archetypeOf(persona) {
  switch (persona) {
    case 0: case 1: return ARCH.C2;
    case 2: return ARCH.C1;
    case 3: return ARCH.C4;
    case 4: return ARCH.C3;
    default: return ARCH.C1;
  }
}

// Mau ao thap bao hoa (Sec 3.1) de 4 token la mau ruc nhat khung hinh.
export const SHIRT = [
  ['#4A5568', '#2E3A4A'],   // C1 xam/cham
  ['#8A8F6B', '#7A8A8C'],   // C2 be/xanh reu
  ['#D8D3C4', '#C9B79C'],   // C3 trang nga/nau nhat
  ['#6B5B4A', '#5E7A6B'],   // C4 nau/xanh la duc
];
export const SKIN = ['#E0B590', '#C98E63', '#F0CBA8', '#B77A52'];
export const PANTS = ['#2B2F38', '#3A3F4A', '#4A4036'];
export const HEIGHT = [1.0, 0.95, 1.0, 0.9]; // ty le theo kieu (C4 thap 1.55 m)

/** Chon mau theo appearanceSeed (uint32): xac dinh, khong dung ngau nhien may. */
export function pick(seed, n, salt) {
  let x = (Math.imul((seed >>> 0) ^ salt, 0x9e3779b1) >>> 0);
  x = Math.imul(x ^ (x >>> 15), 0x85ebca6b) >>> 0;
  return ((x ^ (x >>> 13)) >>> 0) % n;
}
