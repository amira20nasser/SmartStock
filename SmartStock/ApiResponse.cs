using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SmartStock
{
    public class ApiResponse<T>
    {
        public string Message { get; init; } = string.Empty;

        public T? Data { get; init; }

        public static ApiResponse<T> Success(T data, string message = "Success")
            => new()
            {
                Data = data,
                Message = message
            };

       
    }
}
