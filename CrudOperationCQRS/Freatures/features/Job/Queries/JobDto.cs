using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.Job.Queries
{
    public class JobDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? Descreption { get; set; }
    }
}
