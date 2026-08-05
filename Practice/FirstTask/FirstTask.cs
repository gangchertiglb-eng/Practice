using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.FirstTask
{
    internal class FirstTask
    {
        public string CalculateInterest(
            double initialDeposit, 
            int years, 
            double interestRate)
        {
            double amount = initialDeposit;

            var result = new StringBuilder();

            for(var year = 1; year <= years; year++)
            {
                amount += amount * interestRate / 100;

                result.AppendLine($"Год {year}: {amount:F2} руб.");
            }
            
            return result.ToString();
        }
    }
}
