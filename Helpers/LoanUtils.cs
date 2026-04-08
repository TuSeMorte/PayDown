using PayDown.Models;
using System.Runtime.CompilerServices;

namespace PayDown.Helpers
{
    public static class LoanUtils
    {
        /// <summary>
        /// Calculate monthly payment schedule for a loan
        /// </summary>
        /// <param name="loan"></param>
        /// <returns>a Loan Object</returns>
        public static Loan GetPayments(Loan loan)
        {
            loan.Payments.Clear();
            //Calc Payment
            loan.Payment = CalcPayment(loan.PurchaseAmount, loan.Rate, loan.Term);

            // variables to hold the total interest and balance
            var loanMonths = loan.Term * 12;
            double balance = loan.PurchaseAmount;
            double totalInterest = 0;
            double monthlyPrinciple = 0;
            double monthlyInterest = 0;
            double monthlyRate = CalcMonthlyRate(loan.Rate);

            for (int month = 1; month <= loanMonths; month++)
            {
                monthlyInterest = CalcMonthlyInterest(balance, monthlyRate);
                totalInterest += monthlyInterest;
                monthlyPrinciple = loan.Payment - monthlyInterest;
                balance -= monthlyPrinciple;

                LoanPayment loanPayment= new LoanPayment();
                loanPayment.Month = month;
                loanPayment.Payment = loan.Payment;
                loanPayment.MonthlyPrinciple = monthlyPrinciple;
                loanPayment.MonthlyInterest = monthlyInterest;
                loanPayment.Balance = balance < 0 ? 0 : balance;
                // add to the list
                loan.Payments.Add(loanPayment);
            }

            loan.TotalInterest = totalInterest;
            loan.TotalCost = loan.PurchaseAmount + totalInterest;
            return loan;
        }
        /// <summary>
        /// Calculates a payment for a simple intereset loan
        /// </summary>
        /// <param name="Amount">Loan Amount</param>
        /// <param name="rate">Annualized Rate as a double</param>
        /// <param name="term">Term in years</param>
        /// <returns>A Monthly Payment as a double</returns>
        public static double CalcPayment(double amount, double rate, double term )
        {
            var monthlyRate = CalcMonthlyRate(rate);
            var months = term * 12;
            var paymnet = (amount * monthlyRate) / (1 - Math.Pow(1 + monthlyRate, -months));
            return paymnet;
        }



        public static double CalcMonthlyRate(double Rate)
        {
            return Rate / 1200;
        }

        public static double CalcMonthlyInterest(double balance, double monthlyRate)
        {
            return balance * monthlyRate;
        }
    }

}
