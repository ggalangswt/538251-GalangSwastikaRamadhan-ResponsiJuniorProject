namespace ResponsiJuniorProject.Data;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<int> InsertAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
}
