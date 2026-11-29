namespace TireManagement.BLL.ResponseResult
{
    public record Response<T>(T? Result, string? ErrorMessage, bool isHaveError)
    {
        public bool IsError => isHaveError;
        public T? result => Result;
    }
}
