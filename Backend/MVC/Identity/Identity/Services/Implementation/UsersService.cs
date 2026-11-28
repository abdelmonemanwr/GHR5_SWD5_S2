using Identity.Models;
using Identity.Repositories.Abstraction;
using Identity.Services.Abstraction;
using Identity.ViewModel;

namespace Identity.Services.Implementation
{
    public class UsersService : IUsersService
    {
        private readonly IUserRepository userRepository;

        public UsersService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public List<ApplicationUserVM> GetAllUsers(int pageSize = 10, int pageNumber = 1)
        {
            var applicationUsers = userRepository.GetAllUsers(pageSize, pageNumber) 
                ?? new List<ApplicationUser>();

            List<ApplicationUserVM> applicationUsersVM = new List<ApplicationUserVM>();
            foreach (var applicationUser in applicationUsers)
            {
                applicationUsersVM.Add(
                    new ApplicationUserVM(){
                        Address = applicationUser.Address,
                        Email = applicationUser?.Email ?? "",
                        Phone = applicationUser?.PhoneNumber ?? "",
                        Name = applicationUser?.UserName ?? "",
                        ImageUrl = applicationUser?.ImageUrl,
                });
            }

            return applicationUsersVM;
        }
        public int GetUsersCount()
        {
            return userRepository.GetUsersCount();
        }
    }
}
