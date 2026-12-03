# Mô tả API Backend Sprint 1

Tài liệu mô tả API đăng nhập, cấp tài khoản, tạo câu hỏi (US01), chọn và sắp xếp câu hỏi thành đề (US05), lưu và mở lại đề nháp để chỉnh sửa (US07). Các request mẫu nằm trong [file HTTP](../test/Online%20Quiz%20and%20Assessment%20System%20Backend.http).

## Danh sách endpoint

| User story | Endpoint | Kết quả thành công |
| --- | --- | --- |
| Đăng nhập | `POST /api/auth/login` | `200 OK`. Trả access token JWT, thời hạn và vai trò của tài khoản. |
| Làm mới phiên | `POST /api/auth/refresh` | `200 OK`. Dùng refresh token để xin access token mới. |
| Cấp tài khoản | `POST /api/users` | `201 Created`. Admin tạo tài khoản Student hoặc Teacher. |
| US01 | `POST /api/questions` | `201 Created`. Trả câu hỏi và các phương án đã lưu. |
| US05 | `GET /api/questions?page=1&pageSize=20` | `200 OK`. Trả ngân hàng câu hỏi của giáo viên, gồm `id`, `type`, `text` cho từng câu. |
| US05, US07 | `POST /api/quizzes` | `201 Created`. Tạo đề ở trạng thái `Draft` và trả đề đã lưu. |
| US07 | `GET /api/quizzes?page=1&pageSize=20` | `200 OK`. Trả các đề nháp của giáo viên theo lần cập nhật gần nhất, gồm `id`, `title`, `status`, `updatedAt`. |
| US07 | `GET /api/quizzes/{id}` | `200 OK`. Trả tiêu đề, trạng thái, câu hỏi và phương án theo thứ tự đã lưu. |
| US05, US07 | `PUT /api/quizzes/{id}` | `200 OK`. Thay tiêu đề và danh sách câu hỏi của đề nháp, trả chi tiết sau khi lưu. |

Hai endpoint danh sách dùng `page` mặc định là `1` và `pageSize` mặc định là `20`. `pageSize` nhận giá trị từ 1 đến 100. Phản hồi phân trang gồm `items`, `page`, `pageSize` và `totalItems`.

## Đăng nhập

`POST /api/auth/login` tiếp nhận thông tin đăng nhập của tài khoản `Student`, `Teacher` hoặc `Admin`. Request dùng `Content-Type: application/json` và không yêu cầu access token.

```json
{
  "username": "teacher01",
  "password": "mat-khau-mau"
}
```

Khi đăng nhập thành công, API trả `200 OK`. Ví dụ phản hồi:

```json
{
  "accessToken": "<jwt>",
  "expiresIn": 3600,
  "role": "Teacher",
  "refreshToken": "<refresh-jwt>",
  "refreshExpiresIn": 604800
}
```

`expiresIn` là thời hạn hiệu lực của token tính bằng giây. Giá trị trên dùng để minh họa. Frontend gửi token trong header `Authorization: Bearer <accessToken>` khi gọi các API có bảo vệ. JWT chứa ID tài khoản trong claim `sub` và vai trò trong claim `role`.

Thiếu `username`, thiếu `password` hoặc body sai định dạng trả `400 Bad Request`. Tên đăng nhập không tồn tại hoặc mật khẩu sai đều trả `401 Unauthorized` với cùng một thông báo.

## Làm mới access token

`POST /api/auth/refresh` nhận JSON bên dưới. Có thể gọi khi access token đã hết hạn. Endpoint xác thực bằng refresh token trong body.

```json
{
  "refreshToken": "<refresh-jwt>"
}
```

API trả `200 OK` với `accessToken`, `expiresIn` và `role`. Frontend tiếp tục giữ refresh token nhận từ lần đăng nhập. Token này dùng được trong `refreshExpiresIn` giây tính từ lúc đăng nhập, mặc định 7 ngày. Gọi API làm mới không gia hạn refresh token. Backend đọc tài khoản hiện tại để lấy vai trò và không lưu refresh token vào database.

Thiếu `refreshToken` hoặc body sai định dạng trả `400 Bad Request`. Token sai chữ ký, sai loại, hết hạn hoặc tài khoản không còn tồn tại trả `401 Unauthorized`. Chỉ access token được dùng trong header `Authorization: Bearer` của các API có bảo vệ.

## Tạo tài khoản

`POST /api/users` yêu cầu header `Authorization: Bearer <accessToken>` của tài khoản có vai trò `Admin`. Request dùng `Content-Type: application/json`.

```json
{
  "username": "teacher01",
  "password": "mat-khau-mau",
  "role": "Teacher",
  "fullName": "Nguyễn Minh An",
  "gender": "Nam"
}
```

Tất cả các trường trong request đều bắt buộc. `role` nhận `Student` hoặc `Teacher`. Backend tự cấp `personCode` duy nhất trên toàn hệ thống với tiền tố `SV` hoặc `GV`, rồi trả mã trong phản hồi. Backend lưu mật khẩu dưới dạng băm.

Khi tạo thành công, API trả `201 Created` cùng thông tin tài khoản:

```json
{
  "id": 2,
  "username": "teacher01",
  "role": "Teacher",
  "personCode": "GV5C8E2A1F90BD",
  "fullName": "Nguyễn Minh An",
  "gender": "Nam"
}
```

API trả `400 Bad Request` khi dữ liệu không hợp lệ, kể cả khi gửi vai trò `Admin`. Token thiếu hoặc không hợp lệ trả `401 Unauthorized`. Tài khoản Student hoặc Teacher gọi endpoint này nhận `403 Forbidden`. Nếu mã vừa sinh bị trùng, backend thử sinh mã khác trước khi trả `409 Conflict`.

## Tạo câu hỏi

```json
{
  "type": "MultipleSelect",
  "text": "Những số nào sau đây là số nguyên tố?",
  "options": [
    { "text": "2", "isCorrect": true },
    { "text": "3", "isCorrect": true },
    { "text": "4", "isCorrect": false }
  ]
}
```

| Loại | Quy tắc theo FR-01 |
| --- | --- |
| `MultipleChoice` | Đúng 4 phương án, trong đó đúng 1 phương án đúng. |
| `MultipleSelect` | Có ít nhất 2 phương án đúng. |
| `TrueFalse` | Có hai phương án `True` và `False`, trong đó đúng 1 phương án đúng. |

Backend kiểm tra số phương án và số đáp án đúng, lưu phương án theo thứ tự trong `options` và ghi câu hỏi cùng các phương án trong một giao dịch.

## Tạo và cập nhật đề nháp

```json
{
  "title": "Kiểm tra chương 1",
  "questionIds": [12, 8, 25]
}
```

`questionIds` chứa ID các câu được chọn từ ngân hàng. Trong ví dụ, câu `12` đứng thứ nhất, câu `8` đứng thứ hai và câu `25` đứng thứ ba. Backend ghi thứ tự này vào `QuizQuestions.Position`. Tiêu đề là bắt buộc và được giới hạn ở 250 ký tự theo schema. Có thể gửi `questionIds: []` để lưu đề nháp chưa có câu hỏi.

Backend từ chối ID trùng, ID không tồn tại hoặc ID ngoài ngân hàng của giáo viên. Khi cập nhật, tiêu đề và danh sách câu hỏi được lưu trong cùng một giao dịch. Đề giữ trạng thái `Draft`.

## Phân quyền và phản hồi lỗi

Các endpoint câu hỏi và đề nháp yêu cầu JWT hợp lệ với vai trò `Teacher`. Backend lấy `OwnerTeacherId` từ claim `sub` và dùng giá trị đó để giới hạn dữ liệu được đọc hoặc sửa.

| Mã HTTP | Trường hợp |
| --- | --- |
| `400 Bad Request` | Dữ liệu đầu vào sai, gồm loại câu hỏi, phương án, tiêu đề, phân trang hoặc danh sách ID câu hỏi. |
| `401 Unauthorized` | Đăng nhập sai thông tin hoặc gọi endpoint có bảo vệ khi token thiếu, không hợp lệ hoặc hết hạn. |
| `403 Forbidden` | Đã xác thực nhưng thiếu vai trò mà endpoint yêu cầu. |
| `404 Not Found` | Đề được yêu cầu không tồn tại hoặc nằm ngoài quyền của giáo viên. |
| `409 Conflict` | Dữ liệu tạo tài khoản xung đột với dữ liệu hiện có. |

Các lỗi dữ liệu trả về `ProblemDetails` kèm thông tin theo trường.
