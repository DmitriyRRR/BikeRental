namespace Domain.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int BikeId { get; set; }
        public int CustomerId { get; set; }
        public DateTimeOffset StartedAt { get; set; }
        public DateTimeOffset DueAt { get; set; }
        public DateTimeOffset? ReturnedAt { get; set; }
        public int StartLocationId { get; set; }
        public int? ReturnLocationId { get; set; }
        public decimal PricePerDay { get; set; }
        public int PaidDays { get; set; }
        public int? ReceiveByEmployeeId { get; set; }
        public int IssueByEmployeeId { get; set; }
        public decimal RentFee { get; set; }
        public decimal? LateFee { get; set; }
    }
}
