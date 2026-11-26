// Canonical JSON + FNV-1a 64 cho Street (04 Sec 20.8.5). PHAI khop tung byte voi C#:
// StreetSnapshot.ToCanonicalJson va Fnv1a64 (file nay va C# la hai ben cua golden dung chung).
// So nguyen thuan, KHONG float, KHONG doc dong ho may.

const FNV_OFFSET = 0xcbf29ce484222325n;
const FNV_PRIME = 0x100000001b3n;
const MASK64 = (1n << 64n) - 1n;

/** FNV-1a 64 tren UTF-8 cua chuoi, tra hex 16 ky tu thuong. */
export function fnv1a64Hex(text) {
  const bytes = new TextEncoder().encode(text);
  let h = FNV_OFFSET;
  for (let i = 0; i < bytes.length; i++) {
    h ^= BigInt(bytes[i]);
    h = (h * FNV_PRIME) & MASK64;
  }
  return h.toString(16).padStart(16, '0');
}

const n = (x) => String(x);

export function sumToJson(sum) {
  const s = sum.s.map((r) => '[' + r.map(n).join(',') + ']').join(',');
  return '{"a":' + n(sum.a) + ',"b":' + n(sum.b) + ',"amb":' + n(sum.amb) + ',"s":[' + s + ']}';
}

/** Snapshot (doi tuong cung dang voi JSON chuan tac) -> chuoi chuan tac. */
export function snapshotToCanonical(s) {
  const agents = s.agents.map((a) => {
    const w = a[7] === null ? 'null' : '{"t0":' + n(a[7].t0) + ',"p":[' + a[7].p.map(n).join(',') + ']}';
    return '[' + [n(a[0]), n(a[1]), n(a[2]), n(a[3]), n(a[4]), n(a[5]), n(a[6]), w, n(a[8])].join(',') + ']';
  }).join(',');
  const stores = s.storefronts.map((t) =>
    '[' + [n(t[0]), n(t[1]), n(t[2]), n(t[3]), '[' + t[4].map(n).join(',') + ']', n(t[5]), n(t[6])].join(',') + ']').join(',');
  // [VS1.5] su co dang hoat dong: [incidentId, defCode, storefrontId, startTick, durationTicks, severity, bottleneck] (khop StreetSnapshot.ToCanonicalJson o C#)
  const incidents = (s.incidents || []).map((i) => '[' + i.map(n).join(',') + ']').join(',');
  return '{"v":1,"k":"s","tick":' + n(s.tick) + ',"clk":{"d":' + n(s.clk.d) + ',"m":' + n(s.clk.m) + ',"p":' + n(s.clk.p) + '},"seq":' + n(s.seq) +
    ',"eventLogHash":"' + s.eventLogHash + '","layoutHash":"' + s.layoutHash + '","agents":[' + agents + '],"storefronts":[' + stores + '],"incidents":[' + incidents + '],"sum":' + sumToJson(s.sum) + '}';
}
