// presentationClock.js - module DUY NHAT duoc cham dong ho may (04 Sec 20.10 muc 1, rao chan #7).
// Moi module khac (reducer, timeline, light, hud, scene) KHONG duoc dung Date / performance / Intl.DateTimeFormat; selftest quet ma nguon de kiem.
// Gio/buoi GAME chi lay tu `clk` cua frame; clock nay chi doi "thoi gian that cua nguoi xem" thanh "game-giay trinh dien" cho viec VE.

export const GAME_SEC_PER_REAL_SEC_1X = 6;   // 1 tick = 60 game-giay = 10 giay thuc (Live, DEC-118)

export class PresentationClock {
  /** @param now ham tra ms (mac dinh performance.now) - tiem vao de test. */
  constructor(now = () => performance.now()) {
    this._now = now;
    this.speed = 1;          // 1 | 2 | 4
    this.paused = true;
    this.maxGameSec = Infinity;
    this._game = 0;
    this._last = this._now();
    this.lastDtMs = 0;
  }

  /** Dat moc game-giay (vd luc nap replay). */
  seek(gameSec) { this._game = gameSec; this._last = this._now(); }

  setSpeed(mult) { this._advance(); this.speed = mult; }

  setPaused(p) { this._advance(); this.paused = p; }

  /** Goi moi khung hinh: tien thoi gian neu dang chay; tra game-giay trinh dien (da kep). */
  update() {
    this._advance();
    return this._game;
  }

  get gameSec() { return this._game; }

  _advance() {
    const t = this._now();
    const dt = Math.max(0, t - this._last);
    this._last = t;
    this.lastDtMs = dt;
    if (!this.paused) this._game = Math.min(this.maxGameSec, this._game + (dt / 1000) * GAME_SEC_PER_REAL_SEC_1X * this.speed);
  }

  /** Ms may (chi de DO HIEU NANG - khong dung de suy gio game). */
  nowMs() { return this._now(); }

  /** dt cua khung vua roi (ms) - dung cho animation hinh anh (chu ky buoc, nhap nhay). */
  frameDtMs() { return this.lastDtMs; }
}
