using Identity.Models;

namespace Identity.Repositories.Abstraction
{
    public interface IUserRepository
    {
        int GetUsersCount();
        List<ApplicationUser>? GetAllUsers(int pageSize = 10, int pageNumber = 1);
    }
}
