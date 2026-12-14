# Mô tả API Sprint 4

Tất cả API dưới đây yêu cầu access token Teacher. Giáo viên chỉ truy cập câu hỏi, chủ đề và lần giao đề của mình.

| Endpoint | Hành vi |
| --- | --- |
| `GET /api/question-topics` | Trả các chủ đề của giáo viên, gồm `id` và `name`. |
| `POST /api/question-topics` | Nhận `{"name":"Phân số"}`, trả `201`. Tên sau khi cắt khoảng trắng dài 1–150 ký tự. Tên trùng trong ngân hàng của cùng giáo viên trả `409`. |
| `GET /api/questions/{id}` | Trả nội dung, loại câu hỏi, phương án, đáp án đúng và `topicId`. |
| `PUT /api/questions/{id}` | Nhận toàn bộ `type`, `text`, `options` và `topicId` tùy chọn. Trả `200` với câu đã cập nhật. |
| `POST /api/questions` | Hỗ trợ thêm `topicId` tùy chọn khi tạo. |
| `GET /api/questions?keyword=phan&page=1&pageSize=20&topicId=1` | Hỗ trợ lọc theo chuỗi con trong nội dung và theo chủ đề. Khi có cả hai bộ lọc, kết quả khớp cả hai. Phản hồi giữ cấu trúc phân trang. |

Gửi `topicId: null` hoặc bỏ trường này khi cập nhật để bỏ gán. Chủ đề ngoài ngân hàng trả `400`. ID câu hỏi được giữ khi sửa. Các lần giao đề cũ tiếp tục dùng bản chụp đã lưu.

## Báo cáo lần giao đề

`GET /api/assignments/{assignmentId}/analytics` trả `assignmentId`, `submissionCount`, `averageScore`, `scoreDistribution` và `questions`. Mỗi mục phân bố gồm `score` và `count`. Mỗi câu gồm `questionId`, `position`, `text`, `correctCount` và `correctResponsePercentage`.

Mẫu số tỷ lệ đúng gồm mọi bài đã nộp, kể cả bài bỏ trống câu. Khi chưa có bài nộp, điểm trung bình và tỷ lệ đúng là `null`, phân bố là `[]`. API trả `404` với lần giao không tồn tại hoặc nằm ngoài quyền của giáo viên.

Xem [request mẫu](../test/sprint-4.http).
