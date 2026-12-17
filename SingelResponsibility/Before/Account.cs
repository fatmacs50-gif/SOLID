using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;

namespace SingelResponsibility.Before
{
    public  class Account
    {
        public string Name { get; set; } = string.Empty;
        public  string Email { get; set; } =string.Empty;
        public decimal Balance { get; set; }  //الرصيد الحالي


        public Account(string name, string email, decimal balance)
        {
            Name = name;
            Email = email;
            Balance = balance;
        }

        public void MakeTransaction(decimal amount) // amount +/-
        {
            var transactionMessage = "";

            // handle withdraw
            if (amount < 0)
            {
                if (Balance < Math.Abs(amount))
                {
                    transactionMessage =
                    $"OVERDRAFT when trying to withdraw " +
                    $"{Math.Abs(amount).ToString("C2")}," +
                    $" current balance {Balance.ToString("C2")}";
                }

                else
                {
                    // handle withdraw
                    Balance -= amount;
                    transactionMessage =
                        $"OK Withdraw {Math.Abs(amount).ToString("C2")}" +
                        $", current balance {Balance.ToString("C2")}";
                }
            }
            else
            {
                // handle deposit
                if (amount > 0)
                {
                    this.Balance += amount;

                    transactionMessage =
                        $"OK Deposit {amount.ToString("C2")}" +
                        $", current balance {Balance.ToString("C2")}";
                }
            }

            // mock process for sending email
                Console.WriteLine(
                $"\n\n\t\t To: {Email}" +
                $"\n\t\t Subject: Fake Bank Account Activity" +
                $"\n\t\t Dear {Name}," +
                "\n\n\t\t\t\t A recent activity on your account occures at " +
                "\n\t\t\t\t\t ===> {0}" +
                $"\n\n\t\t Thank You,\n\t\t Fake Bank." +
                "\n\n\t\t\t-----------------",
                transactionMessage
            );
        }
        // الكلاس دا بيعمل اكتر من حاجه وده مخالف لمبدأ المسؤولية الواحدة لان الكلاس دا بيعمل حاجتين الاولى هيه التعامل مع الحساب والتانيه هيه ارسال الايميلات وده بيخلي الكلاس دا صعب التعديل او الصيانة لو حصل اي تغيير في طريقة ارسال الايميلات او طريقة التعامل مع الحسابات

    }
}
