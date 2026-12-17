using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.Before
{
    class Quiz
    {
        public List<Question> Questions { get; }

        public Quiz(List<Question> questions)
        {
            this.Questions = questions;
        }

        public void Print()
        {
            foreach (var q in Questions)
            {
                //كل سوال له نوع معين من الطباعة حسب نوعه

                Console.WriteLine($"{q.Title} [{q.Mark}]");
                switch (q.QuestionType)
                {
                    case QuestionType.WH: // هسبله مسافه 
                        Console.WriteLine("  ______");
                        Console.WriteLine("  ______");
                        Console.WriteLine("  ______");
                        break;

                    case QuestionType.TrueFalse:
                        Console.WriteLine("  1. T");
                        Console.WriteLine("  2. F");
                        break;

                    case QuestionType.MultipleChoice:
                        foreach (var choice in q.Choices)
                        {
                            Console.WriteLine($"  {choice}");
                        }
                        break;

                    default: 
                        break;

                }
            }
            Console.WriteLine("\n\n");
        }
    }
}
// المطلوب اني معدلش هنا 