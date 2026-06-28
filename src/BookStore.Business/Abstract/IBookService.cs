using BookStore.Business.Dtos.Requests;
using BookStore.Business.Dtos.Responses;
using BookStore.Core.Utilities.Results;

namespace BookStore.Business.Abstract;

public interface IBookService
{
    Task<IDataResult<IReadOnlyList<BookResponse>>> GetListAsync(CancellationToken cancellationToken = default);
    Task<IDataResult<BookResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IResult> AddAsync(CreateBookRequest request, CancellationToken cancellationToken = default);
    Task<IResult> UpdateAsync(UpdateBookRequest request, CancellationToken cancellationToken = default);
    Task<IResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
