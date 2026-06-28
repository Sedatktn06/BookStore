namespace BookStore.Core.Utilities.Results
{
    public class Result : IResult
    {
        public Result(bool success, string? message = null)
        {
            Success = success;
            Message = message;
        }
        public bool Success { get; }

        public string? Message { get; }
    }
}
