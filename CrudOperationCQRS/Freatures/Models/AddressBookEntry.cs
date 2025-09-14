using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.Models
{
    public class AddressBookEntry
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public int JobId { get; set; }
        public virtual Jobs Job { get; set; } = null!;
        public int DepartmentId { get; set; }
        public virtual Departments Department { get; set; } = null!;
        public string MobileNumber { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? PhotoUrl { get; set; }
        public string? PhotoName { get; set; }

        public string? UserId { get; set; }
        public virtual ApplicationUser User { get; set; } = null!;
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }

}
