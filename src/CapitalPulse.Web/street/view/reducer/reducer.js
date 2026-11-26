// StreetViewReducer (JS) - ban tham chieu thu hai cua CapitalPulse.Presentation.Shared.Street.StreetViewReducer (C#).
// (state, frame) -> state THUAN tren khung Delta (04 Sec 20.8.5, 20.10). Nguon DUY NHAT cua trang thai canh o client.
// Rao chan #10: module nay KHONG import camera/, avatar/, input/ va khong biet ViewState. Khong dung Date, khong float, khong cong/tru tien.
// Tu kiem moi frame: seq lien tuc, sum khop state => ClientDesyncError (client phai Resync).

import { snapshotToCanonical } from './canon.js';

export class ClientDesyncError extends Error {}

/** Trang thai nhin duoc (Sec 20.8.3): khop AgentState cua Sim. */
export const VS = Object.freeze({ Walking: 1, AtDoor: 2, Queued: 3, Ordering: 4, WaitingSeat: 5, WaitingPrep: 6, Seated: 7, Paying: 8, Leaving: 9 });

export class StreetViewReducer {
  constructor() {
    this.tick = 0; this.day = 0; this.minute = 0; this.period = 0;
    this.lastSeq = 0; this.eventLogHash = '0000000000000000'; this.layoutHash = '';
    this.sum = { a: 0, b: 0, amb: 0, s: [] };
    this.periodPolicy = [];
    this.agents = new Map();   // agentId -> {id, app, persona, state, sf, ticket, speed, seat, t0, path}
    this.stores = new Map();   // storefrontId -> {id, open, staff, next, queue:[agentId]}
    this.incidents = new Map(); // [VS1.5] incidentId -> {id, def, sf, start (tick), dur (tick), sev, bn}  (INC-xx dang hoat dong; the "pull": ten + dem nguoc, khong so tac dong)
  }

  applyHello(h) {
    this.layoutHash = h.layoutHash; this.tick = h.tick; this.periodPolicy = h.periodPolicy;
  }

  static fromSnapshot(s) {
    const r = new StreetViewReducer();
    r.tick = s.tick; r.day = s.clk.d; r.minute = s.clk.m; r.period = s.clk.p; r.lastSeq = s.seq;
    r.eventLogHash = s.eventLogHash; r.layoutHash = s.layoutHash; r.sum = s.sum;
    for (const a of s.agents) {
      r.agents.set(a[0], {
        id: a[0], app: a[1], persona: a[2], state: a[3], sf: a[4], ticket: a[5], speed: a[6], seat: a[8],
        t0: a[7] ? a[7].t0 : 0, path: a[7] ? [...a[7].p] : [],
      });
    }
    for (const t of s.storefronts) r.stores.set(t[0], { id: t[0], open: t[1], staff: t[2], next: t[3], queue: [...t[4]] });
    for (const i of (s.incidents || [])) r.incidents.set(i[0], { id: i[0], def: i[1], sf: i[2], start: i[3], dur: i[4], sev: i[5], bn: i[6] });
    return r;
  }

  /** Ap 1 frame 'd'. Nem ClientDesyncError neu lo seq hoac sum lech state. Tra ve mang {code, sec, id, args, path, agent?} cho timeline. */
  applyFrame(f) {
    if (f.ev.length > 0) {
      if (f.seq.length !== 2) throw new ClientDesyncError('frame co su kien nhung khong co seq');
      if (f.seq[0] !== this.lastSeq + 1) throw new ClientDesyncError('lo seq: ky vong ' + (this.lastSeq + 1) + ', nhan ' + f.seq[0] + ' (BR-052)');
    }
    for (const e of f.ev) this._apply(f.tick, e);
    if (f.seq.length === 2) this.lastSeq = f.seq[1];
    this.tick = f.tick; this.day = f.clk.d; this.minute = f.clk.m; this.period = f.clk.p; this.eventLogHash = f.h; this.sum = f.sum;
    this._selfCheck();
  }

  _count(sf, state) {
    let c = 0;
    for (const a of this.agents.values()) if (a.sf === sf && a.state === state) c++;
    return c;
  }

  _selfCheck() {
    if (this.sum.a !== this.agents.size) throw new ClientDesyncError('sum.a=' + this.sum.a + ' != so agent reducer ' + this.agents.size);
    for (const st of this.sum.s) {
      const s = this.stores.get(st[0]);
      if (!s) throw new ClientDesyncError('sum co quan ' + st[0] + ' chua biet');
      if (st[1] !== s.queue.length) throw new ClientDesyncError('sum.orderQueueLen quan ' + st[0] + '=' + st[1] + ' lech reducer (' + s.queue.length + ')');
      if (st[2] !== this._count(st[0], VS.WaitingPrep) || st[4] !== this._count(st[0], VS.Seated)) throw new ClientDesyncError('sum.inPrep/seated quan ' + st[0] + ' lech reducer');
    }
  }

  _store(id) {
    let s = this.stores.get(id);
    if (!s) { s = { id, open: 0, staff: 0, next: -1, queue: [] }; this.stores.set(id, s); }
    return s;
  }

  _dequeue(a) {
    if (a.sf !== 0) {
      const s = this.stores.get(a.sf);
      if (s) { const i = s.queue.indexOf(a.id); if (i >= 0) s.queue.splice(i, 1); }
    }
  }

  static _set(a, state) { a.state = state; if (state !== VS.Seated) a.seat = 0; }

  _apply(tick, e) {
    const code = e[0], sec = e[1], id = e[2];
    const args = e.slice(3);
    let path = null;
    if (args.length > 0 && Array.isArray(args[args.length - 1])) path = args.pop();
    const a = this.agents.get(id);
    const set = StreetViewReducer._set;
    switch (code) {
      case 1: this.agents.set(id, { id, app: args[0], persona: args[1], state: VS.Walking, sf: 0, ticket: 0, speed: args[2], seat: 0, t0: tick * 60 + sec, path: path || [] }); break;
      case 2: if (a) { a.speed = args[0]; a.t0 = tick * 60 + sec; a.path = path || []; } break;
      case 3: if (a) { if (args[1] === 1) a.sf = args[0]; else set(a, VS.Leaving); } break;
      case 4: if (a) { set(a, VS.Queued); this._store(args[0]).queue.push(id); } break;
      case 5: if (a) set(a, VS.Leaving); break;
      case 6: if (a) { this._dequeue(a); set(a, VS.Leaving); } break;
      case 19: if (a) { this._dequeue(a); set(a, VS.WaitingSeat); } break;
      case 7: if (a) { this._dequeue(a); a.ticket = args[1]; set(a, VS.WaitingPrep); } break;
      case 11: if (a) set(a, VS.Paying); break;
      case 15: if (a) { set(a, VS.Seated); a.seat = args[1]; } break;
      case 13: case 14: case 16: if (a) set(a, VS.Leaving); break;
      case 18: if (a) { this._dequeue(a); this.agents.delete(id); } break;
      case 23: { const s = this._store(args[0]); s.open = args[1]; s.next = args[2]; break; }
      case 25: this._store(args[0]).staff = args[1]; break;
      // [VS1.5] su co: IncidentStarted [incidentId, defCode, scope, storefrontId, severity, durationTicks] (startTick = tick cua frame), IncidentUpdated [incidentId, bottleneck, severity], IncidentResolved [incidentId, resolution]
      case 20: this.incidents.set(args[0], { id: args[0], def: args[1], sf: args[3], start: tick, dur: args[5], sev: args[4], bn: 0 }); break;
      case 26: { const i = this.incidents.get(args[0]); if (i) { i.bn = args[1]; i.sev = args[2]; } break; }
      case 22: this.incidents.delete(args[0]); break;
      default: break; // PrepStarted/PrepCompleted/Served/PaymentCompleted/PeriodChanged: khong doi trang thai nhin duoc
    }
  }

  /** Snapshot chuan tac (doi tuong). Agent sap theo agentId, quan theo storefrontId. */
  toSnapshot() {
    const agents = [...this.agents.values()].sort((x, y) => x.id - y.id)
      .map((a) => [a.id, a.app, a.persona, a.state, a.sf, a.ticket, a.speed, { t0: a.t0, p: a.path }, a.seat]);
    const stores = [...this.stores.values()].sort((x, y) => x.id - y.id)
      .map((s) => [s.id, s.open, s.staff, s.next, [...s.queue], this._count(s.id, VS.WaitingPrep), this._count(s.id, VS.Seated)]);
    return {
      tick: this.tick, clk: { d: this.day, m: this.minute, p: this.period }, seq: this.lastSeq,
      eventLogHash: this.eventLogHash, layoutHash: this.layoutHash, agents, storefronts: stores,
      incidents: [...this.incidents.values()].sort((x, y) => x.id - y.id).map((i) => [i.id, i.def, i.sf, i.start, i.dur, i.sev, i.bn]),
      sum: this.sum,
    };
  }

  toCanonical() { return snapshotToCanonical(this.toSnapshot()); }
}

/** Doc noi dung *.events.jsonl -> {hello, frames[], end}. */
export function parseEventsJsonl(text) {
  const out = { hello: null, frames: [], end: null };
  for (const line of text.split('\n')) {
    if (!line.trim()) continue;
    const o = JSON.parse(line);
    if (o.k === 'hello') out.hello = o; else if (o.k === 'd') out.frames.push(o); else if (o.k === 'end') out.end = o;
  }
  return out;
}

/** Doc *.snapshots.jsonl -> [{tick, fnv, snapshot?}]. */
export function parseSnapshotsJsonl(text) {
  const out = [];
  for (const line of text.split('\n')) {
    if (line.trim()) out.push(JSON.parse(line));
  }
  return out;
}
