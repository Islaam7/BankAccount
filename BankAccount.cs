using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountsApp
{
    public class BankAccount
    {
        public string Owner { get; private set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get; protected set; }

        public BankAccount(String Owner) { 
            this.Owner = Owner;
            this.AccountNumber = Guid.NewGuid();
            this.Balance = 0;

        }
        public virtual string Deposite(decimal amount) {

            if (amount <= 0)
            {
                return "You can not deposite $" + amount;
            }
            else if (amount > 20000)
            {
                return "AML Deposite Limit Reached";

            }
            else {
                Balance += amount;
                return "Deposite completed successfully";                          
            }
        }
        public virtual string Withdraw(decimal amount) {

            if (amount <= 0)
            {
                return "You can not withdraw $" + amount;
            }
            else if (amount > Balance)
            {
                return "You don't have enough money";

            }
            
                Balance -= amount;
                return "Withdraw completed successfully";                          
            
        }
        


    }
}
