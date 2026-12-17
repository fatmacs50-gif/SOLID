using OpenClosedPrinciple.After;
using System;
using System.Collections.Generic;

namespace OpenClosedPrinciple.Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var quiz = new After.Quiz(After.QuestionBank.Generate());

            quiz.Print();

            Console.ReadKey();
        }
    }
}