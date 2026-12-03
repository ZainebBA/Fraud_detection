
using Account.DTOs;
using Account.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Account.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbContext _db;
    public Repository(DbContext db) => _db = db;

    public async Task<T?> GetByIdAsync(Guid id) => await _db.Set<T>().FindAsync(id);

    public async Task<PagedResult<T>> GetPagedAsync(int page, int pageSize)
    {
        var query = _db.Set<T>().AsNoTracking();
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<T> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);
    public void Update(T entity) => _db.Set<T>().Update(entity);
    public void Remove(T entity) => _db.Set<T>().Remove(entity);
    public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
}