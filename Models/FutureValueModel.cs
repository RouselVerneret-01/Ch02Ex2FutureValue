using System.ComponentModel.DataAnnotations;

namespace Ch02Ex2FutureValue.Models
{
    public class FutureValueModel
    {
        [Required(ErrorMessage = "Required")]
        public decimal MonthlyInvestment { get; set; }

        [Required(ErrorMessage = "Required")]
        public decimal YearlyInterestRate { get; set; }

        [Required(ErrorMessage = "Required")]
        public int Years { get; set; }

        public decimal FutureValue { get; set; }

        public void CalculateFutureValue()
        {
            decimal monthlyRate = YearlyInterestRate / 12 / 100;
            int months = Years * 12;

            FutureValue = 0;

            for (int i = 0; i < months; i++)
            {
                FutureValue = (FutureValue + MonthlyInvestment) * (1 + monthlyRate);
            }
        }
    }
}