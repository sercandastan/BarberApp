using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Repositories
{
    public class ServiceRepository(BarberDbContext context):
        BaseRepository<Service>(context), IServiceRepository;
    
    
}
