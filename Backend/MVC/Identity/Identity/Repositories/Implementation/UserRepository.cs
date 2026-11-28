using Identity.Models;
using Identity.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace Identity.Repositories.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly ELearningDbContext db;

        public UserRepository(ELearningDbContext db)
        {
            this.db = db;
        }

        public int GetUsersCount()
        {
            return db.Users.ToList().Count();
        }

        public List<ApplicationUser>? GetAllUsers(int pageSize = 10, int pageNumber = 1)
        {
            return db.Users
                .AsNoTracking()
                .Where(u => !u.IsDeleted)
                .OrderBy(u => u.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
    }
}
