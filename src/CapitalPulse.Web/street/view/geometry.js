// Hinh hoc trinh dien (Presentation): toa do mat bang tu layout (config/streets/*.street.json) + vi tri cac "o" trong quan.
// Float duoc phep o Presentation (04 Sec 3.4.2). Quy uoc truc: X = dong (sang phai man hinh), Z = ve phia camera; phia A (quan) o Z am,
// cua quan o z = -yCm/100. Cam o z duong nhin ve -z nen +X nam ben phai. Designer 02 Sec 1.2: cua so 60 m, quan A6 = 5 m x 12 m.

export const STRIDE_M = 0.7;          // 1 buoc chan (tieu chi lien tuc: <= 1 buoc/khung o 60 FPS, toi da 4x)

export class Layout {
  constructor(json) {
    this.json = json;
    this.streetId = json.streetId;
    this.nodes = new Map(json.nodes.map((n) => [n.id, { id: n.id, x: n.xCm / 100, z: -n.yCm / 100, tag: n.tag }]));
    this.windowX0 = json.presentationWindow.startXCm / 100;
    this.windowX1 = json.presentationWindow.endXCm / 100;
    this.simX0 = json.simSegment.startXCm / 100;
    this.simX1 = json.simSegment.endXCm / 100;
    this.shops = new Map();
    for (const s of json.storefronts) {
      const door = this.nodes.get(s.doorNode);
      const lot = json.lots.find((l) => l.id === s.lotId);
      this.shops.set(s.id, new ShopGeometry(s.id, door.x, door.z, s.seats, lot ? lot.frontageCm / 100 : 5, s.fnbFormat));
    }
  }

  nodePoint(id) { return this.nodes.get(id); }

  /** Duong gap khuc (m) tu mang nodeId; tra {pts:[{x,z}], cum:[m tich luy], len}. */
  polyline(path) { return polyFromPts(path.map((id) => this.nodes.get(id))); }
}

/** Duong gap khuc tu mang diem {x,z}. */
export function polyFromPts(pts) {
  const cum = [0];
  for (let i = 1; i < pts.length; i++) cum.push(cum[i - 1] + Math.hypot(pts[i].x - pts[i - 1].x, pts[i].z - pts[i - 1].z));
  return { pts, cum, len: cum[cum.length - 1] };
}

/** Diem tai khoang cach d (m) doc duong gap khuc; kep [0,len]. Ham THUAN. */
export function pointAt(poly, d) {
  const { pts, cum, len } = poly;
  if (pts.length === 0) return { x: 0, z: 0, dx: 1, dz: 0 };
  if (pts.length === 1 || d <= 0) {
    const nx = pts.length > 1 ? pts[1] : pts[0];
    return { x: pts[0].x, z: pts[0].z, dx: nx.x - pts[0].x, dz: nx.z - pts[0].z };
  }
  if (d >= len) {
    const a = pts[pts.length - 2], b = pts[pts.length - 1];
    return { x: b.x, z: b.z, dx: b.x - a.x, dz: b.z - a.z };
  }
  let i = 1;
  while (cum[i] < d) i++;
  const a = pts[i - 1], b = pts[i];
  const seg = cum[i] - cum[i - 1];
  const t = seg > 0 ? (d - cum[i - 1]) / seg : 0;
  return { x: a.x + (b.x - a.x) * t, z: a.z + (b.z - a.z) * t, dx: b.x - a.x, dz: b.z - a.z };
}

/** Quan: khung 5 x 12 m, cua o (doorX, doorZ); do sau y tinh tu mat tien vao trong (z = doorZ - y). */
export class ShopGeometry {
  constructor(id, doorX, doorZ, seats, widthM, format) {
    this.id = id; this.doorX = doorX; this.doorZ = doorZ; this.seats = seats; this.width = widthM; this.depth = 12; this.format = format;
    this.counterY = 7.0;     // mat quay (quay 7.0..7.8 m)
  }

  /** Vi tri o hang doi dat mon: o 0 = dau hang (o quay); tran ra vi he khi het cho trong quan. */
  queueSlot(k) {
    const y = 6.4 - 0.75 * k;
    if (y >= 0.7) return { x: this.doorX, z: this.doorZ - y, face: 0 };
    const j = k - (Math.floor((6.4 - 0.7) / 0.75) + 1);
    return { x: this.doorX - 1.0 - 0.55 * j, z: 0.25, face: 0 };
  }

  /** Cho ghe ben ngoai (WaitingSeat): dung truoc cua tren via he. */
  waitSlot(i) { return { x: this.doorX + 1.0 + 0.55 * i, z: 0.35, face: 0 }; }

  /** Cho nhan mon (WaitingPrep): ben trai quay. */
  prepSlot(i) { return { x: this.doorX - 1.1 - 0.45 * (i % 3), z: this.doorZ - (6.4 - 0.55 * Math.floor(i / 3)), face: 0 }; }

  /** Dang tra tien (Paying): ben phai quay. */
  paySlot(i) { return { x: this.doorX + 1.1, z: this.doorZ - (6.4 - 0.6 * i), face: 0 }; }

  /** Ghe so seatId (1-based): 6 hang x 2 phia x 2 ghe = 24 ghe; seatId > so ghe: quay vong. */
  seatPos(seatId) {
    const s = Math.max(1, seatId) - 1;
    const table = Math.floor(s / 2) % 12;
    const side = table % 2;
    const row = Math.floor(table / 2);
    const tx = this.doorX + (side ? 1.55 : -1.55);
    const y = 1.5 + 0.7 * row;
    const j = s % 2;
    return { x: tx + (j ? 0.38 : -0.38), z: this.doorZ - y, face: j ? -1 : 1, tableX: tx, tableZ: this.doorZ - y };
  }

  /** Toa do 12 ban (2 ghe moi ban) de scene ve. */
  tables() {
    const out = [];
    for (let t = 0; t < 12; t++) {
      const side = t % 2, row = Math.floor(t / 2);
      out.push({ x: this.doorX + (side ? 1.55 : -1.55), z: this.doorZ - (1.5 + 0.7 * row) });
    }
    return out;
  }
}
