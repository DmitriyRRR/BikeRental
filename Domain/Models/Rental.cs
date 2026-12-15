using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int BikeId { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartadAt { get; set; }
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public int StartLocationId { get; set; }
        public int? ReturnLocationId { get; set; }
        public decimal PricePerDay { get; set; }
        public int PaidDays { get; set; }
        public int ReceiveByEmployeeId { get; set; }
        public int? ReturnByEmployeeId { get; set; }
        public decimal RentFee { get; set; }
        public decimal? LateFee { get; set; }
    }
}
