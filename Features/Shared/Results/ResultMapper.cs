namespace exam_system.Features.Shared.Results
{
    public static class ResultMapper
    {
        private static int MapStatusCode(ErrorType type) => type switch
        {
            ErrorType.Validation => 400,
            ErrorType.NotFound => 404,
            ErrorType.Conflict => 409,
            ErrorType.Unauthorized => 401,
            ErrorType.Forbidden => 403,
            ErrorType.Unexpected => 500,
            ErrorType.TooManyRequests => 429,
            _ => 500
        };

        public static int GetFailureStatusCode(
            IReadOnlyList<Error> errors)
        {
            if (errors.Count == 0)
                throw new InvalidOperationException(
                    "A failed result must contain an error.");

            if (errors.Count > 1 &&
                errors.Any(e => e.Type != ErrorType.Validation))
                throw new InvalidOperationException(
                    "Only validation errors may be aggregated.");

            return MapStatusCode(errors[0].Type);
        }

        public static IReadOnlyList<EndpointError> MapErrors(
            IReadOnlyList<Error> errors)
            => errors.Select(e => new EndpointError(
                Code: e.Code,
                Description: e.Description,
                Type: e.Type.ToString(),
                Field: e.Field
            )).ToArray();

        public static EndPointResponse Map(
            RequestResponse result,
            string successMessage = "",
            int successStatusCode = 200)
        {
            ArgumentNullException.ThrowIfNull(result);

            if (result.Success)
                return EndPointResponse.OK(
                    successStatusCode,
                    successMessage);

            return EndPointResponse.Fail(
                statusCode: GetFailureStatusCode(result.Errors),
                msg: "Request failed",
                errors: MapErrors(result.Errors));
        }

        public static EndPointResponse<T> Map<T>(
            RequestResponse<T> result,
            string successMessage = "",
            int successStatusCode = 200)
        {
            ArgumentNullException.ThrowIfNull(result);

            if (result.Success)
                return EndPointResponse<T>.OK(
                    result.Data,
                    successStatusCode,
                    successMessage);

            return EndPointResponse<T>.Fail(
                statusCode: GetFailureStatusCode(result.Errors),
                msg: "Request failed",
                errors: MapErrors(result.Errors));
        }
        public static EndPointResponse<VM> Map<DTO, VM>(
            RequestResponse<DTO> result,
            Func<DTO, VM> mapper,
            string successMessage = "",
            int successStatusCode = 200)
        {
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(mapper);

            if (!result.Success)
            {
                return EndPointResponse<VM>.Fail(
                    statusCode: GetFailureStatusCode(result.Errors),
                    msg: "Request failed",
                    errors: MapErrors(result.Errors));
            }

            return EndPointResponse<VM>.OK(
                mapper(result.Data),
                successStatusCode,
                successMessage);
        }
    }
    
}