using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;

namespace Domain.Models
{
    public class Bike
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }

        [AllowedValues(Status.Available, Status.Rented, Status.Maintenance, 
            ErrorMessage = "Invalid status value. Only 'Available', 'Rented', or 'Maintenance' are allowed.")]
        public Status Status { get; set; }

        public int CategoryId { get; set; }

        public int LocationId { get; set; }
    }
}
