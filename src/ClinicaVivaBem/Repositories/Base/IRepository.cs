using System.Linq.Expressions;
using ClinicaVivaBem.Models;

namespace ClinicaVivaBem.Repositories.Base;

public interface IRepository<T> where T : BaseModel
{
    /// <summary>Returns the entities matching <paramref name="filter"/>. The filter is translated to SQL.</summary>
    Task<IReadOnlyList<T>> GetByFilter(Expression<Func<T, bool>> filter, params string[] includes);

    Task<T?> GetById(int id, params string[] includes);

    Task<IReadOnlyList<T>> GetAll(params string[] includes);

    /// <summary>Inserts when <c>Id == 0</c>, otherwise updates. Returns false if the entity to update does not exist.</summary>
    Task<bool> Save(T entity);

    /// <summary>Returns false when there is no entity with the given id.</summary>
    Task<bool> Delete(int id);
}
