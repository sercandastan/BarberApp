using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.EmployeeDto
{
    public class EmployeeCreateDto
    {
        public string FullName { get; set; }

        public string Title { get; set; }

        public string Bio { get; set; }

        public IFormFile PhotoUrl { get; set; }

        public bool IsBookable { get; set; } = true;

        public List<int> ServiceIds { get; set; }

    }
}
