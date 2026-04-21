using System;
using static System.Net.Mime.MediaTypeNames;

namespace ATM_System
{
    /*Things to display
    ~ Header
    ~ Ask name
    ~ "Welcome" + Name
    ~ ask for account balance
    ~ ask withdraw amount
    ~ show if success or not
    ~ show updated balance
    ~ time n date of transaction
    */

    class Program
    {
        double Balance;
        double Withdraw;
        double UpdatedBalance;

        static void Main(string[] args)
        {
            Console.WriteLine("===== CTU SIMPLE ATM SYSTEM ===== \n");

            Console.WriteLine("Please enter your name: ");
            string Name = Console.ReadLine();

            Console.WriteLine("\nWELCOME " + Name.ToUpper(),"\n");

            try
            {
                Console.WriteLine("Enter your account balance: ");
                double Balance = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Enter the amount you wish to withdraw: ");
                double Withdraw = Convert.ToDouble(Console.ReadLine());

                double UpdatedBalance = (Balance - Withdraw);

                //if for success
                if (UpdatedBalance <= 0)
                {
                    Console.WriteLine("Withdraw Unsuccessful. Invalid funds.");
                }
                else
                {
                    Console.WriteLine("Withdraw Successful!");

                    Console.WriteLine("Your updated balance is: " + UpdatedBalance);

                    Console.WriteLine("Transaction Time: " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"));
                }

            }
            catch
            {
                Console.WriteLine("Invalid Input! Please enter valid amount.");
            }
            
        }
    }
}