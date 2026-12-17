using OpenClosedPrinciple.Before;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple.After
{
    // Closed for modification , open for extension
    abstract class Question
    {
        public string Title { get; set; } = string.Empty;
      
        public int Mark { get; set; }
        public abstract void  Print();
       


    }
}
