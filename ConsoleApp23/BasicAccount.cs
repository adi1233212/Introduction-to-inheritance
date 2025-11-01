using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp23
{
    internal class BasicAccount
    {

        private int bankNumber;
        private int branchNumber;
        private int accountNumber;
        private string idcardnumber;
        private double balance;

        public BasicAccount(int bankNumber, int branchNumber, int accountNumber, string idcardnumber, double balance)
        {
            this.bankNumber = bankNumber;
            this.branchNumber = branchNumber;
            this.accountNumber = accountNumber;
            this.idcardnumber = idcardnumber;
            this.balance = balance;
        }


        public int GetBankNumber() { return this.bankNumber; }
        public int GetBranchNumber() { return this.branchNumber; }
        public int GetAccountNumber() { return this.accountNumber; }
        public string GetIdcardnumber() { return this.idcardnumber; }
        public double GetBalance() { return this.balance; }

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


        public override string ToString()
        {
            return "Bank: " + this.bankNumber +
                   ", Branch: " + this.branchNumber +
                   ", Account: " + this.accountNumber + "\n" +
                   "Owner ID: " + this.idcardnumber + ", Balance: " + this.balance + "₪";
        }
    }

}
