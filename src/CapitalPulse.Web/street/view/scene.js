// Scene 3D (Three.js) cua street.html - 1 camera Tong quan, pho 200 m (ve cua so 60 m), quan A6 (cat lop), khach bang primitive. CHI DOC reducer/timeline; khong ghi nguoc.
// Primitive + InstancedMesh (Designer 02 Sec 3.2/7.1): ngan sach VS1 <= 60 draw call / <= 60k tam giac ((tinh ca pass bong), do bang renderer.info).
// Float duoc phep o day (Presentation). Khong dung dong ho may: dt do app/presentationClock cung cap.

import { STRIDE_M } from './geometry.js';
import { archetypeOf, ARCH, SHIRT, SKIN, PANTS, HEIGHT, pick } from './archetypes.js';
import { lightAt } from './light.js';
import { ambientAt, ambientCount } from './ambient.js';

const MAX_AGENTS = 96;      // 64 intent + 32 nen (tran cung; cong vẽ: <= 30 intent + <= 20 nen)
const MAX_INTENT_DRAWN = 30;

export function createStreetScene(THREE, canvas, layout, tokens) {
  const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, powerPreference: 'high-performance' });
  renderer.setPixelRatio(Math.min(globalThis.devicePixelRatio || 1, 2));
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFShadowMap;

  const scene = new THREE.Scene();
  scene.fog = new THREE.Fog(0xffffff, 60, 220);
  const camera = new THREE.PerspectiveCamera(30, 16 / 9, 1, 600); // FOV 30, pitch 40 (Designer Sec 2.1)

  const hemi = new THREE.HemisphereLight(0xffffff, 0x8a8f9a, 0.7);
  scene.add(hemi);
  const sun = new THREE.DirectionalLight(0xffffff, 1);
  sun.castShadow = true;
  sun.shadow.mapSize.set(2048, 2048);
  const sc = sun.shadow.camera; sc.left = -36; sc.right = 36; sc.top = 24; sc.bottom = -24; sc.near = 1; sc.far = 260;
  sun.shadow.bias = -0.0006; sun.shadow.normalBias = 0.04;
  scene.add(sun); scene.add(sun.target);

  const col = (hex) => new THREE.Color(hex);
  const tmp = new THREE.Object3D();
  const rgb = (a) => new THREE.Color().setRGB(a[0] / 255, a[1] / 255, a[2] / 255, THREE.SRGBColorSpace);

  // ---- bau troi (1 draw call) ----
  const skyMat = new THREE.ShaderMaterial({
    side: THREE.BackSide, depthWrite: false, fog: false,
    uniforms: { top: { value: new THREE.Color() }, hor: { value: new THREE.Color() } },
    vertexShader: 'varying float vY; void main(){ vY = normalize(position).y; gl_Position = projectionMatrix * modelViewMatrix * vec4(position,1.0); }',
    fragmentShader: 'uniform vec3 top; uniform vec3 hor; varying float vY; void main(){ float k = smoothstep(0.0, 0.55, vY); gl_FragColor = vec4(mix(hor, top, k), 1.0); }',
  });
  const sky = new THREE.Mesh(new THREE.SphereGeometry(500, 16, 8), skyMat);
  sky.renderOrder = -10; scene.add(sky);

  // ---- tinh: gom entry roi dung InstancedMesh ----
  const B = { box: [], glass: [], glass2: [], neon: [], cyl: [], sph: [], lamp: [] };
  const add = (k, o) => B[k].push(o);
  const box = (x, y, z, sx, sy, sz, color, k = 'box') => add(k, { x, y, z, sx, sy, sz, color });

  const { windowX0: W0, windowX1: W1 } = layout;
  const SW0 = W0 - 12, SW1 = W1 + 12; // ke ra ngoai cua so mot chut de mep khung hinh khong trong
  const shop = layout.shops.get(1) || [...layout.shops.values()][0];
  const DZ = shop.doorZ;              // -1.5: mat tien phia A
  const DX = shop.doorX;

  // mat duong / via he / vach
  box((SW0 + SW1) / 2, -0.05, 6, SW1 - SW0, 0.1, 10, '#3A3F47');                 // long duong 10 m (z 1..11)
  box((SW0 + SW1) / 2, 0.0, -0.25, SW1 - SW0, 0.12, 2.5, '#8E9096');             // via he A (z -1.5..1.0)
  box((SW0 + SW1) / 2, 0.0, 12.25, SW1 - SW0, 0.12, 2.5, '#8E9096');             // via he B (z 11..13.5)
  box((SW0 + SW1) / 2, 0.02, 6, SW1 - SW0, 0.02, 0.12, '#CFC9A8');               // tim duong
  for (let x = SW0; x < SW1; x += 6) { box(x + 1.5, 0.04, 3.5, 3, 0.02, 0.1, '#E9E9E4'); box(x + 1.5, 0.04, 8.5, 3, 0.02, 0.1, '#E9E9E4'); } // vach lan
  box((SW0 + SW1) / 2, 0.0, 1.0, SW1 - SW0, 0.14, 0.15, '#6B6E75');              // be via A
  box((SW0 + SW1) / 2, 0.0, 11.0, SW1 - SW0, 0.14, 0.15, '#6B6E75');             // be via B
  box((SW0 + SW1) / 2, -0.12, -6, SW1 - SW0 + 40, 0.1, 40, '#6E7178');            // nen sau phia A

  // phia A: 12 lo x 5 m (Designer 1.2): A1-A2 biet thu, A3 tien loi, A4 NPC ca phe, A5 cho thue, A6 QUAN, A7 NPC lau, A8 tap hoa, A9-A10 sanh VP, A11 hem, A12 nuoc via he
  const lotX = (i) => W0 + 5 * (i - 1);
  const bld = (i0, i1, h, color, upper) => {
    const x0 = lotX(i0), x1 = lotX(i1 + 1), w = x1 - x0, cx = (x0 + x1) / 2;
    box(cx, 1.8, -7.5, w - 0.1, 3.6, 12, color);
    if (upper) box(cx, 3.6 + (h - 3.6) / 2, -8.5, w - 0.4, h - 3.6, 10, upper);
    box(cx, 3.35, -1.2, w - 0.2, 0.5, 0.5, '#5A5E66'); // mai hien / gac xep
  };
  bld(1, 2, 9, '#E3D5A8', '#D8C99A');                  // A1-A2 biet thu cu (cua dong)
  bld(3, 3, 11, '#DDE1E4', '#9FB4C0');                 // A3 tien loi
  bld(4, 4, 11, '#C9B8A0', '#8CA3B0');                 // A4 doi thu 1
  bld(5, 5, 10, '#B8B8B0', '#9AA7AE');                 // A5 cho thue
  bld(7, 7, 11, '#B98676', '#8FA0A8');                 // A7 doi thu 2 (lau)
  bld(8, 8, 10, '#A9B5A2', '#8FA0A8');                 // A8 tap hoa
  bld(9, 10, 14, '#7FA3B5', '#6E93A8');                // A9-A10 sanh toa van phong
  box(lotX(9) + 5, 22, -22, 24, 44, 14, '#6C8EA2');   // thap VP (skyline)
  box(lotX(12) + 2.5, 1.6, -7.5, 4.9, 3.2, 12, '#C8C2B0'); // A12 quan nuoc via he (thap hon)
  // A11 hem: de trong (toi); den tim duong
  box(lotX(11) + 2.5, 0.0, -7.5, 3, 0.06, 12, '#4A4D54');
  // cua kinh mat tien cac quan NPC (kinh)
  for (const i of [3, 4, 7, 8]) box(lotX(i) + 2.5, 1.5, -1.52, 3.6, 2.2, 0.06, '#9CC4D6', 'glass');
  // ghe nhua A12 (do/xanh)
  for (let k = 0; k < 6; k++) box(lotX(12) + 0.8 + (k % 3) * 1.3, 0.25, 0.15 - Math.floor(k / 3) * 0.7 + 0.1, 0.4, 0.5, 0.4, k % 2 ? '#E04B4B' : '#2E8B8B');
  // bien neon NPC (dung tone trung tinh, khong phai 4 token)
  for (const i of [3, 4, 7, 8]) box(lotX(i) + 2.5, 3.1, -1.6, 3.2, 0.5, 0.08, i === 7 ? '#E0803A' : '#E7D9B5', 'neon');

  // phia B: 6 khoi x 10 m, chi tang tret 3.6 m, mai cat (nen)
  for (let k = 0; k < 6; k++) {
    const x0 = W0 + 10 * k;
    box(x0 + 5, 1.8, 18, 9.6, 3.6, 8, k % 2 ? '#B8B2A4' : '#A9AFB4');
    box(x0 + 5, 1.5, 13.55, 8.8, 2.2, 0.06, '#9CC4D6', 'glass');
  }
  // cay via he B
  for (let x = W0 + 5; x <= W1; x += 10) { add('cyl', { x, y: 1.4, z: 12.3, r: 0.12, h: 2.8, color: '#5C4A38' }); add('sph', { x, y: 3.4, z: 12.3, r: 1.5, color: '#6F8F6A' }); }
  // den duong: coc + dau den
  for (const x of [W0 + 5, W0 + 20, W0 + 35, W0 + 50]) {
    add('cyl', { x, y: 2.5, z: 1.0, r: 0.07, h: 5, color: '#4A4D54' }); add('lamp', { x, y: 5.1, z: 1.0, r: 0.28, color: '#FFC97A' });
    add('cyl', { x: x + 7, y: 2.5, z: 11.0, r: 0.07, h: 5, color: '#4A4D54' }); add('lamp', { x: x + 7, y: 5.1, z: 11.0, r: 0.28, color: '#FFC97A' });
  }
  // xe may do (lan do sat via, z 1.2..2.0)
  for (let k = 0; k < 7; k++) {
    const x = W0 + 3 + k * 8.3 + (k % 3);
    box(x, 0.55, 1.6, 1.7, 0.35, 0.5, k % 2 ? '#5A5E66' : '#7B6F63');
    add('cyl', { x: x - 0.65, y: 0.28, z: 1.6, r: 0.28, h: 0.12, color: '#25272B', rotZ: true });
    add('cyl', { x: x + 0.65, y: 0.28, z: 1.6, r: 0.28, h: 0.12, color: '#25272B', rotZ: true });
  }

  // ---- QUAN NGUOI CHOI A6 (cat lop: khong mai, tuong thap, mat tien kinh) ----
  const SX0 = DX - 2.5, SX1 = DX + 2.5, SZ0 = DZ, SZ1 = DZ - 12;
  box(DX, 0.0, (SZ0 + SZ1) / 2, 5, 0.12, 12, '#D9CBB0');                        // san
  box(DX, 1.5, SZ1 - 0.05, 5, 3.0, 0.1, '#CFC6B4');                            // tuong sau
  box(SX0, 1.5, (SZ0 + SZ1) / 2, 0.1, 3.0, 12, '#CFC6B4');                       // tuong trai
  box(SX1, 1.5, (SZ0 + SZ1) / 2, 0.1, 3.0, 12, '#CFC6B4');                       // tuong phai
  box(DX, 3.15, DZ, 5, 0.8, 0.12, '#2A3A4A');                                  // dam bien hieu (thap de nhin vao trong quan)
  box(DX - 2.35, 1.5, DZ, 0.3, 3.0, 0.14, '#2A3A4A'); box(DX + 2.35, 1.5, DZ, 0.3, 3.0, 0.14, '#2A3A4A'); // tru
  box(DX - 1.55, 0.45, DZ, 1.9, 0.9, 0.1, '#3C4650'); box(DX + 1.55, 0.45, DZ, 1.9, 0.9, 0.1, '#3C4650'); // chan tuong
  box(DX - 1.55, 1.7, DZ, 1.9, 1.6, 0.05, '#BFE0EE', 'glass2'); box(DX + 1.55, 1.7, DZ, 1.9, 1.6, 0.05, '#BFE0EE', 'glass2'); // kinh quan nguoi choi (trong hon de thay noi that)
  box(DX, 2.55, DZ + 0.02, 5, 0.07, 0.08, tokens.blue, 'neon');                  // vien sang --blue duoi bien (nhan ra quan nguoi choi)
  box(DX, 3.58, DZ, 5.1, 0.16, 0.3, '#1F2B38');                                  // mai hien
  // quay order + thanh toan (y 7..7.8 tinh tu cua), POS, QR, ray phieu
  const cz = DZ - 7.4;
  box(DX, 0.5, cz, 4.0, 1.0, 0.8, '#7A5C3E'); box(DX, 1.02, cz, 4.1, 0.05, 0.9, '#E7E2D6');
  box(DX - 0.6, 1.2, cz, 0.35, 0.3, 0.25, '#1E252D'); box(DX + 0.5, 1.15, cz + 0.1, 0.15, 0.15, 0.05, '#E7EDF3');
  box(DX + 0.5, 1.15, cz + 0.1, 0.16, 0.16, 0.02, tokens.blue, 'neon');
  box(DX, 1.7, SZ1 + 0.2, 3.0, 0.05, 0.1, '#8A8F9A'); // ray phieu bep
  box(DX - 1.2, 0.9, SZ1 + 0.5, 1.1, 1.8, 0.7, '#D8DADC'); box(DX + 0.4, 0.55, SZ1 + 0.5, 1.4, 1.1, 0.6, '#8A8A82'); box(DX + 1.6, 0.9, SZ1 + 0.5, 0.8, 1.8, 0.7, '#D8DADC'); // tu lanh / may pha
  // ban + ghe (24 ghe, 12 ban hai cho)
  for (const t of shop.tables()) { add('cyl', { x: t.x, y: 0.72, z: t.z, r: 0.34, h: 0.04, color: '#B88F63' }); add('cyl', { x: t.x, y: 0.36, z: t.z, r: 0.05, h: 0.72, color: '#4A4D54' }); }
  for (let s = 1; s <= shop.seats; s++) { const p = shop.seatPos(s); box(p.x, 0.22, p.z, 0.4, 0.44, 0.4, '#5C5148'); }
  // cot chan + vach xep hang
  for (let k = 0; k < 3; k++) box(DX - 0.65, 0.45, DZ - (1.0 + k * 2.2), 0.08, 0.9, 0.08, '#4A4D54');
  for (let k = 0; k < 3; k++) box(DX + 0.65, 0.45, DZ - (1.0 + k * 2.2), 0.08, 0.9, 0.08, '#4A4D54');

  // dung InstancedMesh
  const mkInst = (list, geom, mat, fn, castShadow = true) => {
    if (list.length === 0) return null;
    const im = new THREE.InstancedMesh(geom, mat, list.length);
    list.forEach((o, i) => { fn(tmp, o); tmp.updateMatrix(); im.setMatrixAt(i, tmp.matrix); im.setColorAt(i, col(o.color)); });
    im.instanceMatrix.needsUpdate = true; if (im.instanceColor) im.instanceColor.needsUpdate = true;
    im.castShadow = castShadow; im.receiveShadow = true; scene.add(im);
    return im;
  };
  const unitBox = new THREE.BoxGeometry(1, 1, 1);
  const lambert = new THREE.MeshLambertMaterial();
  mkInst(B.box, unitBox, lambert, (d, o) => { d.position.set(o.x, o.y, o.z); d.scale.set(o.sx, o.sy, o.sz); d.rotation.set(0, 0, 0); });
  const glassMat = new THREE.MeshLambertMaterial({ transparent: true, opacity: 0.45, depthWrite: false });
  mkInst(B.glass, unitBox, glassMat, (d, o) => { d.position.set(o.x, o.y, o.z); d.scale.set(o.sx, o.sy, o.sz); d.rotation.set(0, 0, 0); }, false);
  const glass2Mat = new THREE.MeshLambertMaterial({ transparent: true, opacity: 0.16, depthWrite: false });
  mkInst(B.glass2, unitBox, glass2Mat, (d, o) => { d.position.set(o.x, o.y, o.z); d.scale.set(o.sx, o.sy, o.sz); d.rotation.set(0, 0, 0); }, false);
  const neonMat = new THREE.MeshBasicMaterial();
  const neonMesh = mkInst(B.neon, unitBox, neonMat, (d, o) => { d.position.set(o.x, o.y, o.z); d.scale.set(o.sx, o.sy, o.sz); d.rotation.set(0, 0, 0); }, false);
  const unitCyl = new THREE.CylinderGeometry(1, 1, 1, 10);
  mkInst(B.cyl, unitCyl, lambert, (d, o) => { d.position.set(o.x, o.y, o.z); d.scale.set(o.r, o.h, o.r); d.rotation.set(o.rotZ ? Math.PI / 2 : 0, 0, 0); });
  mkInst(B.sph, new THREE.SphereGeometry(1, 10, 8), lambert, (d, o) => { d.position.set(o.x, o.y, o.z); d.scale.set(o.r, o.r, o.r); d.rotation.set(0, 0, 0); });
  const lampMat = new THREE.MeshBasicMaterial();
  const lampMesh = mkInst(B.lamp, new THREE.SphereGeometry(1, 8, 6), lampMat, (d, o) => { d.position.set(o.x, o.y, o.z); d.scale.set(o.r, o.r, o.r); d.rotation.set(0, 0, 0); }, false);

  // bien hieu (canvas) - quan nguoi choi + vai bang NPC
  const signs = [];
  const mkSign = (text, sub, x, y, z, w, h, bg, fg) => {
    // [BUG-021a] 2048 px (truoc 1024) + chu to hon: o zoom mac dinh 34 m bien chi rong ~190 px tren man hinh 1280 => dau tieng Viet ("CÀ PHÊ") mat khi texture bi thu nho 5x. Van 1 draw call/bien, ~4 MB mem/bien.
    const c = document.createElement('canvas'); c.width = 2048; c.height = Math.round(2048 * h / w);
    const g = c.getContext('2d');
    g.fillStyle = bg; g.fillRect(0, 0, c.width, c.height);
    g.fillStyle = fg; g.textAlign = 'center'; g.textBaseline = 'middle';
    g.font = 'bold ' + Math.round(c.height * (sub ? 0.5 : 0.62)) + 'px "Segoe UI", Arial, sans-serif';
    g.fillText(text, c.width / 2, c.height * (sub ? 0.34 : 0.52));
    if (sub) { g.font = 'bold ' + Math.round(c.height * 0.26) + 'px "Segoe UI", Arial, sans-serif'; g.fillText(sub, c.width / 2, c.height * 0.77); }
    const tex = new THREE.CanvasTexture(c); tex.colorSpace = THREE.SRGBColorSpace; tex.anisotropy = Math.min(8, renderer.capabilities.getMaxAnisotropy());
    const m = new THREE.Mesh(new THREE.PlaneGeometry(w, h), new THREE.MeshBasicMaterial({ map: tex }));
    m.position.set(x, y, z); scene.add(m); signs.push(m);
  };
  mkSign('CÀ PHÊ · A6', 'QUÁN CỦA BẠN', DX, 3.03, DZ + 0.08, 4.8, 0.95, '#1F2B38', '#E7EDF3');   // BUG-021a: cao 0,95 m (truoc 0,8; khong vuot 3,5 m de khong bi mai hien 3,5-3,66 m che) + texture 2048 + chu to hon
  mkSign('CHO THUÊ', 'FOR RENT', lotX(5) + 2.5, 3.1, DZ + 0.06, 3.6, 0.6, '#E7EDF3', '#2A3A4A');
  mkSign('QUÁN ĐỐI THỦ 1', null, lotX(4) + 2.5, 3.1, DZ + 0.06 - 0.0, 3.2, 0.5, '#4A3F36', '#E7D9B5');
  mkSign('LẨU · ĐỐI THỦ 2', null, lotX(7) + 2.5, 3.1, DZ + 0.06, 3.2, 0.5, '#6A3A2A', '#F2D9C8');

  // cua cuon (dong/mo theo storefront.open): 1 mesh, scale Y
  const shutter = new THREE.Mesh(unitBox, new THREE.MeshLambertMaterial({ color: 0x9ba3a8 }));
  shutter.position.set(DX, 1.3, DZ + 0.12); shutter.scale.set(4.6, 2.6, 0.08); shutter.castShadow = true; scene.add(shutter);
  let shutterOpen = 1;

  // ---- khach: InstancedMesh theo bo phan (Sec 3.2), 1 draw call moi bo phan ----
  const mk = (geom, mat, n, cast = true) => { const m = new THREE.InstancedMesh(geom, mat, n); m.count = 0; m.castShadow = cast; m.frustumCulled = false; m.instanceMatrix.setUsage(THREE.DynamicDrawUsage); scene.add(m); return m; };
  const personMat = new THREE.MeshLambertMaterial();
  const bodyM = mk(new THREE.CapsuleGeometry(0.22, 0.6, 3, 8), personMat, MAX_AGENTS);
  const headM = mk(new THREE.SphereGeometry(0.13, 8, 6), personMat, MAX_AGENTS);
  const legM = mk(new THREE.BoxGeometry(0.12, 0.8, 0.12), personMat, MAX_AGENTS * 2);
  const armM = mk(new THREE.BoxGeometry(0.09, 0.6, 0.09), personMat, MAX_AGENTS * 2);
  const bagM = mk(new THREE.BoxGeometry(1, 1, 1), personMat, MAX_AGENTS);                 // cap / ba lo
  const coneM = mk(new THREE.ConeGeometry(0.3, 0.2, 10), personMat, MAX_AGENTS);          // non la (C4)
  const brimM = mk(new THREE.CylinderGeometry(0.3, 0.3, 0.03, 12), personMat, MAX_AGENTS); // mu rong vanh (C3)
  const ringGeom = new THREE.CircleGeometry(0.45, 20); ringGeom.rotateX(-Math.PI / 2);
  const ringM = mk(ringGeom, new THREE.MeshBasicMaterial({ transparent: true, opacity: 0.92, depthWrite: false }), MAX_AGENTS, false);
  ringM.renderOrder = 5;
  const ringColor = { none: null, warn: col(tokens.warn), neg: col(tokens.neg), pos: col(tokens.pos), blue: col(tokens.blue) };

  // ---- [VS1.5] Su co INC-01 (Designer 5.2): tam giac "!" --neg tren dau khach VUA bo ve (1 InstancedMesh, 1 draw call): tam giac dac, dau "!" khoet lo (bar + cham) bang Shape co lo ----
  const tri = new THREE.Shape();
  tri.moveTo(0, 0.26); tri.lineTo(-0.24, -0.16); tri.lineTo(0.24, -0.16); tri.lineTo(0, 0.26);
  const bar = new THREE.Path(); bar.moveTo(-0.03, 0.12); bar.lineTo(-0.03, -0.03); bar.lineTo(0.03, -0.03); bar.lineTo(0.03, 0.12); bar.lineTo(-0.03, 0.12);
  const dot = new THREE.Path(); dot.absarc(0, -0.09, 0.03, 0, Math.PI * 2, false);
  tri.holes.push(bar, dot);
  const MAX_MARKS = 16;
  const markM = mk(new THREE.ShapeGeometry(tri), new THREE.MeshBasicMaterial({ side: THREE.DoubleSide, transparent: true, opacity: 0.95, depthWrite: false }), MAX_MARKS, false);
  markM.renderOrder = 6;
  const hotGeom = new THREE.RingGeometry(0.80, 0.95, 40); hotGeom.rotateX(-Math.PI / 2);   // vong RONG (vong dem lon r ~ 0,9 m cua diem nghen)
  const hotM = mk(hotGeom, new THREE.MeshBasicMaterial({ side: THREE.DoubleSide, transparent: true, opacity: 0.9, depthWrite: false }), 2, false);
  hotM.renderOrder = 4;
  let pulseMs = 0;
  // vi tri "diem nghen" (Designer 5.2: quay goi (POS) / bep (khu pha che) / thanh toan (QR) / giao nhan): vong dem lon nhap 1 Hz --warn (--neg khi nang)
  const bottleneckPos = { 1: { x: DX, z: cz + 1.0 }, 2: { x: DX, z: SZ1 + 1.6 }, 3: { x: DX + 0.9, z: cz + 1.0 }, 4: { x: DX - 1.2, z: DZ - 6.4 } };
  const grey = col('#8A8F9A');

  const M = new THREE.Matrix4(), Mp = new THREE.Matrix4(), Mr = new THREE.Matrix4(), Ms = new THREE.Matrix4(), Mt = new THREE.Matrix4();
  const parts = { n: 0, legs: 0, arms: 0, bags: 0, cones: 0, brims: 0, rings: 0 };
  const C = new THREE.Color();

  function setPart(mesh, idx, base, lx, ly, lz, rx, sx, sy, sz, color) {
    Mt.makeTranslation(lx, ly, lz);
    if (rx) { Mr.makeRotationX(rx); Mt.multiply(Mr); }
    if (sx !== 1 || sy !== 1 || sz !== 1) { Ms.makeScale(sx, sy, sz); Mt.multiply(Ms); }
    M.multiplyMatrices(base, Mt);
    mesh.setMatrixAt(idx, M);
    mesh.setColorAt(idx, color);
  }
  const palShirt = SHIRT.map((a) => a.map(col));
  const palSkin = SKIN.map(col), palPants = PANTS.map(col);
  const bagColor = col('#5A4A3C');

  /** Ve 1 nguoi: pose {x,z,fx,fz,moving}, kieu 0..3, seed mau, ts: ti le (<1 o mep cua so), ring: ten vong, seated: ngoi. */
  function person(pose, kind, seed, scale, ringName, seated, ringGrey, bob) {
    const i = parts.n++;
    const yaw = Math.atan2(pose.fx, pose.fz);
    const s = scale * HEIGHT[kind] * 0.92;
    Mp.makeRotationY(yaw); Mp.setPosition(pose.x, 0, pose.z);
    Ms.makeScale(s, s, s); Mp.multiply(Ms);
    const phase = (pose.x + pose.z) * (Math.PI / STRIDE_M);
    const sw = pose.moving ? Math.sin(phase) * 0.55 : 0;
    const dy = (pose.moving ? Math.abs(Math.sin(phase)) * 0.04 : 0) - (seated ? 0.42 : 0) + (bob || 0);
    const shirt = palShirt[kind][pick(seed, 2, 11)];
    const skin = palSkin[pick(seed, palSkin.length, 5)];
    const pants = palPants[pick(seed, palPants.length, 7)];
    setPart(bodyM, i, Mp, 0, 1.14 + dy, 0, 0, 1, 1, 1, shirt);
    setPart(headM, i, Mp, 0, 1.72 + dy, 0, 0, 1, 1, 1, skin);
    const lsw = seated ? -1.35 : sw;
    // chan: xoay quanh hong (y = 0.66 + dy), tam chan cach hong 0.4
    legM.setMatrixAt(parts.legs, legMatrix(Mp, -0.07, 0.66 + dy, lsw));
    legM.setColorAt(parts.legs++, pants);
    legM.setMatrixAt(parts.legs, legMatrix(Mp, 0.07, 0.66 + dy, seated ? lsw : -lsw));
    legM.setColorAt(parts.legs++, pants);
    armM.setMatrixAt(parts.arms, legMatrix(Mp, -0.29, 1.52 + dy, seated ? -0.3 : -sw * 0.7, 0.3)); armM.setColorAt(parts.arms++, shirt);
    armM.setMatrixAt(parts.arms, legMatrix(Mp, 0.29, 1.52 + dy, seated ? -0.3 : sw * 0.7, 0.3)); armM.setColorAt(parts.arms++, shirt);
    if (kind === ARCH.C2) { setPart(bagM, parts.bags++, Mp, 0, 1.3 + dy, -0.27, 0, 0.36, 0.46, 0.18, bagColor); }
    else if (kind === ARCH.C1) { setPart(bagM, parts.bags++, Mp, 0.32, 0.78 + dy, 0.05, 0, 0.1, 0.24, 0.32, bagColor); }
    else if (kind === ARCH.C4) { setPart(coneM, parts.cones++, Mp, 0, 1.93 + dy, 0, 0, 1, 1, 1, col('#C9B27A')); }
    else if (kind === ARCH.C3) { setPart(brimM, parts.brims++, Mp, 0, 1.83 + dy, 0, 0, 1, 1, 1, col('#E8E2D0')); }
    if (ringName && ringName !== 'none') {
      Mt.makeTranslation(pose.x, 0.1, pose.z); Ms.makeScale(scale, scale, scale); Mt.multiply(Ms);
      ringM.setMatrixAt(parts.rings, Mt); ringM.setColorAt(parts.rings++, ringColor[ringName]);
    } else if (ringGrey) {
      Mt.makeTranslation(pose.x, 0.1, pose.z); Ms.makeScale(scale * 0.8, scale * 0.8, scale * 0.8); Mt.multiply(Ms);
      ringM.setMatrixAt(parts.rings, Mt); ringM.setColorAt(parts.rings++, grey);
    }
  }
  const Ml = new THREE.Matrix4(), Mr2 = new THREE.Matrix4(), Mtt = new THREE.Matrix4();
  function legMatrix(base, lx, hipY, rx, drop = 0.4) {
    Ml.makeTranslation(lx, hipY, 0);
    Mr2.makeRotationX(rx); Ml.multiply(Mr2);
    Mtt.makeTranslation(0, -drop, 0); Ml.multiply(Mtt);
    return new THREE.Matrix4().multiplyMatrices(base, Ml);
  }

  // nhan vien quan (R1): 1..3 dung sau quay, mau thuong hieu quan (--blue la mau nguoi choi)
  const staffColor = col('#3A6E8F');

  const stats = { intentDrawn: 0, ambientDrawn: 0, staffDrawn: 0 };

  /** Ve 1 khung: t = game-giay trinh dien, r = reducer, tl = timeline, o = {reducedMotion, dtMs}. */
  function update(t, r, tl, o) {
    const L = lightAt(r.minute + Math.min(0.999, Math.max(0, (t - 60 * r.tick) / 60)));
    const minute = L.minute;
    skyMat.uniforms.top.value.copy(rgb(L.skyTop)); skyMat.uniforms.hor.value.copy(rgb(L.skyHorizon));
    scene.fog.color.copy(rgb(L.fog));
    hemi.color.copy(rgb(L.skyTop)); hemi.groundColor.copy(rgb(L.fog).multiplyScalar(0.55)); hemi.intensity = L.hemiIntensity * Math.PI; // r155+: cuong do vat ly, nhan pi de khop bang khoa (Designer 8A.3)
    sun.color.copy(rgb(L.dir)); sun.intensity = L.dirIntensity * Math.PI;
    const el = L.lightEl * Math.PI / 180, cx = camTarget.x;
    sun.position.set(cx + L.dirX * Math.cos(el) * 90, Math.sin(el) * 90, camTarget.z + (0.45 + 0.1 * (1 - Math.abs(L.dirX))) * Math.cos(el) * 90);
    sun.target.position.set(cx, 0, camTarget.z);
    sun.castShadow = L.shadows;
    lampMat.color.copy(rgb([60, 60, 66]).lerp(col('#FFC97A'), L.lamp));
    neonMat.color.setScalar(0.35 + 0.65 * L.neon);

    // cua cuon theo storefront.open (Sim la nguon)
    const st = r.stores.get(shop.id);
    const open = st && st.open === 1 ? 1 : 0;
    shutterOpen += (open - shutterOpen) * Math.min(1, (o.dtMs || 16) / 800 * 2.5);
    const sh = Math.max(0.02, 1 - shutterOpen);
    shutter.scale.y = 2.6 * sh; shutter.position.y = 2.6 - 1.3 * sh; shutter.visible = sh > 0.03;

    // khach
    parts.n = 0; parts.legs = 0; parts.arms = 0; parts.bags = 0; parts.cones = 0; parts.brims = 0; parts.rings = 0;
    let intent = 0, marks = 0;
    pulseMs = (pulseMs + Math.min(100, o.dtMs || 0)) % 1000;   // nhip 1 Hz (thoi gian THUC cua trinh dien, khong phai gio game; do app cung cap qua dt)
    const edge = 1.5;
    for (const id of tl.aliveAt(t)) {
      const p = tl.poseAt(id, t);
      if (!p || p.x < layout.windowX0 - 0.5 || p.x > layout.windowX1 + 0.5) continue; // ngoai cua so: khong ve, khong tinh tran ve
      if (intent >= MAX_INTENT_DRAWN) break;
      const a = r.agents.get(id), ta = tl.agents.get(id);
      const sc2 = Math.max(0.001, Math.min(1, (p.x - layout.windowX0 + 0.5) / edge, (layout.windowX1 + 0.5 - p.x) / edge));
      const kind = archetypeOf(ta.persona);
      const seated = !!a && a.state === 7 && !p.moving;
      const jit = ((id * 37) % 5 - 2) * 0.1; // lech ngang co dinh theo id de nguoi di cung luc khong chong nhau (chi ve)
      const pose = (p.moving && Math.abs(p.fz) < 0.5) ? { ...p, z: p.z + jit } : p;
      const waiting = !p.moving && a && (a.state === 3 || a.state === 5 || a.state === 6);
      const bob = waiting && !o.reducedMotion ? Math.sin((t + id * 7) * 0.8) * 0.012 : 0;
      person(pose, kind, ta.app, sc2, tl.ringAt(id, t), seated, tl.ringAt(id, t) === 'none' && !p.moving && false, bob);
      if (marks < MAX_MARKS && tl.walkoutAt(id, t)) {   // khach VUA bo ve (BalkedInQueue/AbandonedWaiting/BalkedAtDoor{QueueTooLong}): tam giac "!" --neg tren dau, luon duoc ve (BR-051(f))
        Mt.makeTranslation(pose.x, 2.35 * HEIGHT[kind] * 0.92 * sc2 + 0.15, pose.z); Ms.makeScale(sc2, sc2, sc2); Mt.multiply(Ms);
        markM.setMatrixAt(marks, Mt); markM.setColorAt(marks, ringColor.neg); marks++;
      }
      intent++;
    }
    stats.intentDrawn = intent;
    stats.marksDrawn = marks;
    // khach nen (DEC-142): chi o client, ham thuan cua (ambientMilli, t)
    const amb = ambientAt(ambientCount(r.sum.amb), t, layout.windowX0, layout.windowX1);
    for (const q of amb) {
      const sc2 = Math.max(0.001, Math.min(1, (q.x - layout.windowX0) / edge, (layout.windowX1 - q.x) / edge));
      person({ x: q.x, z: q.z, fx: q.fx, fz: q.fz, moving: true }, q.kind, q.i * 2654435761 >>> 0, sc2, 'none', false, false, 0);
    }
    stats.ambientDrawn = amb.length;
    // nhan vien quan: so luong = staffOnDuty (ShiftChanged), dung sau quay
    const staff = Math.min(3, st ? st.staff : 0);
    const busy = st && st.queue.length > 0;
    for (let k = 0; k < staff; k++) {
      const wob = busy && !o.reducedMotion ? Math.sin(t * 1.6 + k) * 0.3 : 0;
      const sp = { x: DX - 1.2 + k * 1.0, z: cz - 0.9, fx: 0, fz: 1, moving: false };
      person(sp, ARCH.C1, 7 + k, 1, 'none', false, false, 0);
      void wob;
    }
    stats.staffDrawn = staff;
    // diem nghen cua su co (Designer 5.2): 1 vong dem lon (r ~ 0,9 m) nhap 1 Hz o tram nghen; --warn (C2) hoac --neg (C3). CHI ve khi Sim co su co (khong tu suy).
    let hotspots = 0;
    for (const inc of (o.incidents || [])) {
      const bp = bottleneckPos[inc.bottleneck];
      if (!bp || hotspots >= 1) continue;                      // toi da 1 su co "keu" cung luc (Designer 5: nhap nhay <= 2 Hz, 1 su co)
      const beat = o.reducedMotion ? 0.5 : 0.5 + 0.5 * Math.sin(2 * Math.PI * pulseMs / 1000);
      const s = 1.7 + 0.35 * beat;
      Mt.makeTranslation(bp.x, 0.12, bp.z); Ms.makeScale(s, 1, s); Mt.multiply(Ms);
      hotM.setMatrixAt(hotspots, Mt); hotM.setColorAt(hotspots, inc.severity >= 3 ? ringColor.neg : ringColor.warn);
      hotspots++;
    }
    stats.hotspots = hotspots;
    hotM.count = hotspots; hotM.instanceMatrix.needsUpdate = true; if (hotM.instanceColor) hotM.instanceColor.needsUpdate = true;
    markM.count = marks; markM.instanceMatrix.needsUpdate = true; if (markM.instanceColor) markM.instanceColor.needsUpdate = true;
    for (const m of [bodyM, headM]) { m.count = parts.n; m.instanceMatrix.needsUpdate = true; if (m.instanceColor) m.instanceColor.needsUpdate = true; }
    legM.count = parts.legs; armM.count = parts.arms; bagM.count = parts.bags; coneM.count = parts.cones; brimM.count = parts.brims; ringM.count = parts.rings;
    for (const m of [legM, armM, bagM, coneM, brimM, ringM]) { m.instanceMatrix.needsUpdate = true; if (m.instanceColor) m.instanceColor.needsUpdate = true; }
    void minute; void staffColor;
    return L;
  }

  // ---- camera Tong quan (Designer 2.1/2.3): FOV 30, pitch 40, khoang cach 18..63 m, ke trong 0..60 m cua so ----
  const camTarget = { x: DX, y: 0, z: -3 };
  const cam = { dist: 34, pitch: 40 * Math.PI / 180 };
  function placeCamera() {
    camTarget.x = Math.min(layout.windowX1 - 10, Math.max(layout.windowX0 + 10, camTarget.x));
    cam.dist = Math.min(63, Math.max(18, cam.dist));
    camera.position.set(camTarget.x, camTarget.y + Math.sin(cam.pitch) * cam.dist, camTarget.z + Math.cos(cam.pitch) * cam.dist);
    camera.lookAt(camTarget.x, camTarget.y, camTarget.z);
  }
  function resize(w, h) {
    renderer.setSize(w, h, false);
    camera.aspect = w / h; camera.updateProjectionMatrix();
  }
  /** Chieu diem the gioi -> toa do man hinh (px) cho nhan DOM (huy hieu quan). */
  function project(x, y, z, w, h) {
    const v = new THREE.Vector3(x, y, z).project(camera);
    return { x: (v.x * 0.5 + 0.5) * w, y: (-v.y * 0.5 + 0.5) * h, behind: v.z > 1 };
  }
  const shopBadgeAnchor = { x: DX + 2.8, y: 3.4, z: DZ };         // [VS1.5] doi sang ben PHAI mat tien (truoc: giua bien, che hang doi/quay khi co su co)
  const incidentPinAnchor = { x: DX + 3.9, y: 5.0, z: DZ };    // ghim su co canh bien quan (Designer 5.2: "ghim tam giac tren bien"), tren huy hieu hang cho

  function render() { placeCamera(); renderer.render(scene, camera); }

  return { renderer, scene, camera, update, render, resize, project, cam, camTarget, shopBadgeAnchor, incidentPinAnchor, stats, shop, MAX_INTENT_DRAWN };
}
