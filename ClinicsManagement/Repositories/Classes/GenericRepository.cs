using ClinicsManagement.Contexts;
using ClinicsManagement.Entities;
using ClinicsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicsManagement.Repositories.Classes;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    private readonly ClinicDbContext _dbContext;
    private readonly DbSet<TEntity> _set;
    public GenericRepository(ClinicDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = _dbContext.Set<TEntity>(); 
    }
    public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
    {
        await _set.AddAsync(entity, ct);
        return await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
    {
        _set.Remove(entity);
        return await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        return await _set.AsNoTracking().ToListAsync(ct);
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _set.FindAsync([id], ct);
    }

    public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        _set.Update(entity);
        return await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
    {
        return await _set.AnyAsync(predicate, ct);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _dbContext.SaveChangesAsync(ct);
    }
}
