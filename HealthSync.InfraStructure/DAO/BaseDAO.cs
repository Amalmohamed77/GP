using System.Linq.Expressions;
using EduStream.core.Consts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HealthSync.InfraStructure.DAO
{
    public class BaseDAO<T> : IBaseDAO<T> where T : class
    {
        private ApplicationDbContext _context;
        private readonly ILogger<BaseDAO<T>> _logger;
        public BaseDAO(ApplicationDbContext context
            // ILogger<BaseDAO<T>> logger
            )
        {
            _context = context;
            // _logger = logger;
        }

        //!GetAll
        public async Task<List<T>> GetAll()
        {
            try
            {
                return await _context.Set<T>().ToListAsync();
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while getting all entities of type {EntityType}", typeof(T).Name);
                throw; 
            }
        }
        //!GetById
        public async Task<T> GetById(int id)
        {
            try
            {
                return await _context.Set<T>().FindAsync(id);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while getting the entity of type {EntityType} with ID {Id}", typeof(T).Name, id);
                throw;
            }
        }
        //!Create
        public async Task<T> Create(T entity)
        {
            try
            {
                await _context.Set<T>().AddAsync(entity);
                return entity;
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while creating a new entity of type {EntityType}", typeof(T).Name);
                throw;
            }
        }
        //!Update
        public async Task<T> Update(T entity)
        {
            try
            {
                _context.Set<T>().Update(entity);
                return entity;
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while updating an entity of type {EntityType}", typeof(T).Name);
                throw;
            }
        }
        //!Delete
        // public void Delete(T entity)
        // {
        //     _context.Set<T>().Remove(entity);
        // }
        public async Task Delete(int id)
        {
            try
            {
                var entity = await GetById(id);
                if (entity != null)
                {
                    _context.Set<T>().Remove(entity);
                }
                else
                {
                    // _logger.LogWarning("Entity of type {EntityType} with ID {Id} was not found for deletion", typeof(T).Name, id);
                }
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while deleting an entity of type {EntityType} with ID {Id}", typeof(T).Name, id);
                throw;
            }
        }
        //!Find
        public async Task<T> Find(Expression<Func<T, bool>> predicate, string[] includes = null)

        {
            try
            {
                IQueryable<T> query = _context.Set<T>();

                if (includes != null)
                {
                    foreach (var include in includes)
                    {
                        query = query.Include(include); 
                    }
                }

                return await query.SingleOrDefaultAsync(predicate);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while finding an entity of type {EntityType} with the specified predicate", typeof(T).Name);
                throw;
            }

        }
        //!FindAll
        public async Task<IEnumerable<T>> FindAll(Expression<Func<T, bool>> predicate, string[] includes = null,
            Expression<Func<T, object>> orderByProperty = null, string orderByDirection = OrderBy.Ascending,
            int? skip = null, int? take = null)
        {
            try
            {
                IQueryable<T> query = _context.Set<T>().Where(predicate);

                // Apply includes for eager loading if provided
                if (includes != null)
                {
                    foreach (var include in includes)
                    {
                        query = query.Include(include);
                    }
                }

                // Apply ordering if provided
                if (orderByProperty != null)
                {
                    query = orderByDirection == OrderBy.Ascending
                        ? query.OrderBy(orderByProperty)
                        : query.OrderByDescending(orderByProperty);
                }

                // Apply pagination (Skip and Take) after ordering
                if (skip.HasValue)
                {
                    query = query.Skip(skip.Value);
                }

                if (take.HasValue)
                {
                    query = query.Take(take.Value);
                }

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while finding entities of type {EntityType} with the specified criteria", typeof(T).Name);
                throw;
            }
        }

        //!AddRange
        public async Task<IEnumerable<T>> AddRange(IEnumerable<T> entities)
        {
            try
            {
                await _context.Set<T>().AddRangeAsync(entities);
                return entities;
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while adding entities of type {EntityType}", typeof(T).Name);
                throw;
            }
        }

        //!UpdateRange
        public async Task<IEnumerable<T>> UpdateRange(IEnumerable<T> entities)
        {
            try
            {
                _context.Set<T>().UpdateRange(entities);
                return entities;
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while updating entities of type {EntityType}", typeof(T).Name);
                throw;
            }
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        {
            try
            {
                return await _context.Set<T>().CountAsync(predicate);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex, "An error occurred while counting entities of type {EntityType} with the specified criteria", typeof(T).Name);
                throw;
            }
        }

        public async Task<bool> CheckCondition(Expression<Func<T,bool>> predicate)
        {
            try
            {
                return await _context.Set<T>().AnyAsync(predicate);
            }
            catch (Exception ex)
            {
                // _logger.LogError(ex.Message, "An error occurred while finding an entity of type {EntityType} with the specified predicate", typeof(T).Name);
                throw;
            }

        }

    }
}