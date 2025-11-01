using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp23
{
    internal class SavingAccount
    {

        private int bankNumber;
        private int branchNumber;
        private int accountNumber;
        private string idcardnumber;
        private double balance;
        private Date endDate;

        public SavingAccount(int banknumber, int branchnumber, int accountnumber, string idcardnumber, double balance , Date endDate)
        {
            this.bankNumber = banknumber;
            this.branchNumber = branchnumber;
            this.accountNumber = accountnumber;
            this.idcardnumber = idcardnumber;
            this.balance = balance;
            this.endDate = endDate;
        }

        public int GetBankNumber()
        {
            return this.bankNumber;
        }

        public int GetBranchNumber()
        {
            return this.branchNumber;
        }

        public int GetAccountNumber()
        {
            return this.accountNumber;
        }

        public string GetIdcardnumber()
        {
            return this.idcardnumber;
        }

        public double GetBalance()
        {
            return this.balance;
        }

        public Date GetEndDate()
        {
            return this.endDate;
        }

        public void SetEndDate(Date newEndDate)
        {
            if (newEndDate == null)
            {
                Console.WriteLine("End date cannot be null!");
            }
            else
            {
                this.endDate = newEndDate;
            }
        }


        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                this.balance += amount;
                Console.WriteLine($"Deposited {amount}₪. New balance: {this.balance}₪.");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive!");
            }
        }
        public bool Withdraw(Date withdrawDate)
        {
            if (withdrawDate.CompareTo(this.endDate) >= 0)
            {
                Console.WriteLine($"Withdraw successful! You withdrew {this.balance}₪.");
                this.balance = 0; 
                return true;
            }
            else
            {
                Console.WriteLine("Cannot withdraw yet! End date has not been reached.");
                return false;
            }
        }
        public override string ToString()
        {
            return "Bank: " + this.bankNumber +
                   ", Branch: " + this.branchNumber +
                   ", Account: " + this.accountNumber + "\n" +
                   "Owner ID: " + this.idcardnumber + "\n" +
                   "Balance: " + this.balance + "₪, " +
                   "End of Saving Date: " + this.endDate.ToString();
        }
    }
}

