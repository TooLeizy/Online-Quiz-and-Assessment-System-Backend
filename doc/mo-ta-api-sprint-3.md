# Mô tả API Sprint 3

Dùng access token trong header `Authorization: Bearer <accessToken>`. Các endpoint dưới đây dùng ID lần giao đề, lấy từ phản hồi giao đề hoặc danh sách đề của học sinh.

| Vai trò | Endpoint | Phản hồi thành công |
| --- | --- | --- |
| Student | `POST /api/student/assignments/{assignmentId}/attempt/submit` | `200` với `submissionId` và `submittedAtUtc`. Request không cần body. Dùng các đáp án đã lưu. |
| Teacher | `GET /api/assignments?page=1&pageSize=20` | `200` với lịch sử giao đề của giáo viên, phân trang và sắp xếp từ mới đến cũ. |
| Teacher | `GET /api/assignments/{assignmentId}/results` | `200` với `assignmentId`, `scoresReleasedAtUtc`, `submittedCount`, `assignedCount` và `students`. |
| Teacher | `PUT /api/assignments/{assignmentId}/results/release` | `200` với `scoresReleasedAtUtc`. Request không cần body. |
| Student | `GET /api/student/assignments/{assignmentId}/result` | `200` với `status`, `score` và `maxScore`. |

Học sinh chỉ nộp một lần cho mỗi lần giao. Nộp lại trả cùng xác nhận đã lưu. Lần nộp đầu tiên sau khi hết giờ trả `409`. Sau khi nộp, lượt làm có trạng thái `Submitted` và request lưu đáp án trả `409`.

Lịch sử giao đề trả `items`, `page`, `pageSize` và `totalItems`. Mỗi mục có `assignmentId`, `quizId`, `title`, `classId`, `className`, `publishedAtUtc`, `submissionDeadlineUtc` và `scoresReleasedAtUtc`. Thời điểm công bố bằng `null` khi chưa công bố. Dùng `assignmentId` để mở bảng điểm tương ứng. `pageSize` hợp lệ từ 1 đến 100.

Danh sách giáo viên gồm `studentId`, `fullName`, `score` và `maxScore` cho từng học sinh đã được giao. `score: null` nghĩa là chưa nộp. `score: 0` nghĩa là đã nộp và được 0 điểm. Chỉ giáo viên giao đề được xem và công bố kết quả. Công bố lại giữ nguyên thời điểm công bố.

Với học sinh, `NotSubmitted` nghĩa là chưa nộp, `PendingRelease` nghĩa là đã nộp và đang chờ công bố. Hai trạng thái này có `score` và `maxScore` bằng `null`. `Released` trả điểm đã lưu. Điểm của lượt nộp hợp lệ sau khi công bố hiển thị ngay sau khi chấm. API trả `404` nếu dữ liệu không tồn tại hoặc nằm ngoài quyền của người gọi.

[Xem các request mẫu](../test/sprint-3.http).
