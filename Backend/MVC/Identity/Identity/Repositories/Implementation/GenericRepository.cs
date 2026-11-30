using Identity.Models;
using Identity.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace Identity.Repositories.Implementation
{
    public class GenericRepository<T>: IGenericRepository<T> where T : BaseEntity
    {
        private readonly ELearningDbContext db;

        public GenericRepository(ELearningDbContext db)
        {
            this.db = db;
        }

        public async Task Add(T entity)
        {
            await db.Set<T>().AddAsync(entity);
            await db.SaveChangesAsync();
        }

        public async Task Edit(T entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            await db.SaveChangesAsync();
        }

        public IEnumerable<T> GetAll(int pageNumber, int pageSize)
        {
            return db.Set<T>().AsNoTracking().Where(s => !s.IsDeleted)
                .OrderBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);
        }

        public async Task<T?> GetById(int id, bool isTracked = false)
        {
            IQueryable<T> query = db.Set<T>();

            if (!isTracked)
            {
                query = query.AsNoTracking();
            }

            return await query.Where(s => s.Id == id && s.IsDeleted == false).FirstOrDefaultAsync();
        }

        public async Task<int> GetTotalCount()
        {
            return await db.Students.AsNoTracking().Where(s => !s.IsDeleted).CountAsync();
        }
    }
}
