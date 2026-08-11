namespace OnEstoque.Models
{
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Error { get; set; }
        public object? Data { get; set; }

        public static ApiResponse Ok(string message, object? data = null) =>
            new ApiResponse { Success = true, Message = message, Data = data };

        public static ApiResponse Fail(string error) =>
            new ApiResponse { Success = false, Error = error };
    }


}
