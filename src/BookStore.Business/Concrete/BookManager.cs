using AutoMapper;
using BookStore.Business.Abstract;
using BookStore.Business.Constants;
using BookStore.Business.Dtos.Requests;
using BookStore.Business.Dtos.Responses;
using BookStore.Core.Utilities.Results;
using BookStore.DataAccess.Abstract;
using BookStore.DataAccess.UnitOfWork;
using BookStore.Entities.Concrete;

namespace BookStore.Business.Concrete;

public class BookManager : IBookService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBookDal _bookDal;
    private readonly IMapper _mapper;

    public BookManager(IUnitOfWork unitOfWork, IBookDal bookDal, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _bookDal = bookDal;
        _mapper = mapper;
    }

    public async Task<IResult> AddAsync(CreateBookRequest request, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<Book>(request);

        await _bookDal.AddAsync(entity, cancellationToken: cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken: cancellationToken);

        return new SuccessResult(Messages.BookAdded);
    }

    public async Task<IResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _bookDal.GetByIdAsync(id, cancellationToken: cancellationToken);

        if (book == null)
            return new ErrorResult(Messages.BookNotFound);

        _bookDal.Delete(book);

        await _unitOfWork.SaveChangesAsync(cancellationToken: cancellationToken);

        return new SuccessResult(Messages.BookDeleted);
    }

    public async Task<IDataResult<BookResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _bookDal.GetAsync(predicate: book => book.Id == id, cancellationToken: cancellationToken);

        if (book == null)
        {
            return new ErrorDataResult<BookResponse>(null, Messages.BookNotFound);
        }

        var response = _mapper.Map<BookResponse>(book);

        return new SuccessDataResult<BookResponse>(response, Messages.BookFound);
    }

    public async Task<IDataResult<IReadOnlyList<BookResponse>>> GetListAsync(CancellationToken cancellationToken = default)
    {
        var books = await _bookDal.GetListAsync(cancellationToken: cancellationToken);

        var response = _mapper.Map<IReadOnlyList<BookResponse>>(books);

        return new SuccessDataResult<IReadOnlyList<BookResponse>>(response, Messages.BookListed);
    }

    public async Task<IResult> UpdateAsync(UpdateBookRequest request, CancellationToken cancellationToken = default)
    {
        var book = await _bookDal.GetByIdAsync(request.Id, cancellationToken: cancellationToken);

        if(book == null)
            return new ErrorResult(Messages.BookNotFound);

        _mapper.Map(request, book);

        _bookDal.Update(book);

        await _unitOfWork.SaveChangesAsync(cancellationToken: cancellationToken);

        return new SuccessResult(Messages.BookUpdated);
    }
}

