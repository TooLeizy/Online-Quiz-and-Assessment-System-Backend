# Bàn giao Backend Sprint phụ

Ghi lúc 2026-12-15 21:47 +07:00.

- SP-US01 thêm API hồ sơ hiện tại cho Giáo viên và Học sinh, trả mã tài khoản từ PersonCode.
- SP-US02 thêm ba danh sách phân trang riêng cho Admin gồm lớp, giáo viên và học sinh.
- SP-US03 tải lên XLSX với cột studentCode trên trang tính đầu tiên. Nhập mã hợp lệ và trả kết quả cho từng dòng. Giới hạn 5 MB và 500 dòng.
- Không đổi schema. Build và kiểm tra nghiệp vụ bằng SQLite đã qua. Kiểm thử HTTP trên SQL Server và kết nối giao diện nằm ngoài lần kiểm tra này.
- Xem [mô tả API](../doc/mo-ta-api-sprint-phu.md) và [request mẫu](../test/sprint-phu.http).
