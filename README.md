# Online Quiz and Assessment System Backend

Backend ASP.NET Core Web API trên .NET 10 cho hệ thống kiểm tra trực tuyến. Sprint 1 cung cấp API đăng nhập, làm mới access token, cấp tài khoản, quản lý ngân hàng câu hỏi và soạn đề nháp. Backend dùng EF Core để truy cập Microsoft SQL Server.

- **Admin** tạo tài khoản Student và Teacher.
- **Teacher** tạo câu hỏi chọn một, chọn nhiều hoặc đúng/sai. Giáo viên có thể chọn và sắp xếp câu hỏi, lưu đề nháp rồi mở lại để chỉnh sửa.
- **Student** có thể đăng nhập. Luồng giao đề, làm bài và chấm điểm thuộc phạm vi các sprint sau.

## Chạy backend độc lập

Bạn cần **.NET 10 SDK** và một instance **Microsoft SQL Server** mà máy chạy backend có thể kết nối. Các bước dưới đây chạy backend mà không cần khởi động Frontend hoặc Docker Compose.

### 1. Cấu hình Development

Trong `appsettings.Development.json`, kiểm tra `ConnectionStrings:Default_Connection` trỏ đúng instance SQL Server và database đích, mặc định là `OnlineQuizAndAssessment`. Có thể ghi đè bằng biến môi trường `ConnectionStrings__Default_Connection`.

Mục `Jwt` chứa cấu hình JWT dùng cho Development. Mục `BootstrapAdmin` chứa `Username` và `Password` để tạo Admin khi database chưa có tài khoản này. Backend băm mật khẩu bằng BCrypt trước khi lưu. Nếu Admin đã tồn tại, dùng mật khẩu đã thiết lập trước đó.

### 2. Chuẩn bị database bằng EF Core Migrations

Từ Sprint 2, thay đổi schema bằng cách sửa model trong `models/datas/` và cấu hình ánh xạ trong `database/QuizDbContext.cs`. Sau đó dùng EF Core Tools để tạo và áp dụng migration.

Chạy từ thư mục gốc của backend. Nếu máy chưa có lệnh `dotnet ef`, cài công cụ với `dotnet tool install --global dotnet-ef --version 10.0.13`. Dùng phiên bản công cụ tương ứng với phiên bản EF Core trong project.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet restore
dotnet ef migrations list --context QuizDbContext
```

Nếu project chưa có migration và database đích chưa có các bảng ứng dụng, tạo migration đầu tiên:

```powershell
dotnet ef migrations add InitialCreate --context QuizDbContext
```

Kiểm tra migration vừa tạo. Khi đã có chuỗi migration phù hợp với database đích, áp dụng các migration còn thiếu:

```powershell
dotnet ef database update --context QuizDbContext
```

**Database Sprint 1 đã tạo trước khi dùng EF Core:** Nếu cần giữ dữ liệu, thiết lập baseline migration khớp schema Sprint 1 và ghi nhận baseline cho database đó trước khi tạo và áp dụng migration Sprint 2. Migration đầu tiên tạo từ model hiện tại sẽ chứa lệnh tạo cả các bảng Sprint 1, nên chỉ chạy trực tiếp trên database đích chưa có các bảng ứng dụng.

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
