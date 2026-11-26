// Anh sang theo GameClock (Designer 02 Sec 8A.3/8A.4): 11 khoa (K0..K10) theo minuteOfDay THUC SO; noi suy smoothstep giua 2 khoa ke nhau (khong ease khac),
// mau noi suy trong khong gian sRGB-tuyen tinh. KHONG gan vao nhan buoc (period): nhan buoc chi la chu tren HUD (Sec 8A.1) nen khong co diem nhay luc 18:00.
// Ham THUAN cua minuteOfDay: khong Date, khong dong ho may (rao chan #7).

const hex = (s) => [parseInt(s.slice(1, 3), 16), parseInt(s.slice(3, 5), 16), parseInt(s.slice(5, 7), 16)];
const toLin = (v) => { const c = v / 255; return c <= 0.04045 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4); };
const toSrgb = (l) => 255 * (l <= 0.0031308 ? l * 12.92 : 1.055 * Math.pow(l, 1 / 2.4) - 0.055);
const lerp = (a, b, t) => a + (b - a) * t;
const smooth = (t) => t * t * (3 - 2 * t);

function mixRgb(a, b, t) {
  return [0, 1, 2].map((i) => toSrgb(lerp(toLin(a[i]), toLin(b[i]), t)));
}

// minute: gio game * 60; sunEl: do cao mat troi (do, am = duoi chan troi); dirX: -1 Tay..+1 Dong; lightEl: do cao dung de dat den dinh huong (trang thay mat troi ban dem);
// dir: mau directional; di/hi: cuong do directional/hemisphere; top/hor: troi dinh/chan troi; fog: suong.
// Dong K9/K10: spec chi cho "troi #1B2340 + anh #FFB357" => chan troi = tron 20%/12% mau anh cam vao troi dinh (Tech Lead tinh, ghi HANDOFF).
export const KEYS = [
  { id: 'K0', minute: 270, sunEl: -12, lightEl: 35, dirX: 0, dir: hex('#4C6A9C'), di: 0.0, hi: 0.30, top: hex('#1B2340'), hor: hex('#34406A'), fog: hex('#2A3558') },
  { id: 'K1', minute: 330, sunEl: 4, lightEl: 8, dirX: 1, dir: hex('#FFD2A8'), di: 0.45, hi: 0.50, top: hex('#6F86A8'), hor: hex('#F3C9A0'), fog: hex('#D9DCE0') },
  { id: 'K2', minute: 420, sunEl: 25, lightEl: 25, dirX: 1, dir: hex('#FFEEDD'), di: 0.85, hi: 0.60, top: hex('#8FC7E8'), hor: hex('#EAF3F8'), fog: hex('#DCE6EA') },
  { id: 'K3', minute: 570, sunEl: 55, lightEl: 55, dirX: 0.8, dir: hex('#FFF4E8'), di: 1.00, hi: 0.70, top: hex('#8FC7E8'), hor: hex('#FFFFFF'), fog: hex('#EAF3F8') },
  { id: 'K4', minute: 720, sunEl: 82, lightEl: 82, dirX: 0, dir: hex('#FFF9F2'), di: 1.15, hi: 0.70, top: hex('#8FC7E8'), hor: hex('#FFFFFF'), fog: hex('#F2F6F9') },
  { id: 'K5', minute: 900, sunEl: 50, lightEl: 50, dirX: -0.8, dir: hex('#FFF2E2'), di: 0.95, hi: 0.60, top: hex('#8FC7E8'), hor: hex('#FFFFFF'), fog: hex('#EAF3F8') },
  { id: 'K6', minute: 1020, sunEl: 20, lightEl: 20, dirX: -1, dir: hex('#FFD9B0'), di: 0.85, hi: 0.55, top: hex('#8FC7E8'), hor: hex('#FFD9A0'), fog: hex('#F5E0C0') },
  { id: 'K7', minute: 1065, sunEl: 3, lightEl: 8, dirX: -1, dir: hex('#FFC58F'), di: 0.80, hi: 0.50, top: hex('#F7A963'), hor: hex('#FFD9A0'), fog: hex('#F7C490') },
  { id: 'K8', minute: 1110, sunEl: -6, lightEl: 8, dirX: -1, dir: hex('#FFC58F'), di: 0.10, hi: 0.40, top: hex('#3E3A5E'), hor: hex('#F7A963'), fog: hex('#3E3A5E') },
  { id: 'K9', minute: 1170, sunEl: -30, lightEl: 35, dirX: 0, dir: hex('#4C6A9C'), di: 0.25, hi: 0.35, top: hex('#1B2340'), hor: hex('#494045'), fog: hex('#2A3558') },
  { id: 'K10', minute: 1380, sunEl: -40, lightEl: 35, dirX: 0, dir: hex('#4C6A9C'), di: 0.20, hi: 0.30, top: hex('#141A33'), hor: hex('#302C37'), fog: hex('#1A2240') },
];

/** Buoc 0..1 tu `a` den `b` (da smoothstep) cua `t` trong [a,b]. */
const ramp = (t, a, b) => smooth(Math.min(1, Math.max(0, (t - a) / (b - a))));

/** Tham so anh sang tai minuteOfDay thuc so (0 <= m < 1440; ham tu chuan hoa). */
export function lightAt(minute) {
  let m = ((minute % 1440) + 1440) % 1440;
  if (m < KEYS[0].minute) m += 1440; // doan K10 -> K0 vat qua nua dem
  let i = KEYS.length - 1;
  for (let k = 0; k < KEYS.length; k++) { if (KEYS[k].minute <= m) i = k; }
  const a = KEYS[i];
  const b = KEYS[(i + 1) % KEYS.length];
  const aM = a.minute;
  const bM = b.minute > aM ? b.minute : b.minute + 1440;
  const t = smooth(Math.min(1, Math.max(0, (m - aM) / (bM - aM))));
  const mm = m % 1440;
  // Den duong: tat dan 05:15 -> 06:15, bat dan 17:30 -> 18:30 (Sec 8A.2); neon ban ngay 35% -> 100% tu 18:00
  const lamp = mm < 315 ? 1 : mm < 375 ? 1 - ramp(mm, 315, 375) : mm < 1050 ? 0 : ramp(mm, 1050, 1110);
  return {
    minute: mm,
    sunEl: lerp(a.sunEl, b.sunEl, t),
    lightEl: lerp(a.lightEl, b.lightEl, t),
    dirX: lerp(a.dirX, b.dirX, t),
    dir: mixRgb(a.dir, b.dir, t),
    dirIntensity: lerp(a.di, b.di, t),
    hemiIntensity: lerp(a.hi, b.hi, t),
    skyTop: mixRgb(a.top, b.top, t),
    skyHorizon: mixRgb(a.hor, b.hor, t),
    fog: mixRgb(a.fog, b.fog, t),
    lamp: Math.min(1, Math.max(0, lamp)),
    neon: 0.35 + 0.65 * lamp,
    shadows: lerp(a.sunEl, b.sunEl, t) > 8, // bong chi bat ban ngay (do cao > 8 do, Sec 8A.7)
  };
}

/** Ten buoc theo `period` do Sim gui (0 Sang, 1 Trua, 2 Chieu, 3 Toi) - chi la chu tren HUD. */
export const PERIOD_NAMES = ['SÁNG', 'TRƯA', 'CHIỀU', 'TỐI'];
