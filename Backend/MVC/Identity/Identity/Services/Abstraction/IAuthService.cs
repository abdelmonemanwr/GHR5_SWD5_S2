using Identity.Models;
using Identity.ViewModel;

namespace Identity.Services.Abstraction
{
    public interface IAuthService
    {
        ApplicationUser CreateApplicationUser(RegisterViewModel registerVM);
    }
}
