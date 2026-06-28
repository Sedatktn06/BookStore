namespace BookStore.Core.Utilities.Results
{
    public class SuccessResult : Result
    {
        public SuccessResult(string? message = null) : base(true, message)
        {
        }
    }
}
