namespace BankSytemAppt.Business.Models;

public class BaseResponse
{
    public BaseResponseStatus Status { get; set; }
    public string? Message { get; set; }
}

public class BaseResponse<T> : BaseResponse
{
    public T? Data { get; set; }

    public static BaseResponse<T> Success(T data, string? message = null)
        => new()
        {
            Status = BaseResponseStatus.Success,
            Data = data,
            Message = message
        };
}

