using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.After
{
    internal class Quiz
    {
        private List<Question> _questions;
        public Quiz(List<Question> questions)
        {
            _questions = questions;
        }
        public void Print()
        {
            foreach (var question in _questions)
            {
                question.Print();
                Console.WriteLine();
            }
        }
    }
    
    
}
