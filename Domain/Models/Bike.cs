using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain.Models
{
    public class Bike
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public bool IsAvailable { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        [ForeignKey("Location")]
        public int LocationId { get; set; } = 0;
    }
}
