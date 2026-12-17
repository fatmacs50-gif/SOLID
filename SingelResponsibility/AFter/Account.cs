using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingelResponsibility.AFter
{
    internal class Account // container 
    {
        
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public decimal Balance { get; set; }  //الرصيد الحالي


            public Account(string name, string email, decimal balance)
            {
                Name = name;
                Email = email;
                Balance = balance;
            }

    }
}
