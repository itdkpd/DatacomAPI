namespace Datacom.Models
{
    public class ServiceResponse<T> where T : new()
    {
        public bool IsSuccess { get; set; }
        public T ResponseObject { get; set; } = new T();
        public string? Message { get; set; }

        public static ServiceResponse<T> Success(T data, string message) =>
        new() { IsSuccess = true, ResponseObject = data, Message = message };

        public static ServiceResponse<T> Fail(string message) =>
            new() { IsSuccess = false, Message = message };
    }
}
