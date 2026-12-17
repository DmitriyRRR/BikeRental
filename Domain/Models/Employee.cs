using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int LocationId { get; set; }

        [AllowedValues(Status.Active, Status.InActive, 
            ErrorMessage = "Invalid status value. Only 'Active' or 'InActive' are allowed.")]
        public Status IsActive { get; set; }
    }
}
