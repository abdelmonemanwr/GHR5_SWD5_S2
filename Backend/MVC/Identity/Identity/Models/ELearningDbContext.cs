using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Models
{
    // IdentityDbContext
    // IdentityDbContext<ApplicationUser>
    // IdentityDbContext<IdentityUser,IdentityRole>
    // IdentityDbContext<IdentityUser<string>,IdentityRole<string>>
    // IdentityDbContext<ApplicationUser, IdentityRole<int>>
    // IdentityDbContext<TUser, TRole, TKey>
    public class ELearningDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public ELearningDbContext() : base(){}
        public ELearningDbContext(DbContextOptions options) : base(options){}

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
