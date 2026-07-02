namespace MongoAPI.Models
{
 public class PassengerResult
    {
        public string PassengerName { get; set; } = null!;
        public double TotalWeight { get; set; }
        public decimal TotalPayment { get; set; }
    }
}