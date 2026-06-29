using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SmartStock
{
    public abstract class ApiResponse
    {
        public abstract bool Success { get;}
        public string Message { get; init; } = string.Empty;
    }

    public sealed class ApiSuccessResponse<T> : ApiResponse
    {
        public override bool Success => true;
        public T? Data { get; init; }
    }

    public sealed class ApiFailureResponse : ApiResponse
    {
        public override bool Success => false;

        public IReadOnlyCollection<string> Errors { get; set; } = [];

        public string? TraceId { get; init; }
    }
}
