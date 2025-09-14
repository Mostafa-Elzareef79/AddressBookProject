using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Models
{
    public class Departments
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Descreption { get; set; }
        public string UserId { get; set; }
        public virtual ICollection<Jobs> Jobs { get; set; } = new List<Jobs>();
        public virtual ICollection<AddressBookEntry> AddressBookEntries { get; set; } = new List<AddressBookEntry>();
    }

}
