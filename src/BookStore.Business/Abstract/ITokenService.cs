using BookStore.Business.Dtos.Auth;
using BookStore.Entities.Concrete;

namespace BookStore.Business.Abstract;

public interface ITokenService
{
    AuthResponse GetToken(ApplicationUser user, IReadOnlyList<string> roles);
}
