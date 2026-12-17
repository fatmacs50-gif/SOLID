
using SingelResponsibility.AFter;

namespace SingelResponsibility
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TestWithSRP();
            Console.ReadKey();

        }

     /*  private static void TestWithoutSRP()
        {
            var account =
                new Before.Account("Reem", "reem@example.com", 10000);
            account.MakeTransaction(500);
            account.MakeTransaction(-11000);
        }
        */
      
        private static void TestWithSRP()
        {
            var account =
                new AFter.Account("Reem", "reem@example.com", 10000);
            AccountService accountService = new AFter.AccountService();
            accountService.Deposit( account ,500);
            accountService.Withdraw( account ,11000);
        }







    }
}



     