# Mô tả API Backend Sprint 2

Sprint 2 hỗ trợ tạo lớp, thêm học sinh, giao đề có thời hạn và lưu câu trả lời trước khi nộp. Gửi access token trong header `Authorization: Bearer <accessToken>`. Các API Teacher giới hạn dữ liệu theo giáo viên sở hữu. Các API Student giới hạn theo danh sách nhận đề và lượt làm của học sinh.

| US | Endpoint | Body và kết quả |
| --- | --- | --- |
| US22 | `POST /api/classes` | `{"name":"Lớp CNTT 01"}` → `201`, trả `id`, `name`. |
| US22, US08 | `GET /api/classes` | `200`, trả danh sách lớp của giáo viên để hiển thị và chọn khi giao đề. |
| US23 | `GET /api/classes/{classId}/students` | `200`, trả danh sách gồm `fullName`, `studentCode`. |
| US23 | `POST /api/classes/{classId}/students` | `{"studentCode":"SV001"}` → `201`, trả `fullName`, `studentCode` của học sinh vừa thêm. |
| US06 | `PUT /api/quizzes/{quizId}/settings` | Nhận `timeLimitMinutes` và `submissionDeadlineUtc` theo ISO 8601 → `200`, trả chi tiết đề. Hai trường cũng xuất hiện khi gọi `GET /api/quizzes/{quizId}`. |
| US08 | `POST /api/quizzes/{quizId}/assignments` | `{"classId":1}` → `201`, trả `id`, `quizId`, `classId`, `title`, `submissionDeadlineUtc` và `recipientCount`. |
| US09 | `GET /api/student/assignments` | `200`, trả danh sách gồm `id`, `title`, `submissionDeadlineUtc`, `status` của đề được giao. |
| US10 | `POST /api/student/assignments/{assignmentId}/attempt` | `200`, tạo lượt hoặc trả lượt đã có, giữ nguyên thời điểm hết giờ. |
| US10, US11 | `GET /api/student/assignments/{assignmentId}/attempt` | `200`, mở lại lượt cùng các lựa chọn đã lưu. |
| US11 | `PUT /api/student/assignments/{assignmentId}/attempt/answers/{questionId}` | `{"optionIds":[10,11]}` → `204`. Thay toàn bộ lựa chọn của câu. Dùng `[]` để bỏ chọn. |

Student ID là mã sinh viên `Users.PersonCode`. Dữ liệu không hợp lệ trả `400`. Lỗi tên lớp trống có thông báo `Class name is required`. Trùng thành viên trả `409` với thông báo `This student is already in the class`. Nếu mã khớp nhiều tài khoản Student, API trả `409` và giữ nguyên danh sách lớp. Request thiếu token trả `401`, sai vai trò trả `403`, còn đề, lớp hoặc lượt ngoài quyền truy cập trả `404`.

Mỗi lần giao lưu lịch, tiêu đề, câu hỏi, phương án, đáp án đúng và danh sách nhận đề tại thời điểm đó. Học sinh thêm sau sẽ nhận các lần giao tiếp theo. Bản soạn có thể được dùng để giao lại.

Phản hồi lượt làm gồm `id`, `assignmentId`, `title`, `expiresAtUtc`, `serverTimeUtc`, `status` và `questions`. Mỗi câu có `id`, `type`, `text`, `options` (từng phương án gồm `id` và `text`) và `optionIds` đã chọn. Dùng ID trong phản hồi lượt làm khi lưu đáp án. Frontend tính thời gian còn lại từ hai mốc UTC và tuần tự hóa các request ghi của cùng một câu. Trạng thái danh sách là `NotStarted`, `InProgress` hoặc `Expired`. API trả `409` khi bắt đầu sau hạn hoặc ghi đáp án vào lượt đã hết giờ.

Lấy `personCode` do API tạo tài khoản Student trả về để điền vào `studentCode` trong [request mẫu Sprint 2](../test/sprint-2.http).
