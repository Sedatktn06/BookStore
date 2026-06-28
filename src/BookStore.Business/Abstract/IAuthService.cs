using BookStore.Business.Dtos.Auth;
using BookStore.Core.Utilities.Results;

namespace BookStore.Business.Abstract;

public interface IAuthService
{
    Task<IDataResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<IDataResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
