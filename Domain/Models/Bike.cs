using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models
{
    public class Bike
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public enum IsAvailable 
        {
            Available,
            Rented,
            Maintenance
        }

        public int CategoryId { get; set; }

        public int LocationId { get; set; }
    }
}
