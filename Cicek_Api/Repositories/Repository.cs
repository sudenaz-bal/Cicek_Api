using Cicek_Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Repositories;

public interface IRepository<T> where T : class
{
    IQueryable<T> Sorgu();
    Task<T?> GetirAsync(int id);
    Task EkleAsync(T varlik);
    void Sil(T varlik);
    Task KaydetAsync();
}

public class Repository<T>(CicekDbContext db) : IRepository<T> where T : class
{
    private readonly DbSet<T> _set = db.Set<T>();

    public IQueryable<T> Sorgu() => _set.AsQueryable();
    public async Task<T?> GetirAsync(int id) => await _set.FindAsync(id);
    public async Task EkleAsync(T varlik) => await _set.AddAsync(varlik);
    public void Sil(T varlik) => _set.Remove(varlik);
    public async Task KaydetAsync() => await db.SaveChangesAsync();
}
