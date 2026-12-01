# Online Quiz and Assessment System Backend

Backend ASP.NET Core Web API trên .NET 10 cho hệ thống kiểm tra trực tuyến. Sprint 1 cung cấp API đăng nhập, làm mới access token, cấp tài khoản, quản lý ngân hàng câu hỏi và soạn đề nháp. Backend dùng EF Core để truy cập Microsoft SQL Server.

- **Admin** tạo tài khoản Student và Teacher.
- **Teacher** tạo câu hỏi chọn một, chọn nhiều hoặc đúng/sai. Giáo viên có thể chọn và sắp xếp câu hỏi, lưu đề nháp rồi mở lại để chỉnh sửa.
- **Student** có thể đăng nhập. Luồng giao đề, làm bài và chấm điểm thuộc phạm vi các sprint sau.

## Chạy backend độc lập

Bạn cần **.NET 10 SDK** và một instance **Microsoft SQL Server** mà máy chạy backend có thể kết nối. Các bước dưới đây chạy backend mà không cần khởi động Frontend hoặc Docker Compose.

### 1. Chuẩn bị database

Mở và chạy [script khởi tạo SQL Server](database/001-create-online-quiz-and-assessment.sql) bằng SQL Server Management Studio hoặc công cụ hỗ trợ batch `GO`. Script tạo database `OnlineQuizAndAssessment` và các bảng Sprint 1. Nếu database đã có schema 0.2.0, bỏ qua bước chạy script. Với schema cũ, xem phần dữ liệu cũ trong [đặc tả cơ sở dữ liệu](doc/dac-ta-thiet-ke-co-so-du-lieu.md).

### 2. Cấu hình Development

Trong `appsettings.Development.json`, kiểm tra `ConnectionStrings:Default_Connection` trỏ đúng SQL Server và database vừa chuẩn bị. Có thể ghi đè bằng biến môi trường `ConnectionStrings__Default_Connection`.

Mục `Jwt` chứa cấu hình JWT dùng cho Development. Mục `BootstrapAdmin` chứa `Username` và `Password` để tạo Admin khi database chưa có tài khoản này. Backend băm mật khẩu bằng BCrypt trước khi lưu. Nếu Admin đã tồn tại, dùng mật khẩu đã thiết lập trước đó.

### 3. Khởi động

Chạy từ thư mục gốc của backend:

```powershell
dotnet restore
dotnet run --launch-profile http
```

Backend lắng nghe tại **`http://localhost:5173`**. OpenAPI dạng JSON có tại **`http://localhost:5173/openapi/v1.json`** trong Development.

### 4. Gọi thử API

Mở [file request mẫu](test/Online%20Quiz%20and%20Assessment%20System%20Backend.http) trong công cụ hỗ trợ file `.http`. Điền thông tin Admin theo cấu hình và chạy theo thứ tự:

1. Gọi `POST /api/auth/login` để lấy access token của Admin.
2. Gọi `POST /api/users` với token Admin để tạo tài khoản Teacher.
3. Đăng nhập bằng tài khoản Teacher. Dùng access token để tạo câu hỏi và lấy ID thực từ phản hồi.
4. Dùng các ID đó để tạo, mở lại và cập nhật đề nháp. Dùng refresh token với `POST /api/auth/refresh` khi cần access token mới.

## Tổ chức code

`Controllers/` nhận request và trả response. `Services/` xử lý nghiệp vụ. `Repositories/` truy cập SQL Server qua `DbContext` trong `database/`. Model bảng, request body và DTO nằm trong `models/`.

- [Mô tả API Sprint 1](doc/mo-ta-api-sprint-1.md)
- [Đặc tả thiết kế hệ thống](doc/dac-ta-thiet-ke-he-thong.md)
- [Quy tắc viết code backend](doc/agent.md)
- [Lịch sử bàn giao](agent-history/)
