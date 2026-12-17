using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.Before
{
    internal class Question
    {
        public string Title { get; set; } = string.Empty;
        public QuestionType QuestionType { get; set; } 
        public int Mark { get; set; }
        public List<string> Choices { get; set; } =new List<string>();
    }
}
