using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SingelResponsibility.AFter
{
    internal class EmailClient
    {
        public void SendEmail(Account account, string transactionMessage)
        {

            // mock process for sending email
            Console.WriteLine(
            $"\n\n\t\t To: {account.Email}" +
            $"\n\t\t Subject: Fake Bank Account Activity" +
            $"\n\t\t Dear {account.Name}," +
            "\n\n\t\t\t\t A recent activity on your account occures at " +
            "\n\t\t\t\t\t ===> {0}" +
            $"\n\n\t\t Thank You,\n\t\t Fake Bank." +
            "\n\n\t\t\t-----------------",
            transactionMessage
        );
        }
    }
}
