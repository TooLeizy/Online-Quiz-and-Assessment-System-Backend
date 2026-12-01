# Cổng HTTP cho Backend Development

**Ghi lúc 02:58 ngày 30/11/2026 (UTC+07:00).** Tiếp theo [bản bàn giao Backend Sprint 1](./2026-11-30-0256-sprint-1-backend.md).

- Backend Development dùng `http://localhost:5173` làm địa chỉ chạy mặc định. `Properties/launchSettings.json` giữ profile `http`. `appsettings.Development.json` đặt cùng địa chỉ cho trường hợp chạy ở Development mà không dùng launch profile.
- Development phục vụ HTTP trực tiếp. Middleware chuyển hướng HTTPS vẫn áp dụng ở các môi trường khác.
- File request mẫu trong `test/` đã trỏ đến cổng mới. Nếu chạy Frontend đồng thời trên cùng máy, cần dùng cổng khác cho Frontend và cấu hình origin tương ứng trong `Cors:AllowedOrigins`.
