# Mô tả API Sprint phụ

| US | Phương thức và đường dẫn | Vai trò | Kết quả |
| --- | --- | --- | --- |
| SP-US01 | `GET /api/users/me` | Teacher, Student | `200` với `id`, `username`, `fullName`, `role`, `personCode` và `gender` của tài khoản hiện tại. |
| SP-US02 | `GET /api/admin/classes` | Admin | Danh sách lớp với `id`, `name`, `teacherId` và `teacherName`. |
| SP-US02 | `GET /api/admin/teachers` | Admin | Danh sách giáo viên với mã ở `personCode`. |
| SP-US02 | `GET /api/admin/students` | Admin | Danh sách học sinh với mã ở `personCode`. |
| SP-US03 | `POST /api/classes/{classId}/students/import` | Teacher sở hữu lớp | `200` với tổng hợp nhập và kết quả theo từng dòng. |

Ba danh sách Admin nhận `page` và `pageSize`, mặc định là 1 và 20, và trả `items`, `page`, `pageSize`, `totalItems`. Kết quả rỗng có `items: []`.

## Nhập học sinh

Gửi `multipart/form-data` với trường `file` chứa tệp `.xlsx` tối đa 5 MB, tối đa 500 dòng dữ liệu. Dòng 1 của trang tính đầu tiên chứa tiêu đề `studentCode`. Mỗi dòng sau chứa mã đã cấp cho một học sinh.

Phản hồi gồm `addedCount`, `skippedCount`, `errorCount` và `rows`. Mỗi dòng có `rowNumber`, `studentCode`, `status` và `message`. Trạng thái `Added` nghĩa là đã thêm, `Skipped` nghĩa là học sinh đã có trong lớp hoặc trùng trong tệp, còn `Error` nghĩa là mã trống, không tồn tại hoặc không xác định duy nhất một học sinh.

Tệp hỏng, sai định dạng hoặc thiếu tiêu đề trả `400` trước khi cập nhật lớp. Lớp không tồn tại hoặc thuộc giáo viên khác trả `404`. Tài khoản sai vai trò nhận `403`. API nhập thủ công vẫn sử dụng đường dẫn Sprint 2.

Xem [request mẫu](../test/sprint-phu.http).
