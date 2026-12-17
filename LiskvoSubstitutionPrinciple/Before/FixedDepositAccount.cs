using System;
using System.Collections.Generic;
namespace LiskvoSubstitutionPrinciple.Before
{
    class FixedDepositAccount : Account
    {
        public FixedDepositAccount(string name, decimal balance) : base(name, balance)
        {
        }
        public override void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public override void Withdraw(decimal amount)
        {
            throw new NotImplementedException("Withdraw is not allowed for Fixed Deposit Account");
        }

    }
}
