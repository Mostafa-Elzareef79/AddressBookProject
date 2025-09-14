using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreApplication.features.AddressBook.Queries.GetAddressBookQuery
{
    public class SearchAddressBooksData
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public int JobId { get; set; }
        public string? JobTitle { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string MobileNumber { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhotoUrl { get; set; }
        public string? PhotoName { get; set; }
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
        public string UserId { get; set; }
    }
}
