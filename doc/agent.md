# Quy tắc viết code backend

Áp dụng các quy tắc dưới đây khi tạo hoặc sửa code backend ASP.NET Core của dự án.

## Kiến trúc và chiều gọi

```text
HTTP → Controller → Service → Repository → Microsoft SQL Server
```

Mỗi tầng chỉ gọi tầng kế tiếp theo sơ đồ. Controller gọi Service. Service gọi Repository khi cần đọc hoặc ghi dữ liệu. Repository là tầng duy nhất được truy cập cơ sở dữ liệu. Các tầng dưới không gọi ngược lên tầng trên.

## Cấu trúc thư mục

| Thư mục | Trách nhiệm |
| --- | --- |
| `Controllers/` | Khai báo endpoint, nhận request, gọi Service và chuyển kết quả xử lý thành HTTP response. |
| `Services/` | Xử lý nghiệp vụ, kiểm tra quy tắc nghiệp vụ và điều phối các thao tác đọc hoặc ghi qua Repository. |
| `Repositories/` | Thực hiện truy vấn, ghi dữ liệu và quản lý giao dịch SQL Server cho các thao tác được Service yêu cầu. |
| `database/` | Chứa lớp `DbContext` và cấu hình ánh xạ cơ sở dữ liệu. |
| `models/datas/` | Chứa các lớp dữ liệu dùng chung và các model ánh xạ tới bảng cơ sở dữ liệu. |
| `models/requests/` | Chứa các lớp định nghĩa request body mà Controller nhận. Tạo lớp khi endpoint cần một kiểu dữ liệu riêng cho body. |
| `models/dtos/` | Chứa các lớp DTO dùng để truyền dữ liệu giữa các tầng khi cần một cấu trúc dữ liệu trung gian riêng. |

## Ranh giới trách nhiệm

- **Controller** nhận và bind dữ liệu HTTP, chuyển dữ liệu cần thiết cho Service rồi trả mã trạng thái và nội dung phản hồi. Controller không chứa logic nghiệp vụ và không gọi Repository hay cơ sở dữ liệu.
- **Service** xử lý các quy tắc nghiệp vụ, chẳng hạn kiểm tra số phương án đúng theo loại câu hỏi. Mọi thao tác đọc hoặc ghi đều đi qua Repository. Service không dùng trực tiếp `DbContext`, kết nối SQL hoặc câu lệnh SQL.
- **Repository** đóng gói truy cập SQL Server. Các truy vấn và thao tác lưu phải được thực thi trong Repository trước khi trả kết quả để Service sử dụng. Repository không xử lý HTTP và không quyết định quy tắc nghiệp vụ.
- **DbContext** được định nghĩa trong `database/`. Chỉ Repository sử dụng `DbContext` để truy vấn hoặc ghi dữ liệu trong luồng xử lý request.
- **Model, request và DTO** được đặt theo mục đích sử dụng. Đặt lớp ánh xạ bảng trong `models/datas/`, hợp đồng request body trong `models/requests/`, và lớp truyền dữ liệu trung gian trong `models/dtos/`. Chỉ tạo lớp request hoặc DTO riêng khi luồng xử lý cần đến.
- **Cấu hình ứng dụng** đăng ký các dependency trong `Program.cs`. Khi thêm endpoint, nối Controller, Service và Repository qua dependency injection theo nhu cầu của luồng xử lý.

## Cấu hình theo môi trường

- Backend dùng hai môi trường chạy `Development` (dev) và `Production` (product). Khi chạy và phát triển trên máy local, đặt `ASPNETCORE_ENVIRONMENT=Development`. Khi triển khai, đặt `ASPNETCORE_ENVIRONMENT=Production`.
- Đặt cấu hình dùng chung, không nhạy cảm trong `appsettings.json`. Đặt cấu hình riêng cho dev trong `appsettings.Development.json`. Khi chạy ở Production, có thể dùng `appsettings.Production.json` cho cấu hình riêng không nhạy cảm.
- Nạp chuỗi kết nối có thông tin xác thực, mật khẩu, khóa API và các bí mật khác qua biến môi trường. Các file `appsettings*.json` và mã nguồn không chứa giá trị bí mật.
- Đọc cấu hình qua `IConfiguration` hoặc `builder.Configuration` tại nơi đăng ký dependency. Dùng cơ chế nạp cấu hình mặc định của ASP.NET Core để chọn file theo môi trường chạy và ưu tiên biến môi trường hơn giá trị trong file JSON.
- Với khóa cấu hình lồng nhau, dùng dấu gạch dưới kép trong tên biến môi trường. Ví dụ, `ConnectionStrings__DefaultConnection` ánh xạ tới `ConnectionStrings:DefaultConnection`, có thể đọc bằng `configuration.GetConnectionString("DefaultConnection")`.

## Ví dụ tạo câu hỏi

1. Controller nhận `POST /api/questions` và chuyển dữ liệu yêu cầu cho Service.
2. Service kiểm tra loại câu hỏi, danh sách phương án và số đáp án đúng, sau đó yêu cầu Repository lưu.
3. Repository ghi câu hỏi cùng các phương án trong một giao dịch và trả kết quả cho Service.
4. Controller nhận kết quả từ Service và trả phản hồi HTTP.
