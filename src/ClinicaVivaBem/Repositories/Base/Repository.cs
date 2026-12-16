using System.Linq.Expressions;
using ClinicaVivaBem.Data;
using ClinicaVivaBem.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVivaBem.Repositories.Base;

public class Repository<T>(DataBaseContext context) : IRepository<T> where T : BaseModel
{
    protected DataBaseContext Context { get; } = context;

    protected DbSet<T> Set => Context.Set<T>();

    public async Task<IReadOnlyList<T>> GetByFilter(Expression<Func<T, bool>> filter, params string[] includes)
        => await Query(includes).Where(filter).ToListAsync();

    public Task<T?> GetById(int id, params string[] includes)
        => Query(includes).FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IReadOnlyList<T>> GetAll(params string[] includes)
        => await Query(includes).ToListAsync();

    public async Task<bool> Save(T entity)
    {
        var now = DateTime.Now;

        if (entity.Id == 0)
        {
            entity.DateCreate = now;
            entity.LastUpdate = now;
            await Set.AddAsync(entity);
        }
        else
        {
            if (!await Set.AnyAsync(o => o.Id == entity.Id))
                return false;

            entity.LastUpdate = now;
            var entry = Set.Update(entity);

            // The edit forms do not always post DateCreate back; never overwrite it on update.
            entry.Property(o => o.DateCreate).IsModified = false;
        }

        return await Context.SaveChangesAsync() > 0;
    }

    public async Task<bool> Delete(int id)
    {
        var entity = await Set.FindAsync(id);
        if (entity is null)
            return false;

        Set.Remove(entity);
        await Context.SaveChangesAsync();
        return true;
    }

    protected IQueryable<T> Query(params string[] includes)
    {
        IQueryable<T> query = Set.AsNoTracking();
        foreach (var include in includes)
            query = query.Include(include);
        return query;
    }
}
