namespace exam_system.Features.Shared.Results
{
    public class RequestResponse
    {
        public bool Success { get;}

        public IReadOnlyList<Error> Errors { get; } = [];

        protected RequestResponse (bool success, IReadOnlyList<Error> errors)
        {
            ArgumentNullException.ThrowIfNull(errors);

            var items = errors.ToArray();

            if( items.Any(e=>e is null))
             throw new ArgumentNullException ("Errors Can not Contain Null", nameof(errors));

            if (success && items.Length > 0)
                throw new InvalidOperationException("A Successful result Cannot Contain Errors .");

            if (!success && items.Length == 0)
                throw new InvalidOperationException("A Failed result Must Contain at least one Error .");

            if(items.Length > 1 && items.Any(e=>e.Type != ErrorType.Validation))
                throw new InvalidOperationException("Multiple Errors must  be Validation Errors .");

            Success = success;

            Errors = Array.AsReadOnly(items);

        }

        public static RequestResponse OK() => new(true, Array.Empty<Error>());

        //public static RequestResponse Fail (IEnumerable<Error> errors) => new(false, errors);
        public static new RequestResponse Fail(params Error[] errors) => new(false, errors);
    }

    public sealed class RequestResponse<T> : RequestResponse
    {
        private readonly T? _data;

        public T Data => Success ? _data! : throw new InvalidOperationException("A Failed Result does not Contain Data .");

        private RequestResponse(bool success, T? data, IReadOnlyList<Error> errors) : base(success, errors)
        {
            _data = data;
        }

        public static new RequestResponse<T> OK(T data) => new (true,data,Array.Empty<Error>());

        //public static new RequestResponse<T> Fail(IEnumerable<Error> errors) => new(false,default, errors);
        public static new RequestResponse<T> Fail(params Error[] errors) => new(false, default, errors);

    }
}
