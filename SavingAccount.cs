using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountsApp 
{
    internal class SavingAccount : BankAccount
    {
        public decimal InterestRate { get; private set; }
        public SavingAccount(string owner, decimal interestRate):base(owner)
        {             
           InterestRate = interestRate;
        }
        public override string Deposite(decimal amount)
        {
            if (amount <= 0)
            {
                return "You can not deposite $" + amount;
            }
            else if (amount > 20000)
            {
                return "AML Deposite Limit Reached";

            }
            else
            {
                decimal interestAmount = (InterestRate / 100) * amount;
                Balance += amount + interestAmount;
                return "Deposite completed successfully";
            }
        }
    }
}
