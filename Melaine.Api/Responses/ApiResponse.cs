using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Melaine.Api.Responses
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public ApiError? Error { get; set; }

        public static ApiResponse<T> Ok(T data) => new() { Success = true, Data = data };

        public static ApiResponse<T> Fail(string code, string message, IEnumerable<string>? details = null) =>
        new()
        {
            Success = false,
            Error = new ApiError
            {
                Code = code,
                Message = message,
                Details = details?.ToList()
            }
        };
    }

    public class ApiError
    {
        public string Code { get; set; } = default!;
        public string Message { get; set; } = default!;
        public List<string>? Details { get; set; } = default!;
    }
}