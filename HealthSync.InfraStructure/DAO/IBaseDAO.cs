using System.Linq.Expressions;
using EduStream.core.Consts;

namespace HealthSync.InfraStructure.DAO
{
    public interface IBaseDAO<T> where T : class
    {
        Task<T> GetById(int id);
        Task<List<T>> GetAll();
        Task<T> Create(T entity);
        Task<T> Update(T entity);
        Task Delete(int id);
        Task<T> Find(Expression<Func<T, bool>> predicate, string[] includes = null);
        //Task<IEnumerable<T>> FindAll(Expression<Func<T, bool>> predicate, string[] includes = null); // not required for now 
        Task<IEnumerable<T>> FindAll(Expression<Func<T, bool>> predicate, string[] includes = null,
            Expression<Func<T, object>> orderByProperty = null, string orderByDirection = OrderBy.Ascending,
            int? skip = null, int? take = null);
        Task<IEnumerable<T>> AddRange(IEnumerable<T> entities);
        Task<IEnumerable<T>> UpdateRange(IEnumerable<T> entities);

        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task<bool> CheckCondition(Expression<Func<T, bool>> predicate);


    }
}