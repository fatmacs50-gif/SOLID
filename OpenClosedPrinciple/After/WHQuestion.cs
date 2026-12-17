namespace OpenClosedPrinciple.After
{
    class WHQuestion : Question
    {
        public override void Print()
        {
            Console.WriteLine($"{Title} [{Mark}]");
            Console.WriteLine("  ______");
            Console.WriteLine("  ______");
            Console.WriteLine("  ______");
        }
    }
}
