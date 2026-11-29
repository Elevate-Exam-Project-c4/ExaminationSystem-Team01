namespace exam_system.Features.Shared.Results
{
    public class EndPointResponse
    {
        public bool Success { get; init; }

        public int StatusCode { get; init; }

        public IReadOnlyList<EndpointError>? Errors { get; init; } = [];

        public string? Message { get; init; } = "";

        public DateTime TimeStamp { get; init; } = DateTime.UtcNow;

        public static EndPointResponse OK(int statusCode = 200, string msg = "")
            => new()
            {
                Success = true,
                StatusCode = statusCode,
                Message = msg
            };

        public static EndPointResponse Fail(int statusCode, string msg, IReadOnlyList<EndpointError> errors) => new()
        {
            Success = false,
            StatusCode = statusCode,
            Message = msg,
            Errors = errors
        };
    }
        public sealed class EndPointResponse<T> : EndPointResponse
       {
        public T? Data { get; init; }

        public static new EndPointResponse<T> OK(T data, int statusCode = 200, string msg = "") => new()
        {
            Success = true,
            Data = data,
            StatusCode = statusCode,
            Message = msg
        };

        public static new EndPointResponse<T> Fail(int statusCode, string msg, IReadOnlyList<EndpointError> errors)
            => new()
            {
                Success = false,
                StatusCode = statusCode,
                Message = msg,
                Errors = errors
            };


    }

    }

