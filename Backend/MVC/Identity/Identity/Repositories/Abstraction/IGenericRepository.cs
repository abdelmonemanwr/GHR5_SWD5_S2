using Identity.Models;

namespace Identity.Repositories.Abstraction
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<int> GetTotalCount();

        IEnumerable<T> GetAll(int pageNumber, int pageSize);

        Task<T?> GetById(int id, bool isTracked = false);

        Task Add(T entity);

        Task Edit(T entity);
    }
}
