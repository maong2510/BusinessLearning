// Su co (VS1.5, Designer 02 Sec 5.2; 04 Sec 20.7): LOP TRINH DIEN doc StreetViewReducer.incidents (state do Sim phat: IncidentStarted/Updated/Resolved) + dem so khach bo ve tu SU KIEN cong khai.
// Nguyen tac "pull" (Giang vien 02 Sec 30.2, Sec 20.7): luc xuat hien the CHI co TEN + BIEU TUONG + DONG HO DEM NGUOC (cung tron quanh ghim, tinh tu responseWindowTicks = durationTicks);
// SO TAC DONG (so khach da bo, tien mat) CHI hien khi nguoi choi CHAM the. Client KHONG tu suy su co (chi ve cai Sim phat), khong cong/tru tien (CMLoss la kenh owner, VS1.7).
// Ham thuan cua (state, t): khong dong ho may, khong ngau nhien.

export const INC_NAMES = Object.freeze({ 1: 'Hàng dài & khách bỏ về', 4: 'Đông đột xuất' });
export const BOTTLENECK_NAMES = Object.freeze(['', 'Quầy gọi món', 'Bếp', 'Thanh toán', 'Giao nhận']);
export const RESOLUTION_NAMES = Object.freeze(['', 'Bạn đã phản ứng', 'Hết thời hạn — không làm gì', 'Hết hiệu lực']);

export class IncidentView {
  constructor() {
    this.stats = new Map();      // incidentId -> {id, sf, walkouts, startTick}
    this.pending = [];           // telemetry cho app: {name:'incident.started'|'incident.resolved', ...} (kenh non-sim)
    this.lastResolved = null;    // {id, resolution, walkouts}
  }

  /** Nap 1 frame 'd' (SAU reducer.applyFrame hoac cung luc; chi doc su kien). */
  onFrame(f) {
    for (const e of f.ev) {
      const code = e[0];
      const args = e.slice(3);
      if (code === 20) {
        this.stats.set(args[0], { id: args[0], sf: args[3], walkouts: 0, startTick: f.tick });
        this.pending.push({ name: 'incident.started', incidentId: args[0], defCode: args[1], tick: f.tick });
      } else if (code === 22) {
        const s = this.stats.get(args[0]);
        this.lastResolved = { id: args[0], resolution: args[1], walkouts: s ? s.walkouts : 0 };
        this.pending.push({ name: 'incident.resolved', incidentId: args[0], resolution: args[1], tick: f.tick });
        this.stats.delete(args[0]);
      } else if (code === 6 || code === 14 || (code === 5 && args[2] === 2)) {
        for (const s of this.stats.values()) if (s.sf === args[0]) s.walkouts++;     // BalkedInQueue / AbandonedWaiting / BalkedAtDoor{QueueTooLong} cua quan co su co
      }
    }
  }

  /** Su co dang hoat dong tai game-giay trinh dien <paramref name="tSec"/>: ten, dem nguoc (tick con lai, kep >= 0), phan so (1 -> 0), so khach bo (CHI hien khi cham). */
  active(reducer, tSec) {
    const out = [];
    for (const i of reducer.incidents.values()) {
      const remaining = i.start + i.dur - tSec / 60;
      const st = this.stats.get(i.id);
      out.push({
        id: i.id, def: i.def, sf: i.sf, severity: i.sev, bottleneck: i.bn,
        name: INC_NAMES[i.def] || ('INC-' + i.def),
        remainingTicks: Math.max(0, remaining), frac: Math.max(0, Math.min(1, remaining / i.dur)), over: remaining <= 0,
        bottleneckName: BOTTLENECK_NAMES[i.bn] || '', walkouts: st ? st.walkouts : 0, startTick: i.start,
      });
    }
    return out.sort((a, b) => a.id - b.id);
  }

  drain() { const p = this.pending; this.pending = []; return p; }
}
