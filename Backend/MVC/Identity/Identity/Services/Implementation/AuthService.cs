using Identity.Models;
using Identity.Repositories.Abstraction;
using Identity.Services.Abstraction;
using Identity.ViewModel;

namespace Identity.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepository;

        public AuthService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public ApplicationUser CreateApplicationUser(RegisterViewModel registerVM)
        {
            return new ApplicationUser()
            {
                UserName = registerVM.UserName,
                Email = registerVM.Email,
                Address = registerVM.Address,
                PasswordHash = registerVM.Password,
                PhoneNumber = registerVM.Phone
            };
        }
    }
}
