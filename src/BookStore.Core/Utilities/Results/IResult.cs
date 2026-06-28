namespace BookStore.Core.Utilities.Results
{
    public interface IResult
    {
        bool Success { get; }
        string? Message { get; }
    }
}
