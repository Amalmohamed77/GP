using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using EduStream.core.Consts;
using HealthSync.Core.DTOs;
using HealthSync.Core.DTOs.DashboardDTOS;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces.Services;

namespace HealthSync.Core.Interfaces
{
    public interface IBaseRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsync(string id);

        public Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "", int? skip = null, int? take = null);

        Task<T> CreateAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(int id);

        Task<T> FindAsync(Expression<Func<T, bool>> predicate, string[] includes = null);

        //Task<IEnumerable<T>> FindAll(Expression<Func<T, bool>> predicate, string[] includes = null); // not required for now 
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> predicate, string[] includes = null,
            Expression<Func<T, object>> orderByProperty = null, string orderByDirection = OrderBy.Ascending,
            int? skip = null, int? take = null);

        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        Task<IEnumerable<T>> UpdateRangeAsync(IEnumerable<T> entities);

        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task<bool> CheckConditionAsync(Expression<Func<T, bool>> predicate);

        Task<IEnumerable<TType>> GetAllAsync<TType>(
            Expression<Func<T, TType>> selector,
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "", int? skip = null, int? take = null) where TType : class;

        public Task<PendingRequestDto> GetRequests();

        public Task<PendingRequestDto> GetDoctor();
        public Task<PendingRequestDto> GetPatient();
        public Task<PendingRequestDto> GetClinics();
        public Task<RequestDetails> GetDetails();
        public Task<string> UpdateUser(string doctorId,RequestsType status);
        public Task<string> UpdateClinic(int doctorId,RequestsType status);
    }
}