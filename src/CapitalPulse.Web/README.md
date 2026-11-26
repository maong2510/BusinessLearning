# CAPITAL PULSE 3D — Web Client (tối thiểu, Brief #08)

Nguồn: `docs/phase1/00h_brief_platform_web_first.md` (Scope Change Brief #08, Platform mục tiêu:
Web trước, Mobile sau) + `docs/phase1/04_technical_architecture_spec.md` v0.10 §1.3b (đánh giá lại
D-01, chọn Three.js qua CDN, DEC-098..102).

Đây là **client web tối thiểu, THẬT** — gọi `CapitalPulse.Gateway` (HTTP REST thật), hiển thị 1 cảnh
3D đơn giản bằng [Three.js](https://threejs.org/) (qua CDN, **không npm/build tooling**). Mục tiêu
đúng tinh thần bàn giao: "chạy thật, nối Sim Core thật", không cần đồ họa đẹp/hoàn chỉnh.

## Kiến trúc (Dependency Rule, SKILL.md §1)

Đây là lớp **Presentation**, giống `CapitalPulse.Demo` (console) nhưng đổi hình thức sang trang web.
**Không tự tính CM/doanh thu/Omega** ở đây — mọi số liệu hiển thị là JSON đọc THẬT từ
`CapitalPulse.Gateway` (mà Gateway lại đọc THẬT từ Postgres qua `CapitalPulse.Presentation.Shared`/
`CapitalPulse.Sim`). File `app.js` chỉ: gọi `fetch()`, định dạng/vẽ lại HTML, và vẽ cảnh 3D phản ánh
đúng dữ liệu đã nhận (màu/số lượng khối).

## Yêu cầu trước khi chạy

1. Postgres local đang chạy + `src/.env.local` đúng thông tin (xem `src/README.md` mục "KHÔNG BAO
   GIỜ commit `src/.env.local`").
2. `CapitalPulse.Gateway` đang chạy (xem bước 1 dưới) — web client KHÔNG tự chạy được nếu Gateway
   chưa lên.
3. Một trình duyệt hiện đại (Chrome/Edge/Firefox bản mới) — trang dùng ES module
   (`<script type="module">`) + `importmap`, cần browser hỗ trợ (hầu hết browser desktop/mobile hiện
   đại từ ~2021 trở đi đều hỗ trợ).
4. **KHÔNG mở trực tiếp `index.html` bằng double-click (`file://...`)** — hầu hết browser (đặc biệt
   Chrome) chặn ES module load qua giao thức `file://` vì lý do CORS. Phải serve qua 1 HTTP server
   tĩnh (xem bước 2 dưới).

## Cách chạy (2 terminal)

### Terminal 1 — chạy Gateway

```bash
cd src
dotnet run --project CapitalPulse.Gateway/CapitalPulse.Gateway.csproj
```

Đợi tới khi thấy dòng `Now listening on: http://localhost:5080`. Gateway mặc định lắng nghe
`http://localhost:5080` (đổi port qua biến môi trường `CAPITALPULSE_GATEWAY_PORT` nếu 5080 đã bị
chiếm).

### Terminal 2 — serve trang web tĩnh

Chọn 1 trong các cách sau (bất kỳ static file server đơn giản nào cũng được — trang chỉ gồm 3 file
tĩnh `index.html`/`styles.css`/`app.js`):

```bash
# Nếu máy có Python 3:
cd src/CapitalPulse.Web
python -m http.server 8000

# Nếu máy có Node.js (qua npx, không cần cài gì thêm):
cd src/CapitalPulse.Web
npx --yes serve -l 8000

# Nếu máy chỉ có .NET (không có Python/Node) — dùng 1 ASP.NET Core static server tối thiểu, viết
# nhanh 1 file Program.cs riêng (3 dòng UseStaticFiles) trong 1 project .NET bất kỳ với
# WebRootPath trỏ vào thư mục này — xem ví dụ đã tự kiểm chứng trong quá trình phát triển (không
# commit vào repo, chỉ để xác nhận file serve đúng content-type).
```

Sau đó mở trình duyệt tới `http://localhost:8000` (hoặc port bạn chọn).

Nếu Gateway KHÔNG chạy ở port mặc định 5080, mở trang với query string:
`http://localhost:8000/?gateway=http://localhost:<port_khac>`.

## Những gì sẽ thấy (mô tả bằng lời — xem mục "Hạn chế đã biết" dưới)

1. **Góc trên:** tiêu đề "CAPITAL PULSE 3D — Web Client" + 1 dòng trạng thái kết nối Gateway (màu đỏ
   nếu lỗi, kèm thông báo lỗi cụ thể).
2. **Cột trái (khung "1. Chọn công ty"/"2. Nhập đơn hàng hôm nay"):** 1 dropdown chọn giữa "Lẩu Hà
   Nội" và "Ăn vặt Hà Nội", 1 dòng chữ xám cho biết công ty đã chạy tới ngày bao nhiêu, và 1 form 3
   ô số (Số đơn hôm nay / %Delivery / %Takeaway) + nút "Chạy 1 ngày".
3. **Phần giữa (khung "3. Cảnh 3D"):** 1 ô nền đen chứa cảnh 3D xoay chậm, gồm:
   - 1 khối hộp lớn ở trung tâm — đại diện "quầy bếp", màu **xám** khi chưa chạy ngày nào, chuyển
     **xanh** nếu Omega=0% (không tranh chấp công suất), **cam** nếu 0%<Omega≤50%, **đỏ** nếu
     Omega>50% (ngay sau khi bấm "Chạy 1 ngày").
   - Nhiều khối hộp nhỏ xếp thành 3 hàng xung quanh quầy bếp — mỗi khối là 1 đơn hàng, màu theo kênh
     (xanh dương=Dine-in, vàng=Takeaway, tím=Delivery); số khối = số đơn thật của kênh đó (giới hạn
     hiển thị tối đa 40 khối/kênh để không bị chậm, số liệu báo cáo vẫn là số THẬT không bị cắt).
   - Toàn cảnh xoay chậm liên tục (hiệu ứng "sống động" tối thiểu, không ảnh hưởng số liệu).
4. **Khung "4. Kết quả ngày vừa chạy":** sau khi bấm "Chạy 1 ngày", hiện 1 bảng số liệu gồm 4 ô KPI
   (Tổng doanh thu / Tổng CM trước điều chỉnh bếp / CM sau điều chỉnh bếp / Tỷ trọng Delivery), 1 bảng
   3 dòng theo kênh (Dine-in/Takeaway/Delivery: số đơn/doanh thu/CM/%CM), và nếu có tranh chấp công
   suất bếp: 1 khối hiển thị `rho`/`Omega`/CM mất do vượt bếp.
5. Nếu nhập `%Delivery`/`%Takeaway` vượt khoảng hợp lệ (ví dụ 120%), 1 danh sách cảnh báo màu cam
   xuất hiện ngay dưới form, giải thích rõ giá trị đã bị điều chỉnh về bao nhiêu (giống hành vi
   `CapitalPulse.Demo` console đã làm).

## Hạn chế đã biết (quan trọng — đọc trước khi coi là "đã xong")

- **Môi trường phát triển trang này KHÔNG có browser GUI** — mọi xác nhận "chạy thật" ở đây dừng ở
  mức: (1) HTML/CSS/JS serve đúng qua static server thật (xác nhận bằng `curl`, đúng content-type
  `text/html`/`text/css`/`text/javascript`); (2) CDN Three.js (`unpkg.com/three@0.169.0`) trả về
  HTTP 200; (3) Gateway trả đúng JSON qua CORS khi giả lập request có header `Origin` khác (mô phỏng
  đúng tình huống web client thật gọi cross-origin); (4) đọc kỹ `app.js` xác nhận cú pháp/logic
  fetch/render đúng, không có lỗi cú pháp rõ ràng. **CHƯA có bước nào tự "nhìn thấy" cảnh 3D render
  đúng/đẹp trong 1 browser thật** — đây là hạn chế THẬT của môi trường tạo ra code này, không phải
  điểm đã kiểm chứng. Chủ dự án/Tester cần tự mở trình duyệt theo hướng dẫn trên để xác nhận lần đầu.
- Nếu trang 3D không hiện gì (màn hình đen trống hoàn toàn), khả năng cao nhất: (a) Gateway chưa chạy
  hoặc chạy sai port — kiểm tra dòng trạng thái Gateway ở đầu trang; (b) mở trang qua `file://` thay
  vì qua static server — mở Console của browser (F12) để xem lỗi CORS/module cụ thể.
- Giới hạn hiển thị `MAX_CUBES_PER_CHANNEL=40` trong `app.js` — nếu nhập số đơn rất lớn (ví dụ 500),
  cảnh 3D chỉ vẽ tối đa 40 khối/kênh (để không bị chậm), nhưng **số liệu báo cáo ở khung 4 vẫn là số
  THẬT, không bị cắt**.
- Không có routing/nhiều trang, không có state lưu lại giữa lần tải lại trang (refresh mất lựa chọn
  hiện tại, nhưng không mất dữ liệu — dữ liệu luôn ở Postgres qua Gateway).
