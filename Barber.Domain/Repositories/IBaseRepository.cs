using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Domain.Repositories
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<int> AddAsync(TEntity entity);

        Task<bool>UpdateAsync(TEntity entity);

        Task<bool> DeleteAsync(int id);

        Task<TEntity> GetByIdAsync(int id);

       public Task<IEnumerable<TEntity>> GetAllAsync();
    }
}
