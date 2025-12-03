using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Repositories
{
    public class EmployeeRepository(BarberDbContext context):
        BaseRepository<Employee>(context), IEmployeeRepository;
   
}
