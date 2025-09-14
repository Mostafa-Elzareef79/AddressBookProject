using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Models
{
    public class Jobs
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Descreption { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public virtual Departments Department { get; set; }
        public string UserId { get; set; }
        public virtual ICollection<AddressBookEntry> AddressBookEntries { get; set; } = new List<AddressBookEntry>();
    }

}
