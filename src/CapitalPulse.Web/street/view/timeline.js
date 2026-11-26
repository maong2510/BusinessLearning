// Timeline trinh dien (04 Sec 20.10 muc 2): dung dong thoi gian moi agent tu SU KIEN.
//   - Spawned/Walk  -> doan di {t0, speed, nodePath}: vi tri la ham THUAN pointAt(path, speed * (t - t0)) (Sec 20.10, "khong can thong tin nao ngoai su kien").
//   - Hang doi/cho ghe/cho mon/tra tien -> doan "dung" tai o (slot) la ham cua CHI SO trong mang; khi hang doi doi, tung nguoi con lai nhan 1 doan moi (don hang, khong can su kien tung nguoi).
//   - Sim KHONG co hinh hoc noi that: khi doi doan, agent DI BO tu vi tri hien tai (startPose) toi dich bang chinh toc do di bo cua no => khong bao gio nhay
//     (tieu chi VS1.4 (4): <= 1 buoc chan/khung o 60 FPS, toi da 4x). Doan di dau tien sau noi that them 1 chang noi startPose -> nut dau; thoi diem toi cua tre toi da D / toc do.
// Ham thuan cua (events, t): khong dong ho may, khong ngau nhien, khong phan hoi ve Sim. Float chi cho viec ve (Presentation).

import { pointAt, polyFromPts } from './geometry.js';

const EPS = 1e-6;
/** [GIA DINH Designer] sau bao lau (game-giay) cho truoc PrepStarted thi vong dem chuyen --warn -> --neg (dau vet INC-01). 150 s ~ 2,5 phut = mot phan T_pat (7 phut). */
export const WAIT_NEG_SEC = 150;
/** Tam giac "!" cua khach bo ve hien 1,5 s thuc o 1x (= 9 game-giay; 6 game-giay/giay thuc, presentationClock). */
export const WALKOUT_MARK_SEC = 9;

function evalSeg(s, t) {
  if (s.kind === 'walk') {
    const d = Math.max(0, s.mps * (t - s.t0));
    const p = pointAt(s.poly, d);
    const l = Math.hypot(p.dx, p.dz) || 1;
    return { x: p.x, z: p.z, fx: p.dx / l, fz: p.dz / l, moving: d < s.poly.len - EPS };
  }
  // 'hold': di thang tu start toi dich (x,z) voi toc do mps, roi dung
  const d = Math.max(0, s.mps * (t - s.t0));
  if (s.D <= EPS || d >= s.D) return { x: s.x, z: s.z, fx: s.fx, fz: s.fz, moving: false };
  const u = d / s.D;
  return { x: s.start.x + (s.x - s.start.x) * u, z: s.start.z + (s.z - s.start.z) * u, fx: (s.x - s.start.x) / s.D, fz: (s.z - s.start.z) / s.D, moving: true };
}

export class Timeline {
  constructor(layout) {
    this.layout = layout;
    this.agents = new Map();
    this.zones = new Map(); // sf -> {q:[], w:[], p:[], pay:[]}
    this.maxTick = -1;
  }

  _zones(sf) {
    let z = this.zones.get(sf);
    if (!z) { z = { q: [], w: [], p: [], pay: [] }; this.zones.set(sf, z); }
    return z;
  }

  _slotPos(sf, zone, i) {
    const shop = this.layout.shops.get(sf);
    if (!shop) return null;
    const p = zone === 'q' ? shop.queueSlot(i) : zone === 'w' ? shop.waitSlot(i) : zone === 'p' ? shop.prepSlot(i) : shop.paySlot(i);
    return { x: p.x, z: p.z, fx: 0, fz: zone === 'w' ? 1 : -1 };
  }

  _push(a, seg) {
    const last = a.segs[a.segs.length - 1];
    if (last && seg.t0 < last.t0) seg.t0 = last.t0;
    seg.start = last ? this._evalAgent(a, seg.t0) : null;
    a.segs.push(seg);
  }

  _evalAgent(a, t) {
    let i = a.segs.length - 1;
    while (i > 0 && a.segs[i].t0 > t) i--;
    const p = evalSeg(a.segs[i], t);
    return { x: p.x, z: p.z };
  }

  /** Doan di theo nodePath; neu agent dang o cho khac nut dau thi them chang noi (di bo tu cho hien tai). */
  _walk(a, t, path, speedCm) {
    const pts = path.map((id) => this.layout.nodes.get(id));
    const last = a.segs[a.segs.length - 1];
    if (last && pts.length) {
      const st = this._evalAgent(a, Math.max(t, last.t0));
      if (Math.hypot(st.x - pts[0].x, st.z - pts[0].z) > EPS) pts.unshift({ x: st.x, z: st.z });
    }
    this._push(a, { kind: 'walk', t0: t, mps: speedCm / 100, poly: polyFromPts(pts) });
  }

  _hold(a, t, pos) {
    const seg = { kind: 'hold', t0: t, x: pos.x, z: pos.z, fx: pos.fx, fz: pos.fz, mps: a.speed / 100 };
    this._push(a, seg);
    seg.D = seg.start ? Math.hypot(seg.x - seg.start.x, seg.z - seg.start.z) : 0;
  }

  _ring(a, t, ring) {
    const last = a.rings[a.rings.length - 1];
    if (!last || last.ring !== ring) a.rings.push({ t0: t, ring });
  }

  _reslot(sf, zone, t) {
    const list = this._zones(sf)[zone];
    for (let i = 0; i < list.length; i++) {
      const a = this.agents.get(list[i]);
      if (!a) continue;
      if (a.zone !== zone || a.slot !== i) {
        a.zone = zone; a.slot = i;
        const p = this._slotPos(sf, zone, i);
        if (p) this._hold(a, t, p);
      }
    }
  }

  _leaveZone(a, t) {
    if (!a.zone) return;
    const list = this._zones(a.zoneSf)[a.zone];
    const i = list.indexOf(a.id);
    const zone = a.zone, sf = a.zoneSf;
    if (i >= 0) list.splice(i, 1);
    a.zone = null; a.slot = -1; a.zoneSf = 0;
    this._reslot(sf, zone, t);
  }

  _joinZone(a, sf, zone, t) {
    this._leaveZone(a, t);
    this._zones(sf)[zone].push(a.id);
    a.zoneSf = sf; a.zone = null; a.slot = -1;
    this._reslot(sf, zone, t);
  }

  /** Nap 1 frame 'd' (cung doi tuong voi reducer.applyFrame). */
  onFrame(f) {
    this.maxTick = f.tick;
    for (const e of f.ev) this._event(f.tick, e);
  }

  _event(tick, e) {
    const code = e[0], t = tick * 60 + e[1], id = e[2];
    const args = e.slice(3);
    let path = null;
    if (args.length > 0 && Array.isArray(args[args.length - 1])) path = args.pop();
    let a = this.agents.get(id);
    switch (code) {
      case 1: {
        a = { id, app: args[0], persona: args[1], speed: args[2], segs: [], rings: [{ t0: t, ring: 'none' }], endT: Infinity, zone: null, slot: -1, zoneSf: 0, sf: 0, emotion: -1, joinT: null, prepT: null, walkT: null };
        this.agents.set(id, a);
        this._walk(a, t, path || [], args[2]);
        break;
      }
      case 2:
        if (a) { this._leaveZone(a, t); a.speed = args[0]; this._walk(a, t, path || [], args[0]); }
        break;
      case 3: if (a) { if (args[1] === 1) a.sf = args[0]; } break;
      case 4: if (a) { a.sf = args[0]; if (a.joinT === null) a.joinT = t; this._ring(a, t, 'warn'); this._joinZone(a, args[0], 'q', t); } break;
      case 5: if (a) { this._ring(a, t, 'neg'); if (args[2] === 2) a.walkT = t; } break;                      // BalkedAtDoor{QueueTooLong}: tam giac "!" 1,5 s (Designer 5.2)
      case 6: if (a) { this._leaveZone(a, t); this._ring(a, t, 'neg'); a.walkT = t; } break;                   // BalkedInQueue
      case 19: if (a) { if (a.joinT === null) a.joinT = t; this._ring(a, t, 'warn'); this._joinZone(a, a.sf || args[0], 'w', t); } break;
      case 7: if (a) { this._ring(a, t, 'warn'); this._joinZone(a, args[0], 'p', t); } break;
      case 8: if (a) a.prepT = t; break;                                                                        // PrepStarted: dong ho kien nhan dung => het leo thang warn -> neg
      case 10: if (a) this._ring(a, t, 'pos'); break;
      case 11: if (a) { this._ring(a, t, 'blue'); this._joinZone(a, args[0], 'pay', t); } break;
      case 12: if (a) this._ring(a, t, 'pos'); break;
      case 14: if (a) { this._leaveZone(a, t); this._ring(a, t, 'neg'); a.walkT = t; } break;                  // AbandonedWaiting (sau PrepStarted)
      case 13: if (a) { this._leaveZone(a, t); this._ring(a, t, 'neg'); } break;
      case 15:
        if (a) {
          this._leaveZone(a, t);
          this._ring(a, t, 'pos');
          const shop = this.layout.shops.get(args[0]);
          if (shop) { const s = shop.seatPos(args[1]); this._hold(a, t, { x: s.x, z: s.z, fx: s.face, fz: 0 }); }
        }
        break;
      case 16:
        if (a) {
          this._leaveZone(a, t);
          const emo = args[1];
          a.emotion = emo;
          this._ring(a, t, emo >= 7000 ? 'pos' : emo >= 4000 ? 'warn' : 'neg'); // nguong hien thi: 04 Sec 20.8.2a
        }
        break;
      case 18: if (a) { this._leaveZone(a, t); a.endT = t; } break;
      default: break;
    }
  }

  /** Vi tri (m) tai thoi diem game-giay tuyet doi t; null neu chua sinh / da Despawned. */
  poseAt(id, t) {
    const a = this.agents.get(id);
    if (!a || a.segs.length === 0 || t < a.segs[0].t0 || t >= a.endT) return null;
    let i = a.segs.length - 1;
    while (i > 0 && a.segs[i].t0 > t) i--;
    return evalSeg(a.segs[i], t);
  }

  /** Mau vong cam xuc tai t: 'none' | 'warn' | 'neg' | 'pos' | 'blue'. */
  ringAt(id, t) {
    const a = this.agents.get(id);
    if (!a) return 'none';
    let r = 'none';
    for (const x of a.rings) { if (x.t0 <= t) r = x.ring; else break; }
    // "Dau vet" (Designer 5.2): vong dem khach dan --warn -> --neg khi cho lau. Ham THUAN cua (su kien, t): sau WAIT_NEG_SEC tu EnterConfirmed (JoinedQueue/WaitingSeat) ma chua PrepStarted.
    if (r === 'warn' && a.joinT !== null && t - a.joinT > WAIT_NEG_SEC && (a.prepT === null || t < a.prepT)) return 'neg';
    return r;
  }

  /** Dang trong cua so "bo ve" (tam giac "!" --neg hien WALKOUT_MARK_SEC game-giay, Designer 5.2 "1,5 s"): true neu 0 <= t - walkT < WALKOUT_MARK_SEC. */
  walkoutAt(id, t) {
    const a = this.agents.get(id);
    return !!a && a.walkT !== null && t >= a.walkT && t - a.walkT < WALKOUT_MARK_SEC;
  }

  /** Danh sach agent dang song tai t (da sinh, chua Despawned), sap theo id. */
  aliveAt(t) {
    const out = [];
    for (const a of this.agents.values()) if (a.segs.length && t >= a.segs[0].t0 && t < a.endT) out.push(a.id);
    return out.sort((x, y) => x - y);
  }
}
