using Microsoft.EntityFrameworkCore;
using User_DAL.Context;
using User_DAL.Repositories.Abstracts;
using UserApp_Domain.Entities.Abstracts;

namespace User_DAL.Repositories.Concretes;

public class GenericRepo<T>: IGenericRepo<T> where T : Entity, new()
{
    protected readonly UserAppDbContext _context;

    public GenericRepo(UserAppDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task UpdateAsync(T entity)
    {
        var existingEntity = await _context.Set<T>().FirstOrDefaultAsync(e => e.Id == entity.Id);
        if (existingEntity != null)
        {
            _context.Update(existingEntity);
            existingEntity.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }
}
