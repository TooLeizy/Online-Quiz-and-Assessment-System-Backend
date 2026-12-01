# Đặc tả thiết kế hệ thống Online Quiz and Assessment System

## 1. Công nghệ và công cụ sử dụng

| Thành phần | Công nghệ và công cụ | Mục đích |
| --- | --- | --- |
| Frontend | React | Xây dựng ứng dụng web một trang (SPA). |
| Điều hướng Frontend | React Router ở chế độ Framework Mode, cấu hình SPA với `ssr: false` | Quản lý route và điều hướng trong trình duyệt. |
| Mã giao diện | HTML, TypeScript và TSX | HTML cung cấp tài liệu web. Các component React được viết bằng TSX. |
| Định kiểu giao diện | Tailwind CSS | Định kiểu và bố trí giao diện. |
| Backend | ASP.NET Core Web API trên .NET 10 | Cung cấp REST API, xử lý nghiệp vụ và truy cập dữ liệu. Phiên bản .NET theo cấu hình `net10.0` của project backend hiện tại. |
| Đặc tả API | OpenAPI | Mô tả các endpoint và hợp đồng dữ liệu giữa Frontend và Backend. |
| Cơ sở dữ liệu | Microsoft SQL Server | Lưu trữ dữ liệu của hệ thống. |
| Môi trường chạy | Docker | Đóng gói và chạy ba dịch vụ trong ba container riêng. |

## 2. Kiến trúc hệ thống

| Dịch vụ | Container | Trách nhiệm |
| --- | --- | --- |
| Frontend | `frontend` | Phục vụ các tệp của SPA. Ứng dụng React chạy trong trình duyệt và gọi REST API của Backend. |
| Backend | `backend` | Cung cấp REST API, kiểm tra yêu cầu, xử lý nghiệp vụ và đọc hoặc ghi dữ liệu trong SQL Server. |
| Cơ sở dữ liệu | `database` | Chạy Microsoft SQL Server và lưu dữ liệu của ứng dụng. |

Mỗi dịch vụ có container và cấu hình chạy riêng. Backend kết nối tới SQL Server qua mạng nội bộ Docker. Frontend dùng địa chỉ API mà trình duyệt truy cập được. Tên container nội bộ được dùng cho kết nối giữa Backend và cơ sở dữ liệu.

```mermaid
flowchart LR
    Browser["Trình duyệt chạy React SPA"]
    Frontend["Container frontend"]
    Backend["Container backend<br/>ASP.NET Core Web API"]
    Database["Container database<br/>Microsoft SQL Server"]
    Frontend -->|Phục vụ tệp SPA| Browser
    Browser <-->|REST API qua HTTP hoặc HTTPS| Backend
    Backend <-->|Đọc và ghi dữ liệu qua mạng Docker| Database
```

## 3. Luồng xử lý cơ bản

1. Trình duyệt tải ứng dụng SPA từ dịch vụ Frontend. React Router quản lý điều hướng giữa các màn hình.
2. Khi người dùng thao tác, ứng dụng React gửi yêu cầu REST API đến Backend. Ví dụ, khi giáo viên mở ngân hàng câu hỏi, Frontend gọi API lấy danh sách câu hỏi.
3. Backend kiểm tra yêu cầu, áp dụng quy tắc nghiệp vụ và truy cập SQL Server khi cần đọc hoặc ghi dữ liệu.
4. Backend trả mã trạng thái HTTP và dữ liệu JSON khi phản hồi có nội dung. Frontend dùng phản hồi để cập nhật giao diện hoặc hiển thị lỗi.
