namespace Project.Shared.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; set; }  // Thêm setter
        public T Data { get; set; }          // Thêm setter
        public string Error { get; set; }    // Thêm setter
        public List<string> Errors { get; set; } = new List<string>();

        // Constructors
        public Result() { }

        public Result(bool isSuccess, T data, string error)
        {
            IsSuccess = isSuccess;
            Data = data;
            Error = error;
        }

        // Static methods
        public static Result<T> Success(T data)
        {
            return new Result<T>(true, data, null);
        }

        public static Result<T> Failure(string error)
        {
            return new Result<T>(false, default(T), error);
        }

        public static Result<T> Failure(List<string> errors)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Errors = errors,
                Error = string.Join("; ", errors)
            };
        }
    }
}
