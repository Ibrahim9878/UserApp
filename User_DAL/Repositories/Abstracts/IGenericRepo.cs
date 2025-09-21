using UserApp_Domain.Entities.Abstracts;

namespace User_DAL.Repositories.Abstracts;

public interface IGenericRepo<T> where T : Entity, new()
{

    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);


}
