using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp23
{
    internal class Program
    {
        static void Main(string[] args)
        {

            CheckingAccount acc1 = new CheckingAccount(12, 345, 678901, "123456789", 1000);

            Console.WriteLine("Initial Account Details:");
            Console.WriteLine(acc1.ToString());


            Console.WriteLine("Depositing 500₪...");
            acc1.Deposit(500);



            Console.WriteLine("Withdrawing 300₪...");
            bool success1 = acc1.Withdraw(300);
            Console.WriteLine($"Withdrawal successful? {success1}\n");


            Console.WriteLine("Attempting to withdraw 2000₪ (should fail)...");
            bool success2 = acc1.Withdraw(2000);
            Console.WriteLine($"Withdrawal successful? {success2}\n");


            CheckingAccount acc2 = new CheckingAccount(33, 101, 555777, "987654321", 200, 1000);
            Console.WriteLine("Created another account with overdraft limit of 1000₪");
            Console.WriteLine(acc2.ToString());
            Console.WriteLine();

            Console.WriteLine("Withdrawing 1000₪ (within overdraft limit)...");
            bool success3 = acc2.Withdraw(1000);
            Console.WriteLine($"Withdrawal successful? {success3}\n");

            Console.WriteLine("Final Account Details:");
            Console.WriteLine(acc1.ToString());
            Console.WriteLine(acc2.ToString());



            Date end = new Date(31, 12, 2025);
            SavingAccount sa = new SavingAccount(12, 345, 678901, "123456789", 10000, end);

            Console.WriteLine("Initial Saving Account:");
            Console.WriteLine(sa.ToString());



            sa.Deposit(5000);
            Date earlyWithdraw = new Date(1, 6, 2025);
            bool result1 = sa.Withdraw(earlyWithdraw);
            Console.WriteLine("Withdraw before end date: " + result1);



            Date finalWithdraw = new Date(1, 1, 2026);
            bool result2 = sa.Withdraw(finalWithdraw);
            Console.WriteLine("Withdraw after end date: " + result2);


            Console.WriteLine("Final Account Details:");
            Console.WriteLine(sa.ToString());


            BasicAccount basicAcc = new BasicAccount(12, 345, 678901, "123456789", 1000);


            Console.WriteLine("Initial Account Details:");
            Console.WriteLine(basicAcc.ToString());
            Console.WriteLine();


            Console.WriteLine("Depositing 500₪...");
            basicAcc.Deposit(500);
            Console.WriteLine();


            Console.WriteLine("Trying to deposit -200₪ (should fail)...");
            basicAcc.Deposit(-200);
            Console.WriteLine();


            Console.WriteLine("Checking getters:");
            Console.WriteLine("Bank Number: " + basicAcc.GetBankNumber());
            Console.WriteLine("Branch Number: " + basicAcc.GetBranchNumber());
            Console.WriteLine("Account Number: " + basicAcc.GetAccountNumber());
            Console.WriteLine("Owner ID: " + basicAcc.GetIdcardnumber());
            Console.WriteLine("Balance: " + basicAcc.GetBalance() + "₪");
            Console.WriteLine();

            Console.WriteLine("Final Account Details:");
            Console.WriteLine(basicAcc.ToString());
        }
    }
}


