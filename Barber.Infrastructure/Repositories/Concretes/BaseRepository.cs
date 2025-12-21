using Barber.Domain.Abstractions;
using Barber.Domain.Enums;
using Barber.Domain.Repositories;
using Barber.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Repositories.Concretes
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class, IEntity
    {
        protected readonly BarberDbContext _context;
        protected readonly DbSet<TEntity> _table;


        public BaseRepository(BarberDbContext context)
        {
            _context = context;
            _table = context.Set<TEntity>();
        }

        public async Task<int> AddAsync(TEntity entity)
        {
            entity.CreatedAt = DateTime.Now;
            entity.Status = Status.Active;
            var result = await _table.AddAsync(entity);
            await _context.SaveChangesAsync();
            return (int)result
                    .Property(result.Metadata.FindPrimaryKey().Properties.FirstOrDefault())
                    .CurrentValue;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _table.FindAsync(id);
            if (entity == null)
            {
                return false;
            }

            entity.DeletedAt = DateTime.Now;
            entity.Status = Status.Deleted;
            _table.Update(entity);
            return await _context.SaveChangesAsync() > 0; 
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _table.Where(x => x.Status != Status.Deleted).ToListAsync();

        }

        public async Task<TEntity> GetByIdAsync(int id)
        {
            return await _table.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(TEntity entity)
        {
            _table.Update(entity);
            entity.UpdatedAt = DateTime.Now;
            entity.Status = Status.Updated;
            return await _context.SaveChangesAsync() > 0 ? true: false;
        }
    }
}
