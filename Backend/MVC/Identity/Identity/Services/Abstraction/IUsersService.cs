using Identity.ViewModel;

namespace Identity.Services.Abstraction
{
    public interface IUsersService
    {
        public List<ApplicationUserVM> GetAllUsers(int pageSize = 10, int pageNumber = 1);
        int GetUsersCount();
    }
}
