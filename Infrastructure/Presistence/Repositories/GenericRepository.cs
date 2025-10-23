using Domain;
using Presistence.Data;

namespace Presistence.Repositories
{
    public class GenericRepository<TEntity, TKey> (StoreDbContext _dbContext): IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public async Task AddAsync(TEntity entity)
        {
            await _dbContext.Set<TEntity>().AddAsync(entity);

        }

        public void Delete(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool asNoTracking = false)
        {
            
            if (asNoTracking)
            {
                return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
            }
            else
            {
                return await _dbContext.Set<TEntity>().ToListAsync();

            }
        }

        public async Task<TEntity?> GetByIdAsync(TKey id)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id);
        }
        #region Specification
        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification)
        
         =>await SpecificationEvluator.CreateQuery(_dbContext.Set<TEntity>(), specification).ToListAsync();
       

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification)
          => await SpecificationEvluator.CreateQuery(_dbContext.Set<TEntity>(), specification).FirstOrDefaultAsync();
        #endregion

        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
        }

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification)
        => await SpecificationEvluator.CreateQuery(_dbContext.Set<TEntity>(), specification).CountAsync();
    }
}
