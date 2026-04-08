using System.ComponentModel.DataAnnotations;

namespace PayDown.Models
{
    public class Loan
    {
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = $"Purchase amount must be at least $1")]
        public double PurchaseAmount { get; set; }
        [Required]
        [Range(0.0, 100, MinimumIsExclusive =true,  ErrorMessage = $"Interest Rate must be between 0 and 100")]
        public double Rate { get; set; }
        [Required]
        [Range(1,100, ErrorMessage = "Term must be between 1 and 100 years")]
        public int Term { get; set; }
        public double Payment { get; set; }
        public double TotalInterest { get; set; }
        public double TotalCost { get; set; }

        public List<LoanPayment> Payments { get; set; } = new List<LoanPayment>();
    }
}
