using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackOffice.Models
{
    public class CategoryDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public bool? IsActive { get; set; } = true;
    }
}