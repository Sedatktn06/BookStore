namespace BookStore.Core.Utilities.Results
{
    public class DataResult<T> : Result, IDataResult<T>
    {
        public DataResult(T? data, bool success, string? message = null) : base(success, message)
        {
            Data = data;
        }

        public T? Data { get; }
    }
}
