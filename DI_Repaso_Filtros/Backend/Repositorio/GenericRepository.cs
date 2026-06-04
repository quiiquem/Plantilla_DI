using DI_Repaso_Filtros.Backend.Modelo;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DI_Repaso_Filtros.Backend.Repositorio
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly TallerlocaldbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(TallerlocaldbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public IQueryable<T> Query(bool asNoTracking = true,
                                   params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (asNoTracking) query = query.AsNoTracking();
            if (includes != null)
                foreach (var inc in includes) query = query.Include(inc);
            return query;
        }

        public async Task<T?> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id).ConfigureAwait(false);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate,
            bool asNoTracking = true, CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = Query(asNoTracking, includes);
            return await query.FirstOrDefaultAsync(predicate, cancellationToken).ConfigureAwait(false);
        }

        public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> filter)
        {
            T? entity = null;
            try
            {
                IQueryable<T> query = _dbSet;
                if (filter != null)
                    query = query.Where(filter);
                entity = await query.AsNoTracking().FirstOrDefaultAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error al obtener la primera entidad de tipo {entity}", ex);
            }
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync().ConfigureAwait(false);
        }

        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default, bool asNoTracking = true,
            params Expression<Func<T, object>>[] includes)
        {
            return await Query(asNoTracking, includes)
                .Where(predicate)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        public async Task AddAsync(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            try
            {
                await _dbSet.AddAsync(entity).ConfigureAwait(false);
                await _context.SaveChangesAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error al añadir la entidad de tipo {entity}", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));
            try
            {
                await _dbSet.AddRangeAsync(entities, cancellationToken).ConfigureAwait(false);
                await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error al añadir un conjunto de entidades del tipo {typeof(T).FullName}", ex);
            }
        }

        public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            try
            {
                _dbSet.Update(entity);
                await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error al actualizar la entidad del tipo {typeof(T).FullName}", ex);
            }
        }

        public async Task RemoveAsync(T entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            try
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error al eliminar la entidad del tipo {typeof(T).FullName}", ex);
            }
        }

        public async Task RemoveByIdAsync(object id)
        {
            try
            {
                var entity = await GetByIdAsync(id).ConfigureAwait(false);
                if (entity == null) return;
                await RemoveAsync(entity).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error al eliminar la entidad del tipo {typeof(T).FullName}", ex);
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new DataAccessException("Error de concurrencia al guardar los cambios.", ex);
            }
            catch (DbUpdateException ex)
            {
                throw new DataAccessException("Error al actualizar la base de datos.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Error inesperado al guardar los cambios.", ex);
            }
        }
    }

    public class DataAccessException : Exception
    {
        public DataAccessException(string message) : base(message) { }
        public DataAccessException(string message, Exception innerException) : base(message, innerException) { }
    }
}