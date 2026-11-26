// Bo tu kiem JS (04 Sec 20.8.5, 20.13 VS1.4): chay trong trinh duyet (street-selftest.html) hoac Edge headless (--dump-dom). Khong can Node.
// Doc CUNG golden voi C#: /golden/street/slice1.events.jsonl + slice1.snapshots.jsonl, /config/streets/sample.street.json.

import { fnv1a64Hex, snapshotToCanonical } from '../view/reducer/canon.js';
import { StreetViewReducer, ClientDesyncError, parseEventsJsonl, parseSnapshotsJsonl } from '../view/reducer/reducer.js';
import { Layout, STRIDE_M } from '../view/geometry.js';
import { Timeline } from '../view/timeline.js';
import { KEYS, lightAt } from '../view/light.js';
import { hudModel, hhmm } from '../view/hud.js';
import { PresentationClock } from '../view/presentationClock.js';
import { ambientCount, ambientAt, AMBIENT_MAX } from '../view/ambient.js';
import { IncidentView, INC_NAMES } from '../view/incidents.js';
import { WAIT_NEG_SEC, WALKOUT_MARK_SEC } from '../view/timeline.js';

const tests = [];
const test = (name, fn) => tests.push({ name, fn });
const eq = (a, b, msg) => { if (a !== b) throw new Error((msg || 'khong bang') + ': ky vong ' + b + ', nhan ' + a); };
const ok = (c, msg) => { if (!c) throw new Error(msg || 'sai'); };

async function text(url) {
  const r = await fetch(url, { cache: 'no-store' });
  if (!r.ok) throw new Error('GET ' + url + ' -> ' + r.status);
  return (await r.text()).replace(/\r\n/g, '\n');
}

const data = {};
async function load() {
  data.events = parseEventsJsonl(await text('/golden/street/slice1.events.jsonl'));
  data.snaps = parseSnapshotsJsonl(await text('/golden/street/slice1.snapshots.jsonl'));
  data.layout = new Layout(JSON.parse(await text('/config/streets/sample.street.json')));
  // [VS1.5] replay INC-01 (khong lam gi) + bien the "goi them nhan vien": CUNG file golden voi C# (StreetInc01GoldenTests)
  data.inc = { events: parseEventsJsonl(await text('/golden/street/inc01.events.jsonl')), snaps: parseSnapshotsJsonl(await text('/golden/street/inc01.snapshots.jsonl')) };
  data.incStaff = { events: parseEventsJsonl(await text('/golden/street/inc01_staff.events.jsonl')), snaps: parseSnapshotsJsonl(await text('/golden/street/inc01_staff.snapshots.jsonl')) };
}

function freshFrom(d) {
  const r = new StreetViewReducer();
  r.applyHello(d.events.hello);
  return r;
}

function freshReducer() {
  const r = new StreetViewReducer();
  r.applyHello(data.events.hello);
  return r;
}

// ---------------- canon ----------------
test('FNV-1a 64: vector chuan (rong, "a", "foobar")', () => {
  eq(fnv1a64Hex(''), 'cbf29ce484222325');
  eq(fnv1a64Hex('a'), 'af63dc4c8601ec8c');
  eq(fnv1a64Hex('foobar'), '85944171f73967e8');
});

// ---------------- reducer == golden (P-SNAP, phia JS) ----------------
test('P-SNAP JS: moi tick hash canonical == golden snapshots.jsonl (so tick: ' + 'dong)', () => {
  const r = freshReducer();
  const snapByTick = new Map(data.snaps.map((s) => [s.tick, s]));
  eq(data.events.frames.length, data.snaps.length, 'so frame == so snapshot');
  let keyframes = 0;
  for (const f of data.events.frames) {
    r.applyFrame(f);
    const s = snapByTick.get(f.tick);
    ok(s, 'thieu snapshot tick ' + f.tick);
    const canon = r.toCanonical();
    eq(fnv1a64Hex(canon), s.fnv, 'fnv tick ' + f.tick);
    if (s.snapshot) { // keyframe: so SANH CHUOI chuan tac day du
      eq(canon, snapshotToCanonical(s.snapshot), 'canonical keyframe tick ' + f.tick);
      keyframes++;
    }
  }
  ok(keyframes >= 4, 'it nhat 4 keyframe, co ' + keyframes);
  eq(r.eventLogHash, data.events.end.eventLogHash, 'eventLogHash cuoi == end.eventLogHash');
});

test('P-SNAP JS: Fold(keyframe, deltas) == snapshot tick cuoi, tu moi keyframe', () => {
  const keyframes = data.snaps.filter((s) => s.snapshot);
  const last = data.snaps[data.snaps.length - 1];
  for (const kf of keyframes) {
    const r = StreetViewReducer.fromSnapshot(kf.snapshot);
    for (const f of data.events.frames) if (f.tick > kf.tick) r.applyFrame(f);
    eq(fnv1a64Hex(r.toCanonical()), last.fnv, 'fold tu keyframe ' + kf.tick);
  }
});

// ---------------- [VS1.5] su co INC-01: reducer JS == golden C# (P-SNAP, gom incidents[]) ----------------
for (const [label, key] of [['khong lam gi', 'inc'], ['goi them nhan vien', 'incStaff']]) {
  test('P-SNAP JS INC-01 (' + label + '): moi tick hash canonical == golden; keyframe so chuoi day du (gom incidents[])', () => {
    const d = data[key];
    const r = freshFrom(d);
    const snapByTick = new Map(d.snaps.map((s) => [s.tick, s]));
    eq(d.events.frames.length, d.snaps.length, 'so frame == so snapshot');
    eq(d.events.hello.rulesetVersion, 'vs1.6-s');   // [VS1.6] STS5 (gia khoa): su kien khong doi, chi end.stateHash
    let withInc = 0, keyframes = 0;
    for (const f of d.events.frames) {
      r.applyFrame(f);
      const s = snapByTick.get(f.tick);
      const canon = r.toCanonical();
      eq(fnv1a64Hex(canon), s.fnv, 'fnv tick ' + f.tick);
      if (r.incidents.size > 0) withInc++;
      if (s.snapshot) { eq(canon, snapshotToCanonical(s.snapshot), 'canonical keyframe tick ' + f.tick); keyframes++; }
    }
    ok(withInc >= 15, 'co su co hien o >= 15 tick: ' + withInc);
    ok(keyframes >= 4);
    eq(r.eventLogHash, d.events.end.eventLogHash, 'eventLogHash cuoi');
    eq(r.incidents.size, 0, 'het replay khong treo su co');
  });

  test('P-SNAP JS INC-01 (' + label + '): Fold(keyframe co su co, deltas) == snapshot tick cuoi', () => {
    const d = data[key];
    const last = d.snaps[d.snaps.length - 1];
    const withInc = d.snaps.filter((s) => s.snapshot && s.snapshot.incidents.length > 0);
    ok(withInc.length >= 1, 'it nhat 1 keyframe dang co su co');
    for (const kf of d.snaps.filter((s) => s.snapshot)) {
      const r = StreetViewReducer.fromSnapshot(kf.snapshot);
      for (const f of d.events.frames) if (f.tick > kf.tick) r.applyFrame(f);
      eq(fnv1a64Hex(r.toCanonical()), last.fnv, 'fold tu keyframe ' + kf.tick);
    }
  });
}

test('Su co: the "pull" - dem nguoc 30 -> 0 tu snapshot; tu tick khoi dong; so khach bo CHI tinh tu su kien cong khai', () => {
  const r = freshFrom(data.inc);
  const v = new IncidentView();
  let startTick = -1, maxRemain = -1, minRemain = 1e9, walkouts = 0, bottleneck = 0;
  for (const f of data.inc.events.frames) {
    r.applyFrame(f); v.onFrame(f);
    for (const e of f.ev) if (e[0] === 20) { startTick = f.tick; eq(e[2], 0, 'agentId = 0'); }
    const list = v.active(r, f.tick * 60);
    if (list.length) {
      const a = list[0];
      eq(a.name, INC_NAMES[1]);
      maxRemain = Math.max(maxRemain, a.remainingTicks); minRemain = Math.min(minRemain, a.remainingTicks);
      walkouts = a.walkouts; bottleneck = a.bottleneck;
      ok(a.frac >= 0 && a.frac <= 1);
    }
  }
  ok(startTick > 0, 'co IncidentStarted');
  eq(maxRemain, 30, 'bat dau dem nguoc o 30 tick (responseWindowTicks, Eco 18.8.1)');
  eq(minRemain, 0, 'dem nguoc ve 0 khi het cua so (mac dinh "khong lam gi")');
  ok(walkouts >= 5, 'dem khach bo tu su kien: ' + walkouts);
  eq(bottleneck, 1, 'Combined: diem nghen = Quay goi');
  const tele = v.drain().map((x) => x.name);
  ok(tele.includes('incident.started') && tele.includes('incident.resolved'), 'telemetry incident.started/resolved');
});

test('Su co: replay "goi them nhan vien" - staff 1 -> 2 dung tick 959 (start+6), ket thuc tick 969 (k+10, Eco 18.10.3), su co ket thuc Player (1); khong lam gi => Auto (2)', () => {
  const resOf = (d) => { const r = []; for (const f of d.events.frames) for (const e of f.ev) if (e[0] === 22) r.push({ tick: f.tick, resolution: e[4] }); return r; };
  eq(resOf(data.inc)[0].resolution, 2, 'khong lam gi => Auto');
  eq(resOf(data.incStaff)[0].resolution, 1, 'goi nhan vien => Player');
  const hire = data.incStaff.events.frames.flatMap((f) => f.ev.map((e) => [f.tick, e])).filter(([, e]) => e[0] === 25 && e[4] === 2);
  eq(hire.length, 1); eq(hire[0][0], 959);
  eq(resOf(data.incStaff)[0].tick, 969, 'ket thuc o k + 10');
  eq(resOf(data.inc)[0].tick, 1003, 'khong lam gi: ket thuc khi 10 phut khong con ai bo ve (R12)');
});

test('Timeline: dau vet INC-01 - vong --warn leo --neg sau ' + WAIT_NEG_SEC + ' s cho truoc PrepStarted; tam giac "!" ' + WALKOUT_MARK_SEC + ' game-giay khi bo ve', () => {
  const r = freshFrom(data.inc); const tl = new Timeline(data.layout);
  for (const f of data.inc.events.frames) { r.applyFrame(f); tl.onFrame(f); }
  let escalated = 0, marked = 0, inOrder = 0;
  for (const a of tl.agents.values()) {
    if (a.joinT !== null && a.prepT !== null) {
      // truoc PrepStarted ma cho > WAIT_NEG_SEC => neg ; sau PrepStarted khong con leo thang
      const t = a.joinT + WAIT_NEG_SEC + 1;
      if (t < a.prepT) { eq(tl.ringAt(a.id, t), 'neg', 'cho lau truoc PrepStarted'); escalated++; }
      if (a.prepT + 1 < a.endT) ok(tl.ringAt(a.id, a.prepT + 1) !== 'neg', 'sau PrepStarted khong con neg do cho');
      inOrder++;
    }
    if (a.walkT !== null) {
      ok(tl.walkoutAt(a.id, a.walkT) && tl.walkoutAt(a.id, a.walkT + WALKOUT_MARK_SEC - 0.5) && !tl.walkoutAt(a.id, a.walkT + WALKOUT_MARK_SEC) && !tl.walkoutAt(a.id, a.walkT - 1), 'cua so tam giac "!"');
      marked++;
    }
  }
  ok(escalated >= 3, 'co khach cho lau truoc PrepStarted: ' + escalated);
  ok(marked >= 8, 'co khach bo ve duoc danh dau: ' + marked);
  ok(inOrder >= 8);
});

test('Tu kiem: lo seq / sum lech => ClientDesyncError', () => {
  const frames = data.events.frames;
  const i = frames.findIndex((f) => f.ev.length > 0 && f.tick > 962);
  let r = freshReducer();
  for (let k = 0; k < i; k++) r.applyFrame(frames[k]);
  const bad = JSON.parse(JSON.stringify(frames[i]));
  bad.seq = [bad.seq[0] + 1, bad.seq[1] + 1];
  let threw = false;
  try { r.applyFrame(bad); } catch (e) { threw = e instanceof ClientDesyncError; }
  ok(threw, 'lo seq phai nem ClientDesyncError');

  r = freshReducer();
  for (let k = 0; k < i; k++) r.applyFrame(frames[k]);
  const bad2 = JSON.parse(JSON.stringify(frames[i]));
  bad2.sum.a += 1;
  threw = false;
  try { r.applyFrame(bad2); } catch (e) { threw = e instanceof ClientDesyncError; }
  ok(threw, 'sum lech phai nem ClientDesyncError');
});

// ---------------- layout / hinh hoc ----------------
test('Layout: toa do nut lay tu sample.street.json; cua so 70..130 m; cua quan 97.5 m', () => {
  const L = data.layout;
  eq(L.windowX0, 70); eq(L.windowX1, 130);
  const door = L.nodePoint(3);
  eq(door.x, 97.5); eq(door.z, -1.5);
  const shop = L.shops.get(1);
  eq(shop.doorX, 97.5);
  ok(shop.doorX - 2.5 >= 95 && shop.doorX + 2.5 <= 100, 'quan A6 nam trong lo 95..100 m');
  eq(L.nodePoint(0).x, 0); eq(L.nodePoint(5).x, 200);
});

test('Ghe/hang doi: 24 ghe khac nhau, o hang doi nam trong quan', () => {
  const shop = data.layout.shops.get(1);
  const seen = new Set();
  for (let s = 1; s <= 24; s++) { const p = shop.seatPos(s); seen.add(p.x.toFixed(3) + ',' + p.z.toFixed(3)); }
  eq(seen.size, 24, 'vi tri ghe khac nhau');
  for (let k = 0; k < 7; k++) { const p = shop.queueSlot(k); ok(p.z < shop.doorZ && p.z > shop.doorZ - 12, 'o hang ' + k + ' trong quan'); }
});

// ---------------- timeline ----------------
function buildTimeline() {
  const r = freshReducer();
  const tl = new Timeline(data.layout);
  for (const f of data.events.frames) { r.applyFrame(f); tl.onFrame(f); }
  return { r, tl };
}

test('Timeline: lien tuc - khong khung nao dich chuyen > 1 buoc chan (0,7 m) o 60 FPS, toc do toi da 4x', () => {
  const { tl } = buildTimeline();
  const t0 = 960 * 60, t1 = (data.events.frames[data.events.frames.length - 1].tick + 1) * 60;
  const dt = (6 * 4) / 60; // game-giay moi khung hinh: 4x, 60 FPS
  let maxStep = 0, samples = 0, worst = '';
  for (const id of tl.agents.keys()) {
    let prev = null;
    for (let t = t0; t < t1; t += dt) {
      const p = tl.poseAt(id, t);
      if (!p) { prev = null; continue; }
      ok(Number.isFinite(p.x) && Number.isFinite(p.z), 'toa do hop le agent ' + id);
      if (prev) {
        const d = Math.hypot(p.x - prev.x, p.z - prev.z);
        if (d > maxStep) { maxStep = d; worst = 'agent ' + id + ' t=' + t.toFixed(1); }
        samples++;
      }
      prev = p;
    }
  }
  ok(samples > 1000, 'du mau: ' + samples);
  ok(maxStep <= STRIDE_M, 'buoc lon nhat ' + maxStep.toFixed(3) + ' m > ' + STRIDE_M + ' m (' + worst + ')');
});

test('Timeline: dung dong thoi gian that - sinh o dau duong, toi cua dung giay ArriveDoor, hang doi dung o', () => {
  const { r, tl } = buildTimeline();
  const first = data.events.frames.flatMap((f) => f.ev.map((e) => [f.tick, e])).find(([, e]) => e[0] === 1);
  const [tick, e] = first;
  const id = e[2], t0 = tick * 60 + e[1];
  const p0 = tl.poseAt(id, t0);
  eq(p0.x, 0, 'sinh o nut dau (x = 0)');
  const poly = data.layout.polyline(e[e.length - 1]);
  const arrive = t0 + poly.len / (e[5] / 100);
  const pa = tl.poseAt(id, arrive);
  ok(Math.abs(pa.x - 97.5) < 1e-6 && Math.abs(pa.z + 1.5) < 1e-6, 'toi cua dung giay: ' + pa.x + ',' + pa.z);
  eq(tl.poseAt(id, t0 - 1), null, 'truoc khi sinh khong ve');
  // Khi da di bo toi o, moi nguoi o dung o theo chi so trong mang
  let checked = 0;
  const shop = data.layout.shops.get(1);
  const r2 = freshReducer(); const tl2 = new Timeline(data.layout);
  for (const f of data.events.frames) {
    r2.applyFrame(f); tl2.onFrame(f);
    const q = r2.stores.get(1).queue;
    const t = f.tick * 60 + 59;
    q.forEach((aid, i) => {
      const a = tl2.agents.get(aid);
      const last = a.segs[a.segs.length - 1];
      if (last.kind === 'hold' && t >= last.t0 + last.D / last.mps) {
        const p = tl2.poseAt(aid, t), s = shop.queueSlot(i);
        ok(Math.abs(p.x - s.x) < 1e-6 && Math.abs(p.z - s.z) < 1e-6, 'agent ' + aid + ' o dung o hang ' + i);
        checked++;
      }
    });
  }
  ok(checked > 0, 'kiem duoc it nhat 1 vi tri hang doi');
  void r; void tl;
});

test('Timeline: khach Despawned bien mat; vong cam xuc dung mau (4 token)', () => {
  const { tl } = buildTimeline();
  let despawned = 0, rings = new Set();
  for (const a of tl.agents.values()) {
    if (Number.isFinite(a.endT)) { despawned++; eq(tl.poseAt(a.id, a.endT), null); }
    for (const x of a.rings) rings.add(x.ring);
  }
  ok(despawned >= 5, 'co khach Despawned: ' + despawned);
  for (const x of rings) ok(['none', 'warn', 'neg', 'pos', 'blue'].includes(x), 'vong hop le: ' + x);
  ok(rings.has('blue') && rings.has('warn') && rings.has('pos'), 'co vong xanh duong (tra tien), vang (cho), xanh la (hai long): ' + [...rings]);
});

// ---------------- anh sang ----------------
test('Anh sang: 11 khoa; tai moi khoa tra dung gia tri khoa', () => {
  eq(KEYS.length, 11);
  for (const k of KEYS) {
    const l = lightAt(k.minute);
    ok(Math.abs(l.dirIntensity - k.di) < 1e-9 && Math.abs(l.hemiIntensity - k.hi) < 1e-9, 'cuong do khoa ' + k.id);
    ok(Math.abs(l.skyTop[0] - k.top[0]) < 0.5 && Math.abs(l.fog[2] - k.fog[2]) < 0.5, 'mau khoa ' + k.id);
  }
  ok(Math.abs(lightAt(720).sunEl - 82) < 1e-9, 'K4 12:00 = 82 do');
});

test('Anh sang: lien tuc moi phut (ke ca 18:00 doi nhan buoc va qua nua dem); kep 0..1.2; hor/top khong nhay', () => {
  let maxJump = 0, where = '';
  let prev = lightAt(0);
  for (let m = 0.25; m <= 1440; m += 0.25) {
    const l = lightAt(m);
    const d = Math.max(Math.abs(l.dirIntensity - prev.dirIntensity) * 255, Math.abs(l.skyTop[0] - prev.skyTop[0]), Math.abs(l.skyHorizon[1] - prev.skyHorizon[1]), Math.abs(l.fog[2] - prev.fog[2]), Math.abs(l.lamp - prev.lamp) * 255);
    if (d > maxJump) { maxJump = d; where = 'm=' + m; }
    ok(l.dirIntensity >= 0 && l.dirIntensity <= 1.2, 'cuong do trong khoang');
    prev = l;
  }
  ok(maxJump < 6, 'nhay mau/cuong do toi da ' + maxJump.toFixed(2) + '/255 moi 15 giay game (' + where + ')');
  // 18:00: ranh Chieu/Toi khong gay gian doan
  const a = lightAt(1079.99), b = lightAt(1080.01);
  ok(Math.abs(a.dirIntensity - b.dirIntensity) < 1e-3 && Math.abs(a.skyTop[0] - b.skyTop[0]) < 0.1, 'khong nhay luc 18:00');
  const w1 = lightAt(1439.99), w2 = lightAt(0.01);
  ok(Math.abs(w1.skyTop[0] - w2.skyTop[0]) < 0.1, 'khong nhay qua nua dem');
});

test('Anh sang: den duong tat ban ngay, bat ban dem; bong chi ban ngay', () => {
  eq(lightAt(720).lamp, 0); eq(lightAt(1200).lamp, 1); eq(lightAt(60).lamp, 1);
  ok(lightAt(720).shadows === true && lightAt(1200).shadows === false);
  ok(lightAt(1065 + 22).lamp > 0 && lightAt(1065 + 22).lamp < 1, 'den bat dan 17:30-18:30');
});

// ---------------- gio game / rao chan #7 ----------------
test('Rao chan #7: ghi de Date +9 gio => HUD/anh sang khong doi', () => {
  const r = freshReducer();
  for (const f of data.events.frames.slice(0, 60)) r.applyFrame(f);
  const before = JSON.stringify([hudModel(r, 60 * r.tick + 30, 1), lightAt(r.minute + 0.5)]);
  const RealDate = Date;
  const shifted = class extends RealDate {
    constructor(...a) { if (a.length === 0) super(RealDate.now() + 9 * 3600 * 1000); else super(...a); }
    static now() { return RealDate.now() + 9 * 3600 * 1000; }
  };
  globalThis.Date = shifted;
  let after;
  try { after = JSON.stringify([hudModel(r, 60 * r.tick + 30, 1), lightAt(r.minute + 0.5)]); } finally { globalThis.Date = RealDate; }
  eq(after, before);
  const m = hudModel(r, 60 * r.tick, 1);
  eq(m.time, hhmm(r.tick % 1440));
});

test('Rao chan #7/#10: chi presentationClock.js cham dong ho may; reducer khong import camera/avatar/input', async () => {
  const files = ['reducer/canon.js', 'reducer/reducer.js', 'geometry.js', 'timeline.js', 'light.js', 'hud.js', 'ambient.js', 'incidents.js', 'scene.js', 'app.js'];
  for (const f of files) {
    let src;
    try { src = await text('/street/view/' + f); } catch { if (f === 'scene.js' || f === 'app.js') continue; throw new Error('khong doc duoc ' + f); }
    const code = src.replace(/\/\*[\s\S]*?\*\//g, '').replace(/^\s*\/\/.*$/gm, '').replace(/([^:])\/\/.*$/gm, '$1');
    ok(!/\bDate\b/.test(code), f + ' khong duoc dung Date');
    ok(!/performance\s*\./.test(code), f + ' khong duoc dung performance.*');
    ok(!/Intl\./.test(code), f + ' khong duoc dung Intl.*');
    ok(!/\bsetInterval\b|\bsetTimeout\b/.test(code), f + ' khong dung timer may');
    if (f.startsWith('reducer/')) ok(!/camera|avatar|input|ViewState/i.test(code.replace(/^import .*$/gm, (m) => m)), f + ' khong duoc biet camera/avatar/input/ViewState');
  }
});

test('Dong ho trinh dien: 1x = 6 game-giay/giay; pause dong bang; 4x; kep maxGameSec', () => {
  let now = 0;
  const c = new PresentationClock(() => now);
  c.seek(1000); c.setPaused(false); c.speed = 1;
  now = 1000; eq(Math.round(c.update()), 1006);
  c.setSpeed(4); now = 2000; eq(Math.round(c.update()), 1006 + 24);
  c.setPaused(true); now = 5000; eq(Math.round(c.update()), 1030);
  c.setPaused(false); c.maxGameSec = 1040; now = 9000; eq(c.update(), 1040);
});

// ---------------- HUD / khach nen ----------------
test('HUD: gio + buoi + gio mo ke tiep tu clk/storefront; so hang lay tu sum', () => {
  const r = freshReducer();
  for (const f of data.events.frames) {
    r.applyFrame(f);
    const h = hudModel(r, 60 * f.tick, 1);
    eq(h.periodName, ['SÁNG', 'TRƯA', 'CHIỀU', 'TỐI'][f.clk.p]);
    eq(h.queueLen, f.sum.s[0][1]);
  }
  const h = hudModel(r, 60 * r.tick, 1);
  eq(h.next, 'Đóng cửa: 22:00');
  eq(hhmm(1320), '22:00');
});

test('Khach nen: dem theo ambientMilli (tran 20), ham thuan, nam trong khoang x, khong co agentId', () => {
  eq(ambientCount(0), 0); eq(ambientCount(1000), AMBIENT_MAX); eq(ambientCount(950), 19);
  const a = ambientAt(19, 1234.5, 70, 130), b = ambientAt(19, 1234.5, 70, 130);
  eq(JSON.stringify(a), JSON.stringify(b));
  for (const p of a) ok(p.x >= 70 && p.x <= 130, 'trong cua so');
  const r = freshReducer();
  for (const f of data.events.frames) r.applyFrame(f);
  ok(![...r.agents.keys()].some((k) => typeof k !== 'number'), 'reducer chi co agent intent');
});

// ---------------- 4 token mau (O-7) ----------------
test('styles.css: 4 token mau cho street.html (O-7) dung gia tri Art Bible', () => {
  const cs = getComputedStyle(document.body);
  const v = (n) => cs.getPropertyValue(n).trim().toLowerCase();
  eq(v('--pos'), '#3dd68c'); eq(v('--warn'), '#d4a24c'); eq(v('--neg'), '#ff6b6b'); eq(v('--blue'), '#4c9fd4');
});

export async function runAll(out) {
  const results = [];
  try { await load(); } catch (e) { results.push({ name: 'nap du lieu', ok: false, msg: String(e) }); }
  if (results.length === 0) {
    for (const t of tests) {
      try { await t.fn(); results.push({ name: t.name, ok: true }); } catch (e) { results.push({ name: t.name, ok: false, msg: e && e.message ? e.message : String(e) }); }
    }
  }
  const failed = results.filter((r) => !r.ok).length;
  const lines = results.map((r) => (r.ok ? 'PASS ' : 'FAIL ') + r.name + (r.ok ? '' : '  <-- ' + r.msg));
  lines.push('');
  lines.push((failed === 0 ? 'SELFTEST PASS ' : 'SELFTEST FAIL ') + (results.length - failed) + '/' + results.length);
  out.textContent = lines.join('\n');
  document.body.dataset.result = failed === 0 ? 'PASS' : 'FAIL';
  document.title = (failed === 0 ? 'PASS ' : 'FAIL ') + (results.length - failed) + '/' + results.length;
  return results;
}
