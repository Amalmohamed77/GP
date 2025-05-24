using System.Linq.Expressions;
using EduStream.core.Consts;
using HealthSync.Core.DTOs;
using HealthSync.Core.DTOs.ClinicDTOs;
using HealthSync.Core.DTOs.DashboardDTOS;
using HealthSync.Core.DTOs.DoctorDTOs;
using HealthSync.Core.Helpers;
using HealthSync.Core.Interfaces;
using HealthSync.Core.Interfaces.Services;
using HealthSync.HealthSync.core.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HealthSync.InfraStructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private ApplicationDbContext _context;
        private readonly ILogger<BaseRepository<T>> _logger;
        public BaseRepository(ApplicationDbContext context, ILogger<
            BaseRepository<T>> logger)
        {
            _context = context;
            _logger = logger;
        }
            
        #region queries
        //!GetAll is made to reterive not tracked Data
        public async virtual Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "",int? skip = null,int? take= null)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                         (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                query =  orderBy(query);
            }

            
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

        //Overload to apply projection to the reuslt set, using this method is recommended
        public async virtual Task<IEnumerable<TType>> GetAllAsync<TType>(
            Expression<Func<T, TType>> selector ,
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "", int? skip = null, int? take = null) where TType : class
       
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (var includeProperty in includeProperties.Split
                         (new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                query =  orderBy(query);
            }

            
            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }
            
         
            return await query.Select(selector).ToListAsync();
           
            
        }
        
        //!GetById Getting and tracking the entity
        public async Task<T> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Set<T>().FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while getting the entity of type {EntityType} with ID {Id}", typeof(T).Name, id);
                throw;
            }
        }
        
        //!GetById if id is string Getting and tracking the entity
        public async Task<T> GetByIdAsync(string id)
        {
            try
            {
                return await _context.Set<T>().FindAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while getting the entity of type {EntityType} with ID {Id}", typeof(T).Name, id);
                throw;
            }
        }
        #endregion
       
        //!Create
        public async Task<T> CreateAsync(T entity)
        {
            try
            {
                await _context.Set<T>().AddAsync(entity);
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while creating a new entity of type {EntityType}", typeof(T).Name);
                throw;
            }
        }
        //!Update
        public async Task<T> UpdateAsync(T entity)
        {
            try
            {
                _context.Set<T>().Update(entity);
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while updating an entity of type {EntityType}", typeof(T).Name);
                throw;
            }
        }
        //!Delete
        // public void Delete(T entity)
        // {
        //     _context.Set<T>().Remove(entity);
        // }
        public async Task DeleteAsync(int id)
        {
            try
            {
                var entity = await GetByIdAsync(id);
                if (entity != null)
                {
                    _context.Set<T>().Remove(entity);
                }
                else
                {
                    _logger.LogWarning("Entity of type {EntityType} with ID {Id} was not found for deletion", typeof(T).Name, id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while deleting an entity of type {EntityType} with ID {Id}", typeof(T).Name, id);
                throw;
            }
        }
        //!Find
        public async Task<T> FindAsync(Expression<Func<T, bool>> predicate, string[] includes = null)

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

                return await query.FirstOrDefaultAsync(predicate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while finding an entity of type {EntityType} with the specified predicate", typeof(T).Name);
                throw;
            }

        }
        //!FindAll
        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> predicate, string[] includes = null,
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
            return new List<T>(); //Remove This method we will use get all instead
        }

        //!AddRange
        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            try
            {
                await _context.Set<T>().AddRangeAsync(entities);
                return entities;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while adding entities of type {EntityType}", typeof(T).Name);
                throw;
            }
        }

        //!UpdateRange
        public async Task<IEnumerable<T>> UpdateRangeAsync(IEnumerable<T> entities)
        {
            try
            {
                _context.Set<T>().UpdateRange(entities);
                return entities;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while updating entities of type {EntityType}", typeof(T).Name);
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
                _logger.LogError(ex, "An error occurred while counting entities of type {EntityType} with the specified criteria", typeof(T).Name);
                throw;
            }
        }

        public async Task<bool> CheckConditionAsync(Expression<Func<T,bool>> predicate)
        {
            try
            {
                return await _context.Set<T>().AnyAsync(predicate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "An error occurred while finding an entity of type {EntityType} with the specified predicate", typeof(T).Name);
                throw;
            }

        }

        public async Task<PendingRequestDto> GetRequests()
        {
            var requests = new PendingRequestDto{
               Total = _context.Doctors.CountAsync(x => x.UserInformation.Status == (int)RequestsType.Pending).Result
                                                 +  _context.Clinics.CountAsync(x=>x.Status==(int) RequestsType.Pending).Result
            };
            return  requests;
        }

        public async Task<PendingRequestDto> GetDoctor()
        {
            var requests = new PendingRequestDto
            {
                Total = _context.Doctors.CountAsync(x => x.UserInformation.Status == (int)RequestsType.Success && !x.UserInformation.IsDeleted).Result
            };
            return  requests;
        }
        public async Task<PendingRequestDto> GetPatient()
        {
            var requests = new PendingRequestDto
            {
                Total = _context.Patients.CountAsync(x => x.UserInformation.Status == (int)RequestsType.Success && !x.UserInformation.IsDeleted).Result
            };
            return  requests;
        }
        public async Task<PendingRequestDto> GetClinics()
        {
            var requests = new PendingRequestDto
            {
                Total = _context.Clinics.CountAsync(x=>x.Status==(int)RequestsType.Success && !x.IsDeleted).Result
            };
            return  requests;
        }
        public async Task<RequestDetails> GetDetails()
        {
            
            var requests = new RequestDetails
            {
                DoctorDetails =_context.Doctors.Select(doctor=>new DoctorDetailsDto
                {
                     Doctor_ID = doctor.Doctor_ID,
                     Doctor_Name = doctor.UserInformation.UserName??"",
                     Email = doctor.UserInformation.Email??"",
                     Address = doctor.UserInformation.Address??"",
                     PhoneNumber = doctor.UserInformation.PhoneNumber??"",
                     Gender = doctor.UserInformation.Gender??"",
                     Specialization = doctor.Specialization,
                     YearsOfExp = doctor.YearsOfExp
                }).ToList(),
                ClinicDetails = _context.Clinics.Select(clinic => new ClinicDetailsDto
                {
                    Clinic_ID   = clinic.Clinic_ID,
                    Name = clinic.Name,
                    Address = clinic.Address,
                    ContactEmail = clinic.ContactEmail,
                    ContactNumber = clinic.ContactNumber,
                    ServicesOffered = clinic.ServicesOffered,
                    OperatingHours = clinic.OperatingHours,
                    Doctors = clinic.Doctors.Select(doctor=>new DoctorDetailsDto
                    {
                        Doctor_ID = doctor.Doctor_ID,
                        Doctor_Name = doctor.UserInformation.UserName??"",
                        Email = doctor.UserInformation.Email??"",
                        Address = doctor.UserInformation.Address??"",
                        PhoneNumber = doctor.UserInformation.PhoneNumber??"",
                        Gender = doctor.UserInformation.Gender??"",
                        Specialization = doctor.Specialization,
                        YearsOfExp = doctor.YearsOfExp
                    })
                } ).ToList(),
                
            };
            requests.Total = requests.ClinicDetails.Count() + requests.DoctorDetails.Count();
            return  requests;
        }

        public async Task<string> UpdateUser(string doctorId,RequestsType status)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == doctorId && !x.IsDeleted);
            if (user == null) return $"The user not Found";

            user.Status = (int) status;

            await _context.SaveChangesAsync();
            return $"The {user.UserName} Is successfully updated";
        }
        public async Task<string> UpdateClinic(int doctorId,RequestsType status)
        {
            var clinic = await _context.Clinics.FirstOrDefaultAsync(x => x.Clinic_ID == doctorId && !x.IsDeleted);
            if (clinic == null) return $"The user not Found";

            clinic.Status = (int) status;

            await _context.SaveChangesAsync();
            return $"The {clinic.Name} Is successfully updated";
        }
    }
}