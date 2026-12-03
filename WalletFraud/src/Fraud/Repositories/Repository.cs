namespace Fraud.Repositories;
using Microsoft.EntityFrameworkCore;



public class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbContext _db;
    public Repository(DbContext db) => _db = db;

    public async Task<T?> GetByIdAsync(Guid id) => await _db.Set<T>().FindAsync(id);

    public async Task<PagedResult<T>> GetPagedAsync(int page, int pageSize)
    {
        var query = _db.Set<T>().AsNoTracking(); //je récupère des données pour les consulter, je n'ai pas besoin qu'EF Core surveille leurs modifications.
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<T> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    public async Task AddAsync(T e) => await _db.Set<T>().AddAsync(e);
    public void Update(T e) => _db.Set<T>().Update(e);
    public void Remove(T e) => _db.Set<T>().Remove(e);
    public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
}
