using System;

namespace LiskvoSubstitutionPrinciple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var account = new After.CheckingAccount("Fatma", 10_000); // اصلا ممنوع السحب منه 
            account.Withdraw(1000);
            Console.ReadKey();
        }
    }
}
