namespace BookStore.Mvc.Models.ApiResponses;

public class ApiDataResponse<T>: ApiResponse
{
    public T? Data { get; set; }
}
