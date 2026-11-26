// HUD (Designer 02 Sec 8A.8): gio game + ten buoi + gio mo cua ke tiep. HAM THUAN cua trang thai reducer (clk, storefront) - KHONG dem model 3D (rao chan #4),
// KHONG dung Date/Intl (rao chan #7). Gio/buoi lay tu clk do Sim phat; so le trong tick chi de kim chay muot.

import { PERIOD_NAMES } from './light.js';

const pad2 = (n) => (n < 10 ? '0' + n : '' + n);

/** Phut-trong-ngay (so nguyen, co the >= 1440) -> "HH:MM". */
export function hhmm(minute) {
  const m = ((Math.floor(minute) % 1440) + 1440) % 1440;
  return pad2(Math.floor(m / 60)) + ':' + pad2(m % 60);
}

/**
 * Mo hinh HUD tai game-giay trinh dien `gameSec` (tuyet doi = 60*tick + giay).
 * `r` = StreetViewReducer da ap frame cua tick hien tai; `storeId` = quan dang chon.
 * minuteReal = clk.m + phan le trong tick (chi de ve kim/anh sang muot; nhan HH:MM lay phan nguyen cua clk).
 */
export function hudModel(r, gameSec, storeId) {
  const frac = Math.min(0.999, Math.max(0, (gameSec - 60 * r.tick) / 60));
  const minuteReal = r.minute + frac;
  const st = r.stores.get(storeId);
  let next = '';
  if (st) {
    const when = st.next >= 0 ? hhmm(st.next % 1440) : '';
    if (st.open === 1) next = when ? 'Đóng cửa: ' + when : 'Đang mở';
    else next = when ? 'Quán mở lại lúc: ' + when : 'Quán đóng';
  }
  const sum = r.sum.s.find((x) => x[0] === storeId);
  return {
    time: hhmm(r.minute),
    minuteReal,
    day: r.day,
    period: r.period,
    periodName: PERIOD_NAMES[r.period] ?? '?',
    next,
    open: st ? st.open === 1 : false,
    queueLen: sum ? sum[1] : 0,   // lay tu sum (BR-047), khong dem model
    inPrep: sum ? sum[2] : 0,
    seated: sum ? sum[4] : 0,
    active: r.sum.a,
    ambientMilli: r.sum.amb,
  };
}
