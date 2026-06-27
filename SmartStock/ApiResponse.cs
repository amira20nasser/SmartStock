using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SmartStock
{
    public sealed class ApiResponse<T>
    {
        public bool Success { get; init; }

        public string Message { get; init; } = string.Empty;

        public T? Data { get; init; }

        public IEnumerable<string>? Errors { get; set; }

        public string? TraceId { get; init; }

        public static ApiResponse<T> SuccessResponse(
            T data,
            string message = "Request completed successfully.")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> FailureResponse(
            string message,
            IEnumerable<string>? errors = null,
            string? traceId = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Errors = errors,
                TraceId = traceId
            };
        }
    }
}
