using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp23
{
    internal class CheckingAccount
    {

        private int banknumber;
        private int branchnumber;
        private int accountnumber;
        private string idcardnumber;
        private double balance;
        private double withdrawallimit;

        public CheckingAccount(int banknumber, int branchnumber, int accountnumber, string idcardnumber , double balance)
        {
            this.banknumber = banknumber;
            this.branchnumber = branchnumber;
            this.accountnumber = accountnumber;
            this.idcardnumber = idcardnumber;
            this.balance = balance;
        }

        public CheckingAccount(int banknumber, int branchnumber, int accountnumber, string idcardnumber, double balance, double withdrawallimit)
        {
            this.banknumber = banknumber;
            this.branchnumber = branchnumber;
            this.accountnumber = accountnumber;
            this.idcardnumber = idcardnumber;
            this.balance = balance;
            this.withdrawallimit = withdrawallimit;
        }

         public int GetBankNumber() => banknumber;
        public int GetBranchNumber() => branchnumber;
        public int GetAccountNumber() => accountnumber;
        public string GetOwnerID() => idcardnumber;
        public double GetBalance() => balance;
        public double GetOverdraftLimit() => withdrawallimit;

        public void SetWithdrawallimit(double withdrawallimit)
        {
            if (withdrawallimit < 0)
            {
                Console.WriteLine("can't be in a debt ");
                this.withdrawallimit = 0;
            }
            else
            {
                this.withdrawallimit = withdrawallimit;
            }
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited {amount}₪. New balance: {balance}₪.");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive!");
            }
        }

        public bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive!");
                return false;
            }

            if (balance - amount >= -withdrawallimit)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount}₪. New balance: {balance}₪.");
                return true;
            }
            else
            {
                Console.WriteLine("Insufficient funds (including overdraft limit)!");
                return false;
            }
        }

        public override string ToString()
        {
            return $"Bank: {banknumber}, Branch: {branchnumber}, Account: {accountnumber}\n" +
                   $"Owner ID: {idcardnumber}\n" +
                   $"Balance: {balance}₪, Overdraft Limit: {withdrawallimit}₪";
        }




    }
}
