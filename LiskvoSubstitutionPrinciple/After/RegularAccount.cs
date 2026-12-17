namespace LiskvoSubstitutionPrinciple.After
{
    class RegularAccount : Account
    {
        public RegularAccount(string name, decimal balance) : base(name, balance)
        {
            Name = name;
            Balance = balance;
        }

        public override void Deposit(decimal amount)
        {
            Balance += amount;
        }
        public virtual void Withdraw(decimal amount)
        {
            Balance -= amount;
        }
    }
}
