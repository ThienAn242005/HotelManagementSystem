namespace Application.Interfaces.IRepositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task Update(T entity);
        Task Delete(T entity); 
        Task SoftDeleteAsync(int id);
        Task HardDeleteAsync(int id);
        Task RestoreAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}