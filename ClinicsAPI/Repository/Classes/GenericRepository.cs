using ClinicsAPI.Contexts;
using ClinicsAPI.Entities;
using ClinicsAPI.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicsAPI.Repository.Classes
{
    public class GenericRepository<TEntity> : IGenaeicRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly ClinicDbContext _dbContext;

        protected readonly DbSet<TEntity> _set;  
        public GenericRepository(ClinicDbContext dbContext)
                {
            _dbContext = dbContext;
            _set = dbContext.Set<TEntity>();

        }


        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Add(entity);

            return await _dbContext.SaveChangesAsync(ct);

        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Remove(entity);

            return await _dbContext.SaveChangesAsync(ct);
        }

         public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
          => await _set.AsAsyncEnumerable().ToListAsync();

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
    => await _set.FindAsync([id], ct);

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Update(entity);

            return await _dbContext.SaveChangesAsync(ct);
        }
    }
}
