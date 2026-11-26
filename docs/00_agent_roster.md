# Quy ước agent của dự án (thay thế bản "agent cố định" ngày 2026-11-25)

Chủ dự án quyết định (2026-11-25): **không bắt buộc duy trì một agent cho mỗi vai trò**, vì gọi lại agent cũ phát lại toàn bộ lịch sử và ăn hạn mức. **Được tạo agent mới cho mỗi việc**, với điều kiện ngữ cảnh và yêu cầu liền mạch. Cơ chế liền mạch nằm ở tệp, không nằm trong đầu agent:

- **`docs/00_context_pack.md`**: gói ngữ cảnh duy nhất mọi agent đọc đầu tiên (sản phẩm, bản đồ tài liệu, quyết định đã chốt, tiến độ, cạm bẫy, quy trình). Điều phối viên giữ cho nó đúng.
- **Tệp bàn giao**: `src/CHECKPOINT_*.md`, `src/HANDOFF_*.md`, `src/TEST_REPORT_*.md`, `src/UAT_*.md`, `docs/phase1/06_doi_chieu_*.md`. Agent mới đọc để biết chính xác dừng ở đâu.
- **Tài liệu vai trò có phiên bản + changelog**: nguồn sự thật cho từng lĩnh vực.

## Khi nào dùng agent mới, khi nào gọi lại agent cũ
| Tình huống | Cách làm |
| :--- | :--- |
| Việc mới, độc lập, hoặc agent cũ đã có ngữ cảnh nặng | **Agent mới** (đọc context pack + tệp chỉ định) |
| Việc nhỏ nối tiếp ngay, agent cũ còn nhẹ | Có thể `SendMessage` gọi lại (rẻ hơn) |
| Agent bị ngắt do hạn mức giữa chừng | Gọi lại nếu còn nhẹ; nếu nặng thì agent mới đọc CHECKPOINT |

## Prompt giao việc tối thiểu (điều phối viên dùng)
1. Vai trò + "đọc `docs/00_context_pack.md` trước".
2. Mục tiêu việc này (1–3 câu).
3. Tệp phải đọc / tệp được sửa / tệp KHÔNG được sửa.
4. Tiêu chí hoàn thành đo được + yêu cầu kết thúc (cập nhật tài liệu, HANDOFF, báo cáo ngắn).

## Agent đã chạy (tham khảo, không bắt buộc dùng lại)
Economist `ab1f51aa39c667865` · Giảng viên `a092124c405ceb637` · BA `a2acf0b1a372a307f` · Designer 3D `a7b9fd2efb3385212` · Tester `a3e8d536f4649fe4c` · Playtester `adc010befd121569b` · Tech Lead cũ `a9185b34f1d102261` (VS1.1–1.4, ngữ cảnh nặng) · Tech Lead VS1.5 `a94c65f3b534a27f5` (đang chạy).
