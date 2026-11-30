using Identity.Models;
using Identity.Repositories.Abstraction;
using Identity.ViewModel.Students;
using Microsoft.EntityFrameworkCore;

namespace Identity.Repositories.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ELearningDbContext db;

        public StudentRepository(ELearningDbContext db)
        {
            this.db = db;
        }

        //public async Task<int> GetStudentsTotalCount()
        //{
        //    return await db.Students.AsNoTracking().Where(s => !s.IsDeleted).CountAsync();
        //}

        //public IEnumerable<Student> GetAllStudents(int pageNumber, int pageSize)
        //{
        //    return db.Students.AsNoTracking().Where(s => !s.IsDeleted)
        //        .OrderBy(s => s.Id)
        //        .Skip((pageNumber - 1) * pageSize)
        //        .Take(pageSize);
        //}

        //public async Task<Student?> GetStudentById(int id, bool isTracked = false)
        //{
        //    IQueryable<Student> query = db.Students;
            
        //    if (!isTracked)
        //    {
        //        query = query.AsNoTracking();
        //    }

        //    return await query.Where(s => s.Id == id && s.IsDeleted == false).FirstOrDefaultAsync();
        //}

        //public async Task AddStudent(Student s)
        //{
        //    await db.Students.AddAsync(s);
        //    //await db.Set<Student>().AddAsync(s);
        //    await db.SaveChangesAsync();
        //}
        //public async Task EditStudent(Student s)
        //{
        //    db.Entry(s).State = EntityState.Modified;
        //    await db.SaveChangesAsync();
        //}
    }
}
