using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace LiskvoSubstitutionPrinciple.After
{
    internal class FixedDepositAccount : Account
    {
        public FixedDepositAccount(string name, decimal balance) : base(name, balance)
        {
        }
        public override void Deposit(decimal amount)
        {
            Balance += amount;


        }

    }



 }
