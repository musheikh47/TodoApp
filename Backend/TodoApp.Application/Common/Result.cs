namespace TodoApp.Application.Common
{
    public class Result<T>
    {
        public Result()
        {
            Errors = new List<string>();
            Value = default;
        }
        public bool IsSuccess
        {
            get
            {
                return Errors.Count == 0;
            }
        }
        public T? Value { get; set; }
        public List<string> Errors { get; set; } = new();

        public static Result<T> Success(T value) => new() { Value = value };
        public static Result<T> Failure(params string[] errors) => new() { Errors = errors.ToList() };
    }
}
