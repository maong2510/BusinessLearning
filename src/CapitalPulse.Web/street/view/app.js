// street.html - ung dung phat lai (replay) VS1.4: doc slice1.events.jsonl -> reducer + timeline -> scene; HUD; pause/1x/2x/4x; camera Tong quan.
// KHONG server, KHONG ghi nguoc: chi doc file replay. Gio/buoi lay tu clk (hud.js); duy nhat presentationClock cham dong ho may.
// Tham so URL:  ?replay=<url .events.jsonl> (mac dinh /golden/street/slice1.events.jsonl)  &perf=1 (khung do)  &t=<tick[.phan]> (nhay toi)  &paused=1  &speed=1|2|4

import { StreetViewReducer, parseEventsJsonl, ClientDesyncError } from './reducer/reducer.js';
import { Layout } from './geometry.js';
import { Timeline } from './timeline.js';
import { PresentationClock } from './presentationClock.js';
import { hudModel, hhmm } from './hud.js';
import { PERIOD_NAMES } from './light.js';
import { createStreetScene } from './scene.js';
import { IncidentView, RESOLUTION_NAMES } from './incidents.js';

const q = new URLSearchParams(location.search);
const $ = (id) => document.getElementById(id);

async function getText(url) {
  const r = await fetch(url, { cache: 'no-store' });
  if (!r.ok) throw new Error('GET ' + url + ' -> ' + r.status);
  return r.text();
}

function cssTokens() {
  const cs = getComputedStyle(document.body);
  const v = (n) => cs.getPropertyValue(n).trim();
  return { pos: v('--pos'), warn: v('--warn'), neg: v('--neg'), blue: v('--blue') };
}

export async function start(THREE) {
  const status = $('status');
  try {
    const replayUrl = q.get('replay') || '/golden/street/slice1.events.jsonl';
    const [evText, layoutText] = await Promise.all([getText(replayUrl), getText('/config/streets/sample.street.json')]);
    const events = parseEventsJsonl(evText);
    for (const a of document.querySelectorAll('.replays a')) if (replayUrl.endsWith('/' + a.dataset.r + '.events.jsonl')) a.setAttribute('aria-current', 'page');   // danh dau replay dang xem
    if (!events.hello || events.frames.length === 0) throw new Error('file replay khong co hello/frame');
    const layout = new Layout(JSON.parse(layoutText));

    const reducer = new StreetViewReducer();
    reducer.applyHello(events.hello);
    const timeline = new Timeline(layout);
    const tokens = cssTokens();
    const canvas = $('view');
    const sceneApi = createStreetScene(THREE, canvas, layout, tokens);

    // [BUG-021b] tham so URL xau KHONG duoc lam hong man hinh: so khong huu han => dung mac dinh; dist kep vao 18..63 m (Designer 2.1)
    const num = (key) => { const s = q.get(key); if (s === null || s.trim() === '') return null; const v = Number(s); return Number.isFinite(v) ? v : null; };
    const distQ = num('dist'); if (distQ !== null) sceneApi.cam.dist = Math.min(63, Math.max(18, distQ)); // dung cho anh chup
    const xQ = num('x'); if (xQ !== null) sceneApi.camTarget.x = xQ;
    const firstTick = events.frames[0].tick, lastTick = events.frames[events.frames.length - 1].tick;
    const clock = new PresentationClock();
    clock.maxGameSec = 60 * (lastTick + 1) - 0.001;
    const tQ = num('t');
    const t0 = tQ !== null ? Math.round(tQ * 60) : 60 * firstTick;
    clock.seek(Math.min(clock.maxGameSec, Math.max(60 * firstTick, t0)));
    const spQ = parseInt(q.get('speed') || '1', 10);
    clock.setSpeed(Number.isFinite(spQ) && spQ > 0 ? spQ : 1);
    clock.setPaused(q.get('paused') === '1');

    const telemetry = (window.__cpTelemetry = []);
    const emit = (name, props) => telemetry.push({ name, serverTick: reducer.tick, ...props }); // kenh non-sim, khong gui dau ca

    const incView = new IncidentView();
    let prevStaff = -1;
    let fed = 0;
    function feed(gameSec) {
      const wantTick = Math.floor(gameSec / 60);
      while (fed < events.frames.length && events.frames[fed].tick <= wantTick) {
        const f = events.frames[fed++];
        try { reducer.applyFrame(f); } catch (e) {
          if (e instanceof ClientDesyncError) { status.textContent = 'CLIENT DESYNC: ' + e.message; status.className = 'status error'; throw e; }
          throw e;
        }
        timeline.onFrame(f);
        incView.onFrame(f);
        for (const t of incView.drain()) emit(t.name, t);              // telemetry VS1 (04 Sec 20.13): incident.started / incident.resolved (non-sim)
        const st = reducer.stores.get(sceneApi.shop.id);
        if (st) { if (prevStaff > 0 && st.staff > 0 && st.staff !== prevStaff) emit('lever.changed', { lever: 'staff', from: prevStaff, to: st.staff }); prevStaff = st.staff; }
      }
    }

    // ---- su co: ghim tren bien quan + the "pull" (ten + dem nguoc; so tac dong CHI khi cham) ----
    const inc = { pin: $('incPin'), card: $('incCard'), name: $('incName'), count: $('incCount'), arc: $('incArc'), impact: $('incImpact'), walk: $('incWalk'), bn: $('incBn'), hint: $('incHint'), toast: $('incToast') };
    const ARC_LEN = 2 * Math.PI * 20;
    let impactOpen = false, openFor = 0, shownResolved = 0, autoTouched = false;   // &touch=1: mo phong 1 lan CHAM ghim (dung cho chup anh/kiem tu dong headless; nguoi choi that cham bang chuot/ngon tay)
    function toggleImpact() { impactOpen = !impactOpen; inc.card.setAttribute('aria-expanded', String(impactOpen)); }
    inc.pin.onclick = toggleImpact; inc.card.onclick = toggleImpact;
    for (const el of [inc.pin, inc.card]) el.addEventListener('keydown', (e) => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); toggleImpact(); } });
    function updateIncidentUi(list, w, h) {
      const first = list[0];
      inc.pin.hidden = inc.card.hidden = !first;
      if (!first) { openFor = 0; impactOpen = false; }
      else {
        if (openFor !== first.id) { openFor = first.id; impactOpen = false; inc.card.setAttribute('aria-expanded', 'false'); }
        if (q.get('touch') === '1' && !autoTouched) { autoTouched = true; inc.pin.click(); }
        inc.name.textContent = first.name;
        const mins = Math.ceil(first.remainingTicks);
        inc.count.textContent = first.over ? 'Hết thời hạn phản ứng — mặc định "không làm gì"' : 'Còn ' + mins + ' phút game để phản ứng';
        inc.arc.style.strokeDasharray = String(ARC_LEN.toFixed(1));
        inc.arc.style.strokeDashoffset = ((1 - first.frac) * ARC_LEN).toFixed(1);                 // cung dem nguoc giam dan (BR-053)
        inc.pin.classList.toggle('over', first.over); inc.pin.classList.toggle('severe', first.severity >= 3);
        inc.impact.hidden = !impactOpen; inc.hint.hidden = impactOpen;
        if (impactOpen) { inc.walk.textContent = String(first.walkouts); inc.bn.textContent = first.bottleneckName; }                   // CHI khi cham: so khach bo ve (cong khai) + tram nghen
        const p = sceneApi.project(sceneApi.incidentPinAnchor.x, sceneApi.incidentPinAnchor.y, sceneApi.incidentPinAnchor.z, w, h);
        inc.pin.style.transform = 'translate(' + p.x.toFixed(0) + 'px,' + p.y.toFixed(0) + 'px) translate(-50%,-100%)';
      }
      const r = incView.lastResolved;       // thong bao ngan sau khi ket thuc (khong co so)
      if (r && r.id !== shownResolved && !first) { shownResolved = r.id; inc.toast.textContent = 'Sự cố đã kết thúc — ' + (RESOLUTION_NAMES[r.resolution] || ''); inc.toast.hidden = false; inc.toast.dataset.tick = String(reducer.tick); }
      if (!inc.toast.hidden && reducer.tick - Number(inc.toast.dataset.tick || 0) > 12) inc.toast.hidden = true;
      if (first) inc.toast.hidden = true;
    }

    // HUD
    const els = { time: $('hudTime'), period: $('hudPeriod'), next: $('hudNext'), badge: $('shopBadge'), pauseLabel: $('pauseLabel'), bar: $('hudBarMark'), seg: document.querySelectorAll('#hudBar .seg') };
    const speedBtns = { 1: $('btn1x'), 2: $('btn2x'), 4: $('btn4x') };
    const pauseBtn = $('btnPause');
    function syncButtons() {
      for (const [k, b] of Object.entries(speedBtns)) b.setAttribute('aria-pressed', String(!clock.paused && clock.speed === +k));
      pauseBtn.setAttribute('aria-pressed', String(clock.paused));
      els.pauseLabel.hidden = !clock.paused;
    }
    function setSpeed(m) { clock.setPaused(false); clock.setSpeed(m); emit('speed.changed', { speed: m }); syncButtons(); }
    function togglePause() { clock.setPaused(!clock.paused); emit('speed.changed', { speed: clock.paused ? 0 : clock.speed }); syncButtons(); }
    speedBtns[1].onclick = () => setSpeed(1); speedBtns[2].onclick = () => setSpeed(2); speedBtns[4].onclick = () => setSpeed(4);
    pauseBtn.onclick = togglePause;
    $('btnRestart').onclick = () => location.reload();
    addEventListener('keydown', (e) => {
      if (e.code === 'Space') { e.preventDefault(); togglePause(); }
      else if (e.key === '1') setSpeed(1); else if (e.key === '2') setSpeed(2); else if (e.key === '4') setSpeed(4);
      else if (e.key === 'a' || e.key === 'A' || e.key === 'ArrowLeft') sceneApi.camTarget.x -= 3;
      else if (e.key === 'd' || e.key === 'D' || e.key === 'ArrowRight') sceneApi.camTarget.x += 3;
      else if (e.key === '+' || e.key === '=') sceneApi.cam.dist -= 4; else if (e.key === '-') sceneApi.cam.dist += 4;
    });
    canvas.addEventListener('wheel', (e) => { e.preventDefault(); sceneApi.cam.dist *= e.deltaY > 0 ? 1.1 : 1 / 1.1; }, { passive: false });
    let drag = null;
    canvas.addEventListener('pointerdown', (e) => { drag = { x: e.clientX, tx: sceneApi.camTarget.x }; canvas.setPointerCapture(e.pointerId); });
    canvas.addEventListener('pointermove', (e) => { if (drag) sceneApi.camTarget.x = drag.tx - (e.clientX - drag.x) * (sceneApi.cam.dist * 0.95 / canvas.clientWidth); });
    canvas.addEventListener('pointerup', () => { drag = null; });

    function resize() { sceneApi.resize(canvas.clientWidth, canvas.clientHeight); }
    addEventListener('resize', resize); resize();

    const reduced = matchMedia('(prefers-reduced-motion: reduce)').matches;
    const perfOn = q.get('perf') === '1';
    const perfEl = $('perf'); perfEl.hidden = !perfOn;
    const perf = (window.__cpPerf = { calls: 0, triangles: 0, fps: 0, jsMs: 0, frames: 0, intentDrawn: 0, ambientDrawn: 0, geometries: 0, textures: 0 });
    let fpsAcc = 0, fpsN = 0, ended = false;

    function frame() {
      const t = clock.update();
      const dt = clock.frameDtMs();
      const j0 = clock.nowMs(); // chi do hieu nang (khong phai gio game)
      feed(t);
      const incs = incView.active(reducer, t);
      const L = sceneApi.update(t, reducer, timeline, { reducedMotion: reduced, dtMs: dt, incidents: incs });
      sceneApi.render();
      updateIncidentUi(incs, canvas.clientWidth, canvas.clientHeight);
      const j1 = clock.nowMs();

      const h = hudModel(reducer, t, sceneApi.shop.id);
      els.time.textContent = h.time;
      els.period.textContent = h.periodName;
      els.next.textContent = h.next;
      document.body.dataset.period = String(h.period);
      const f = (((h.minuteReal - reducer.periodPolicy[0]) % 1440) + 1440) % 1440 / 1440; // thanh 24 gio bat dau tu dau buoi Sang (periodPolicy[0] = 05:00)
      els.bar.style.left = (f * 100).toFixed(2) + '%';
      els.seg.forEach((s, i) => s.classList.toggle('on', i === h.period));
      const proj = sceneApi.project(sceneApi.shopBadgeAnchor.x, sceneApi.shopBadgeAnchor.y, sceneApi.shopBadgeAnchor.z, canvas.clientWidth, canvas.clientHeight);
      els.badge.style.transform = 'translate(' + proj.x.toFixed(0) + 'px,' + proj.y.toFixed(0) + 'px) translate(0,-100%)';   // neo canh TRAI (huy hieu nam ben phai mat tien, khong che hang doi)
      els.badge.textContent = h.open ? 'Hàng chờ ' + h.queueLen + ' · làm ' + h.inPrep + ' · ngồi ' + h.seated : 'ĐÓNG CỬA';
      els.badge.classList.toggle('closed', !h.open);

      if (!ended && t >= clock.maxGameSec - 0.01) {
        ended = true; clock.setPaused(true); syncButtons();
        status.textContent = 'Hết replay (tick ' + lastTick + '). Bấm "Phát lại" để xem lại.'; status.className = 'status';
        emit('replay.ended', {});
      }
      if (!ended) status.textContent = 'Replay ' + (q.get('replay') || 'slice1') + ' · tick ' + reducer.tick + ' · ' + h.active + ' khách · ' + sceneApi.stats.intentDrawn + ' vẽ + ' + sceneApi.stats.ambientDrawn + ' nền';

      const info = sceneApi.renderer.info;
      perf.calls = info.render.calls; perf.triangles = info.render.triangles; perf.jsMs = j1 - j0; perf.frames++;
      perf.intentDrawn = sceneApi.stats.intentDrawn; perf.ambientDrawn = sceneApi.stats.ambientDrawn; perf.geometries = info.memory.geometries; perf.textures = info.memory.textures;
      fpsAcc += dt; fpsN++;
      if (fpsAcc >= 500) { perf.fps = (1000 * fpsN) / fpsAcc; fpsAcc = 0; fpsN = 0; }
      if (perfOn) perfEl.textContent = 'draw ' + perf.calls + ' | tri ' + perf.triangles + ' | ' + perf.fps.toFixed(0) + ' FPS | js ' + perf.jsMs.toFixed(2) + ' ms | ' + perf.intentDrawn + '+' + perf.ambientDrawn + ' khách | dist ' + sceneApi.cam.dist.toFixed(0) + ' m';
      window.__cpState = {
        tick: reducer.tick, gameSec: t, minute: h.minuteReal, time: h.time, period: h.periodName, light: { lamp: L.lamp, sunEl: L.sunEl }, lastSeq: reducer.lastSeq, eventLogHash: reducer.eventLogHash,
        queueLen: h.queueLen, staff: (reducer.stores.get(sceneApi.shop.id) || {}).staff || 0,
        incident: incs[0] ? { id: incs[0].id, name: incs[0].name, remainingTicks: incs[0].remainingTicks, over: incs[0].over, severity: incs[0].severity, impactOpen, walkouts: impactOpen ? incs[0].walkouts : null } : null,
        marks: sceneApi.stats.marksDrawn, hotspots: sceneApi.stats.hotspots,
      };
      requestAnimationFrame(frame);
    }
    syncButtons();
    window.__cpReady = true;
    requestAnimationFrame(frame);
    void PERIOD_NAMES; void hhmm;
  } catch (e) {
    status.textContent = 'LỖI: ' + (e && e.message ? e.message : e);
    status.className = 'status error';
    window.__cpError = String(e && e.stack ? e.stack : e);
    throw e;
  }
}
