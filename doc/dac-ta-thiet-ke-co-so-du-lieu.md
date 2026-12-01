# Đặc tả thiết kế cơ sở dữ liệu

Cơ sở dữ liệu của Online Quiz and Assessment System sử dụng Microsoft SQL Server. Tài liệu ghi thiết kế ban đầu và các thay đổi schema theo từng phiên bản.

## Lịch sử phiên bản

| Phiên bản | Cập nhật (UTC+07:00) | Phạm vi | Tóm tắt |
| --- | --- | --- | --- |
| [0.1.0](#phiên-bản-010) | 2026-11-30 00:08 | Sprint 1 · US01, US05, US07 | Thiết kế ban đầu cho ngân hàng câu hỏi và đề nháp. |
| [0.2.0](#phiên-bản-020) | 2026-11-30 01:22 | Sprint 1 · Đăng nhập, phân quyền và FR-01 cập nhật | Thêm tài khoản, liên kết giáo viên sở hữu và hỗ trợ câu hỏi nhiều đáp án đúng. |

### Cách ghi thay đổi

Giữ nguyên nội dung các phiên bản đã ghi. Khi thay đổi schema, thêm một dòng vào bảng lịch sử và một mục phiên bản mới ở cuối tài liệu. Phiên bản mới chỉ mô tả phần thay đổi so với phiên bản ngay trước đó. Đọc các mục theo thứ tự phiên bản để xác định schema hiện hành.

Trong mục mới, ghi tên đối tượng và thao tác thêm, sửa, đổi tên hoặc xóa. Với cột hoặc ràng buộc thay đổi, ghi rõ định nghĩa trước và sau. Nếu có migration, ghi tên hoặc đường dẫn migration và cách xử lý dữ liệu cũ khi thay đổi ảnh hưởng đến dữ liệu đã lưu.

## Phiên bản 0.1.0

Bản thiết kế Sprint 1 dựa trên FR-01, FR-05 và FR-07 trong [tài liệu yêu cầu](./tổng%20hợp%20báo%20cáo%20ict.docx). Phạm vi gồm tạo câu hỏi và đáp án đúng, chọn và sắp xếp câu hỏi thành đề, lưu và mở lại đề nháp.

### Các bảng được thêm

| Bảng | Cột | Trách nhiệm |
| --- | --- | --- |
| `Questions` | `Id`, `OwnerTeacherId`, `Type`, `Text`, `CreatedAt` | Lưu câu hỏi trắc nghiệm một đáp án đúng hoặc câu hỏi đúng/sai của giáo viên. |
| `QuestionOptions` | `Id`, `QuestionId`, `Text`, `Position`, `IsCorrect` | Lưu các phương án, thứ tự hiển thị và dấu hiệu đáp án đúng. |
| `Quizzes` | `Id`, `OwnerTeacherId`, `Title`, `Status`, `CreatedAt`, `UpdatedAt` | Lưu tiêu đề và trạng thái đề. Các đề được tạo trong Sprint 1 có trạng thái `Draft`. |
| `QuizQuestions` | `QuizId`, `QuestionId`, `Position` | Liên kết câu hỏi với đề và lưu vị trí câu hỏi trong từng đề. |

`Questions.Id`, `QuestionOptions.Id` và `Quizzes.Id` là khóa chính kiểu `int IDENTITY`. Các khóa ngoại tham chiếu những ID này dùng `int`. Dùng `nvarchar` cho nội dung tiếng Việt, `int` cho vị trí, `bit` cho `IsCorrect` và `datetime2` cho thời điểm lưu theo UTC. Kiểu dữ liệu và khóa ngoại của `OwnerTeacherId` sẽ theo thiết kế tài khoản giáo viên.

### Quan hệ và ràng buộc

```mermaid
erDiagram
    Questions ||--|{ QuestionOptions : "có phương án"
    Quizzes ||--o{ QuizQuestions : "gồm các câu"
    Questions ||--o{ QuizQuestions : "được dùng trong đề"
```

- `QuestionOptions.QuestionId` tham chiếu `Questions.Id`. Ràng buộc `UNIQUE (QuestionId, Position)` giữ vị trí phương án duy nhất trong từng câu hỏi. Chỉ mục duy nhất có điều kiện trên `QuestionId` với `IsCorrect = 1` giới hạn tối đa một đáp án đúng. Backend kiểm tra câu hỏi có đúng một đáp án đúng, câu trắc nghiệm có ít nhất hai phương án và câu đúng/sai có hai phương án cố định. Câu hỏi và phương án được lưu trong cùng một giao dịch.
- `QuizQuestions.QuizId` tham chiếu `Quizzes.Id` và `QuizQuestions.QuestionId` tham chiếu `Questions.Id`. Khóa chính ghép `(QuizId, QuestionId)` giới hạn mỗi câu xuất hiện một lần trong cùng đề. Ràng buộc `UNIQUE (QuizId, Position)` giữ thứ tự duy nhất trong từng đề. Backend đọc theo `Position` và cập nhật danh sách trong một giao dịch.
- Giả định Sprint 1 dùng ngân hàng riêng theo giáo viên. Backend kiểm tra quyền sở hữu của đề và từng câu hỏi được chọn dựa trên tài khoản đã xác thực. Đề nháp có tiêu đề và có thể chưa có câu hỏi.
- Đề nháp tham chiếu câu hỏi trong ngân hàng. Thiết kế lưu bản chụp nội dung, phương án, đáp án và điểm sẽ được bổ sung khi triển khai chức năng giao đề US08.

## Phiên bản 0.2.0

### Thêm bảng Users

| Cột | Kiểu SQL Server | Ràng buộc |
| --- | --- | --- |
| `Id` | `int IDENTITY` | Khóa chính. |
| `Username` | `nvarchar(100)` | Bắt buộc, duy nhất toàn hệ thống, không phân biệt hoa thường. Tách riêng khỏi mã sinh viên hoặc giáo viên. |
| `PasswordHash` | `nvarchar(512)` | Bắt buộc. Lưu giá trị băm mật khẩu. |
| `Role` | `varchar(10)` | Bắt buộc. Mỗi tài khoản có một vai trò `Student`, `Teacher` hoặc `Admin`. |
| `PersonCode` | `nvarchar(50)` | Mã sinh viên hoặc mã giáo viên. Duy nhất trong từng vai trò, không phân biệt hoa thường. |
| `FullName` | `nvarchar(150)` | Họ tên sinh viên hoặc giáo viên. |
| `Gender` | `nvarchar(20)` | Giới tính. Tập giá trị sẽ được chốt theo biểu mẫu. |
| `CreatedAt` | `datetime2(3)` | Bắt buộc, mặc định là thời điểm hiện tại theo UTC. |

- `Student` và `Teacher` phải có đủ `PersonCode`, `FullName` và `Gender`. Với `Admin`, ba cột này có giá trị `NULL`.
- Chỉ mục duy nhất có điều kiện trên `Role` giới hạn tối đa một tài khoản `Admin` dùng chung. Tài khoản này được tạo ở bước khởi tạo ứng dụng, dùng mật khẩu ban đầu từ biến môi trường và lưu giá trị băm vào `Users`.
- Backend kiểm tra quyền tạo tài khoản. Chỉ `Admin` được tạo tài khoản và gán vai trò `Student` hoặc `Teacher`. Học sinh và giáo viên đăng nhập bằng tài khoản đã cấp.

### Thay đổi các bảng hiện có

| Đối tượng | Trước | Sau |
| --- | --- | --- |
| `Questions.OwnerTeacherId`, `Quizzes.OwnerTeacherId` | `nvarchar(450)` trong script cũ, chưa có khóa ngoại. | `int NOT NULL`, khóa ngoại về `Users.Id`. Backend kiểm tra chủ sở hữu có vai trò `Teacher`. |
| `Questions.Type` | `MultipleChoice`, `TrueFalse`. | Thêm `MultipleSelect`. |
| Số đáp án đúng trong `QuestionOptions` | Chỉ mục duy nhất có điều kiện giới hạn tối đa một đáp án đúng. | Bỏ chỉ mục này để nhiều phương án cùng có `IsCorrect = 1`. Backend kiểm tra theo loại câu hỏi. |

Theo FR-01 cập nhật, `MultipleChoice` có đúng bốn phương án và một đáp án đúng, `MultipleSelect` có ít nhất hai đáp án đúng, còn `TrueFalse` có hai phương án `True` và `False` với đúng một đáp án đúng.

### Khởi tạo và dữ liệu cũ

[Script SQL khởi tạo](../database/001-create-online-quiz-and-assessment.sql) áp dụng schema 0.2.0 cho cơ sở dữ liệu chưa có các bảng ứng dụng. Với cơ sở dữ liệu đã có bảng, cần migration riêng. Nếu đã lưu câu hỏi hoặc đề, phải ánh xạ từng `OwnerTeacherId` cũ sang `Users.Id` tương ứng trước khi đổi kiểu và thêm khóa ngoại.
