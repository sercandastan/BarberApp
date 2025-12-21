using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using Barber.Infrastructure.Data;
using Barber.Infrastructure.Repositories.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Repositories
{
    public class ServiceRepository : BaseRepository<Service>, IServiceRepository
    {
        public ServiceRepository(BarberDbContext context) :
            base(context)
        {
        }
    }



}

