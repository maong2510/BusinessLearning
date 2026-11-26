// =====================================================================================================
// CAPITAL PULSE 3D -- Web Client (toi thieu, Brief #08/DEC-098..101). Presentation layer THUAN: KHONG
// tu tinh CM/doanh thu/Omega o day (R2, 04_technical_architecture_spec.md Sec 2.3) -- moi so lieu
// hien thi deu la JSON THAT doc tu CapitalPulse.Gateway (ma Gateway lai doc THAT tu Postgres qua
// CapitalPulse.Presentation.Shared). File nay CHI: (1) goi fetch() toi Gateway, (2) dinh dang/ve lai
// bang HTML, (3) ve 1 canh Three.js don gian phan anh dung so lieu da nhan (mau/so luong khoi 3D).
//
// [RUI RO/GIAN LUOC DA GHI NHAN, xem README.md] Day la client TOI THIEU demo kien truc, KHONG phai
// UI san pham: khong co bo nho state phuc tap, khong co routing, khong toi uu nhieu don (gioi han
// MAX_CUBES_PER_CHANNEL de tranh ve qua nhieu khoi).
// =====================================================================================================

import * as THREE from "three";

// Cho phep doi Gateway URL qua query string (?gateway=http://localhost:5080) -- tien cho dev chay
// Gateway ở port khac port mac dinh 5080 (xem CapitalPulse.Gateway/Program.cs,
// CAPITALPULSE_GATEWAY_PORT).
const GATEWAY_URL = new URLSearchParams(window.location.search).get("gateway") || "http://localhost:5080";

const MAX_CUBES_PER_CHANNEL = 40; // gioi han hien thi, KHONG anh huong so lieu bao cao (van la SO THAT).

const CHANNEL_COLORS = {
  DineIn: 0x4fb0ff,
  Takeaway: 0xffd24f,
  Delivery: 0xa24fff,
};

const COUNTER_COLOR_DEFAULT = 0x44505c;
const COUNTER_COLOR_OK = 0x3ddc84;
const COUNTER_COLOR_WARN = 0xffb347;
const COUNTER_COLOR_BAD = 0xff5c5c;

// ---------------------------------------------------------------------------------------------------
// DOM elements
// ---------------------------------------------------------------------------------------------------
const gatewayStatusEl = document.getElementById("gatewayStatus");
const gatewayUrlLabelEl = document.getElementById("gatewayUrlLabel");
const companySelectEl = document.getElementById("companySelect");
const companyInfoEl = document.getElementById("companyInfo");
const advanceFormEl = document.getElementById("advanceForm");
const advanceButtonEl = document.getElementById("advanceButton");
const adjustmentMessagesEl = document.getElementById("adjustmentMessages");
const reportOutputEl = document.getElementById("reportOutput");

gatewayUrlLabelEl.textContent = GATEWAY_URL;

let companies = [];

// ---------------------------------------------------------------------------------------------------
// Three.js scene setup (1 lan duy nhat khi tai trang)
// ---------------------------------------------------------------------------------------------------
const sceneContainer = document.getElementById("sceneContainer");
const scene = new THREE.Scene();
scene.background = new THREE.Color(0x0b0f13);

const camera = new THREE.PerspectiveCamera(50, 1, 0.1, 100);
camera.position.set(9, 7, 11);
camera.lookAt(0, 0, 0);

const renderer = new THREE.WebGLRenderer({ antialias: true });
sceneContainer.appendChild(renderer.domElement);

scene.add(new THREE.AmbientLight(0xffffff, 0.6));
const dirLight = new THREE.DirectionalLight(0xffffff, 0.9);
dirLight.position.set(6, 10, 4);
scene.add(dirLight);

const ground = new THREE.Mesh(
  new THREE.PlaneGeometry(24, 24),
  new THREE.MeshStandardMaterial({ color: 0x1a222c })
);
ground.rotation.x = -Math.PI / 2;
ground.position.y = -0.51;
scene.add(ground);

// Nhom goc de xoay nhe toan canh (hieu ung truc quan toi thieu, KHONG anh huong so lieu) -- chi xoay
// quay bep + khoi don hang, KHONG xoay ground (ground gan truc tiep vao scene, dung yen).
const sceneRoot = new THREE.Group();
scene.add(sceneRoot);

// "Quay bep" -- khoi trung tam, doi mau theo Omega (canh bao tranh chap cong suat bep, Sec 17.6).
const counterMaterial = new THREE.MeshStandardMaterial({ color: COUNTER_COLOR_DEFAULT });
const counter = new THREE.Mesh(new THREE.BoxGeometry(2.4, 1.2, 1.2), counterMaterial);
counter.position.set(0, 0.1, 0);
sceneRoot.add(counter);

// Nhom chua cac khoi "don hang" theo kenh -- xoa/ve lai moi lan chay 1 ngay.
const ordersGroup = new THREE.Group();
sceneRoot.add(ordersGroup);

function resizeRendererToContainer() {
  const width = sceneContainer.clientWidth || 300;
  const height = sceneContainer.clientHeight || 340;
  renderer.setSize(width, height);
  camera.aspect = width / height;
  camera.updateProjectionMatrix();
}

window.addEventListener("resize", resizeRendererToContainer);
resizeRendererToContainer();

function animate() {
  requestAnimationFrame(animate);
  sceneRoot.rotation.y += 0.003; // xoay cham, chi de "song dong", khong anh huong du lieu.
  renderer.render(scene, camera);
}
animate();

/** Xoa toan bo khoi "don hang" cu (dispose geometry/material de tranh leak bo nho WebGL). */
function clearOrderCubes() {
  for (const child of [...ordersGroup.children]) {
    ordersGroup.remove(child);
    child.geometry?.dispose();
    child.material?.dispose();
  }
}

/**
 * Ve lai cac khoi "don hang" theo kenh -- 1 khoi nho = 1 don (gioi han MAX_CUBES_PER_CHANNEL/kenh de
 * tranh ve qua nhieu). Sap xep thanh 3 "hang" theo kenh, moi hang la 1 luoi vuong quanh quay bep.
 * @param {{channel: string, orderCount: number}[]} channels
 */
function renderOrderCubes(channels) {
  clearOrderCubes();

  const rowOffsets = { DineIn: -3.2, Takeaway: 0, Delivery: 3.2 };
  const cubeSize = 0.32;
  const gap = 0.12;
  const perRow = 10;

  for (const row of channels) {
    const color = CHANNEL_COLORS[row.channel] ?? 0xffffff;
    const count = Math.min(row.orderCount, MAX_CUBES_PER_CHANNEL);
    const material = new THREE.MeshStandardMaterial({ color });
    const zOffset = rowOffsets[row.channel] ?? 0;

    for (let i = 0; i < count; i++) {
      const geometry = new THREE.BoxGeometry(cubeSize, cubeSize, cubeSize);
      const cube = new THREE.Mesh(geometry, material);
      const col = i % perRow;
      const line = Math.floor(i / perRow);
      cube.position.set(
        -4.5 + col * (cubeSize + gap),
        -0.3 + cubeSize / 2,
        zOffset + line * (cubeSize + gap) - 4.5
      );
      ordersGroup.add(cube);
    }
  }
}

/** Doi mau quay bep theo Omega (Overflow %) tra ve tu KitchenCapacityDto -- NULL/undefined => mau mac dinh. */
function updateCounterColor(kitchenCapacity) {
  if (!kitchenCapacity || !kitchenCapacity.isApplicable) {
    counterMaterial.color.setHex(COUNTER_COLOR_DEFAULT);
    return;
  }
  const omega = kitchenCapacity.overflowPercent;
  if (omega <= 0) counterMaterial.color.setHex(COUNTER_COLOR_OK);
  else if (omega <= 50) counterMaterial.color.setHex(COUNTER_COLOR_WARN);
  else counterMaterial.color.setHex(COUNTER_COLOR_BAD);
}

// ---------------------------------------------------------------------------------------------------
// Goi Gateway API thuc
// ---------------------------------------------------------------------------------------------------
async function fetchCompanies() {
  const response = await fetch(`${GATEWAY_URL}/companies`);
  if (!response.ok) throw new Error(`GET /companies loi HTTP ${response.status}`);
  return response.json();
}

async function postAdvanceDay(companyId, totalOrders, deliveryPercent, takeawayPercent) {
  const response = await fetch(`${GATEWAY_URL}/companies/${companyId}/days/advance`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ totalOrders, deliveryPercent, takeawayPercent }),
  });
  const body = await response.json().catch(() => null);
  if (!response.ok) {
    const message = body?.error ?? body?.detail ?? `HTTP ${response.status}`;
    throw new Error(message);
  }
  return body;
}

function formatVnd(amount) {
  return `${Number(amount).toLocaleString("vi-VN")} d`;
}

function renderReport(report) {
  const omega = report.kitchenCapacity?.overflowPercent ?? null;
  const omegaClass = omega === null ? "" : omega <= 0 ? "omega-ok" : omega <= 50 ? "omega-warn" : "omega-bad";

  const rows = report.channels
    .map(
      (c) => `
      <tr>
        <td>${c.channel}</td>
        <td>${c.orderCount}</td>
        <td>${formatVnd(c.revenueVnd)}</td>
        <td>${formatVnd(c.contributionMarginVnd)}</td>
        <td>${c.cmPercent.toFixed(1)}%</td>
      </tr>`
    )
    .join("");

  const kitchenBlock = report.kitchenCapacity?.isApplicable
    ? `
      <div class="kpi-row">
        <div class="kpi"><span class="label">Cong suat bep (rho)</span><span class="value">${report.kitchenCapacity.utilizationPercent.toFixed(1)}%</span></div>
        <div class="kpi ${omegaClass}"><span class="label">Vuot cong suat (Omega)</span><span class="value">${report.kitchenCapacity.overflowPercent.toFixed(1)}%</span></div>
        <div class="kpi"><span class="label">CM mat do vuot bep</span><span class="value">${formatVnd(report.kitchenCapacity.totalCmLossVnd)}</span></div>
      </div>`
    : `<p class="muted">Co che cong suat bep khong ap dung cho dinh dang nay.</p>`;

  reportOutputEl.innerHTML = `
    <p class="muted">Cong ty ${report.companyId} -- Ngay game #${report.dayIndex}</p>
    <div class="kpi-row">
      <div class="kpi"><span class="label">Tong doanh thu</span><span class="value">${formatVnd(report.totalRevenueVnd)}</span></div>
      <div class="kpi"><span class="label">Tong CM (truoc dieu chinh bep)</span><span class="value">${formatVnd(report.totalContributionMarginVnd)}</span></div>
      <div class="kpi"><span class="label">CM sau dieu chinh bep</span><span class="value">${formatVnd(report.totalContributionMarginAfterCapacityLossVnd)}</span></div>
      <div class="kpi"><span class="label">Ty trong Delivery</span><span class="value">${report.deliverySharePercent.toFixed(1)}%</span></div>
    </div>
    <table class="report-table">
      <thead><tr><th>Kenh</th><th>So don</th><th>Doanh thu</th><th>CM</th><th>%CM</th></tr></thead>
      <tbody>${rows}</tbody>
    </table>
    ${kitchenBlock}
  `;
}

function renderAdjustmentMessages(messages) {
  adjustmentMessagesEl.innerHTML = messages.map((m) => `<li>${m}</li>`).join("");
}

function selectedCompany() {
  const id = Number(companySelectEl.value);
  return companies.find((c) => c.companyId === id) ?? null;
}

function updateCompanyInfo() {
  const company = selectedCompany();
  if (!company) {
    companyInfoEl.textContent = "";
    return;
  }
  const lastDayLabel = company.lastRunDayIndex < 0 ? "chua chay ngay nao" : `da chay toi ngay #${company.lastRunDayIndex}`;
  companyInfoEl.textContent = `${lastDayLabel} -- ngay ke tiep se la ngay #${company.nextDayIndex}.`;
}

async function loadCompanies() {
  companies = await fetchCompanies();
  companySelectEl.innerHTML = companies
    .map((c) => `<option value="${c.companyId}">${c.displayName} (${c.format})</option>`)
    .join("");
  updateCompanyInfo();
}

companySelectEl.addEventListener("change", updateCompanyInfo);

advanceFormEl.addEventListener("submit", async (event) => {
  event.preventDefault();
  const company = selectedCompany();
  if (!company) return;

  const totalOrders = Number(document.getElementById("totalOrders").value);
  const deliveryPercent = Number(document.getElementById("deliveryPercent").value);
  const takeawayPercent = Number(document.getElementById("takeawayPercent").value);

  advanceButtonEl.disabled = true;
  advanceButtonEl.textContent = "Dang chay...";
  try {
    const report = await postAdvanceDay(company.companyId, totalOrders, deliveryPercent, takeawayPercent);
    renderAdjustmentMessages(report.adjustmentMessages ?? []);
    renderReport(report);
    renderOrderCubes(report.channels);
    updateCounterColor(report.kitchenCapacity);
    await loadCompanies(); // cap nhat lai "da chay toi ngay X" cho lan sau.
    companySelectEl.value = String(company.companyId);
    updateCompanyInfo();
  } catch (err) {
    reportOutputEl.innerHTML = `<p style="color:#ff5c5c">[LOI] ${err.message}</p>`;
  } finally {
    advanceButtonEl.disabled = false;
    advanceButtonEl.textContent = "Chay 1 ngay";
  }
});

(async function init() {
  try {
    await loadCompanies();
    gatewayStatusEl.textContent = `Da ket noi Gateway (${GATEWAY_URL}) -- ${companies.length} cong ty.`;
  } catch (err) {
    gatewayStatusEl.textContent = `[LOI] Khong goi duoc Gateway tai ${GATEWAY_URL}: ${err.message}. Xem README.md.`;
    gatewayStatusEl.style.color = "#ff5c5c";
  }
})();
