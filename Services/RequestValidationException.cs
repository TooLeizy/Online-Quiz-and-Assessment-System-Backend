namespace Online_Quiz_and_Assessment_System_Backend.Services;

public sealed class RequestValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;

    public static void ValidatePage(int page, int pageSize)
    {
        if (pageSize is < 1 or > 100)
        {
            throw new RequestValidationException("pageSize", "Kích thước trang phải từ 1 đến 100.");
        }

        if (page < 1 || (page - 1L) * pageSize > int.MaxValue)
        {
            throw new RequestValidationException("page", "Số trang nằm ngoài phạm vi cho phép.");
        }
    }
}
