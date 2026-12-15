# QuizSpace Postman Collection

Bộ Postman Collection kiểm thử đầy đủ cho dự án Online Quiz and Assessment System (52 request).

## Tệp

- `QuizSpace.postman_collection.json` – collection chính, gồm 7 thư mục:
  1. Auth & Accounts
  2. Topics & Questions
  3. Classes, Quizzes & Assignments
  4. Student Attempt & Submission
  5. Teacher Results & Analytics
  6. Admin Directory
  7. Frontend Route Smoke
- `QuizSpace.postman_environment.json` – environment `QuizSpace Local` (địa chỉ backend, frontend, tài khoản mặc định).

## Cách import

1. Mở Postman → **Import**.
2. Chọn cả hai tệp `QuizSpace.postman_collection.json` và `QuizSpace.postman_environment.json`.
3. Chọn environment **QuizSpace Local** ở góc trên bên phải.
4. Khởi động backend tại `http://localhost:5173` (và frontend tại `http://localhost:5174` nếu chạy thư mục Frontend Route Smoke).
5. Mở collection → **Run** để chạy toàn bộ theo thứ tự. Các script sẽ tự động lưu token và ID vào biến collection.

## Biến và tài khoản mặc định

| Biến | Giá trị mặc định | Ghi chú |
| --- | --- | --- |
| `baseUrl` | `http://localhost:5173` | Backend API |
| `frontendUrl` | `http://localhost:5174` | Frontend dev server |
| `adminUsername` / `adminPassword` | `admin` / `admin` | Tài khoản bootstrap trong `appsettings.Development.json` |
| `teacherUsername` | `teacher_pm_<runTag>` | Tự sinh khi chạy collection |
| `teacherPassword` | `Password123!` | |
| `studentUsername` | `student_pm_<runTag>` | Tự sinh khi chạy collection |
| `studentPassword` | `Password123!` | |

Các biến `adminToken`, `teacherToken`, `studentToken`, `topicId`, `questionId1..3`, `classId`, `quizId`, `assignmentId`, `attemptQuestionId1..3`, `attemptOptionId1..3`... được tự động điền từ response.

> Lưu ý: nếu chạy lại collection trên cùng database, các tài khoản `teacher_pm_*` / `student_pm_*` mới sẽ được tạo tự động vì `runTag` thay đổi theo thời gian. Có thể xóa giá trị biến `runTag` trong collection để sinh tag mới.

## Một số input mẫu để test thủ công

### 1. Đăng nhập Admin

`POST {{baseUrl}}/api/auth/login`

```json
{
  "username": "admin",
  "password": "admin"
}
```

### 2. Tạo tài khoản Teacher / Student

`POST {{baseUrl}}/api/users` – header `Authorization: Bearer {{adminToken}}`

```json
{
  "username": "teacher01",
  "password": "Password123!",
  "role": "Teacher",
  "fullName": "Nguyễn Văn Giáo",
  "gender": "Nam"
}
```

```json
{
  "username": "student01",
  "password": "Password123!",
  "role": "Student",
  "fullName": "Trần Thị Học",
  "gender": "Nữ"
}
```

### 3. Tạo câu hỏi

`POST {{baseUrl}}/api/questions` – header `Authorization: Bearer {{teacherToken}}`

**MultipleChoice** – đúng 4 đáp án, 1 đáp án đúng:

```json
{
  "type": "MultipleChoice",
  "text": "2 + 2 bằng bao nhiêu?",
  "options": [
    { "text": "4", "isCorrect": true },
    { "text": "3", "isCorrect": false },
    { "text": "5", "isCorrect": false },
    { "text": "6", "isCorrect": false }
  ]
}
```

**MultipleSelect** – ít nhất 2 đáp án đúng:

```json
{
  "type": "MultipleSelect",
  "text": "Những hình nào sau đây có bốn cạnh bằng nhau?",
  "options": [
    { "text": "Hình vuông", "isCorrect": true },
    { "text": "Hình thoi", "isCorrect": true },
    { "text": "Hình chữ nhật", "isCorrect": false },
    { "text": "Hình tam giác", "isCorrect": false }
  ]
}
```

**TrueFalse** – 2 đáp án True/False, 1 đáp án đúng:

```json
{
  "type": "TrueFalse",
  "text": "Trái Đất quay quanh Mặt Trời.",
  "options": [
    { "text": "True", "isCorrect": true },
    { "text": "False", "isCorrect": false }
  ]
}
```

**Trường hợp không hợp lệ (mong đợi 400):**

```json
{
  "type": "MultipleChoice",
  "text": "Câu hỏi không hợp lệ",
  "options": [
    { "text": "A", "isCorrect": false },
    { "text": "B", "isCorrect": false },
    { "text": "C", "isCorrect": false },
    { "text": "D", "isCorrect": false }
  ]
}
```

### 4. Tạo bài kiểm tra, cấu hình và giao bài

`POST {{baseUrl}}/api/quizzes`

```json
{
  "title": "Bài kiểm tra chương 1",
  "questionIds": [1, 2, 3]
}
```

`PUT {{baseUrl}}/api/quizzes/1/settings`

```json
{
  "timeLimitMinutes": 30,
  "submissionDeadlineUtc": "2099-01-01T12:00:00Z"
}
```

`POST {{baseUrl}}/api/quizzes/1/assignments`

```json
{
  "classId": 1
}
```

### 5. Học sinh làm bài và nộp bài

- `POST {{baseUrl}}/api/student/assignments/1/attempt` – bắt đầu làm bài, trả về `questions[].id` và `questions[].options[].id`.
- `PUT {{baseUrl}}/api/student/assignments/1/attempt/answers/1` – lưu đáp án:

```json
{
  "optionIds": [1]
}
```

- `POST {{baseUrl}}/api/student/assignments/1/attempt/submit` – nộp bài, trả về `submissionId` và `submittedAtUtc`.
- `GET {{baseUrl}}/api/student/assignments/1/result` – trước khi công bố trả về `PendingRelease`.
- `PUT {{baseUrl}}/api/assignments/1/results/release` – giáo viên công bố điểm.
- `GET {{baseUrl}}/api/assignments/1/results` – bảng điểm giáo viên.
- `GET {{baseUrl}}/api/assignments/1/analytics` – điểm trung bình, phân bố điểm và tỷ lệ trả lời đúng từng câu.
