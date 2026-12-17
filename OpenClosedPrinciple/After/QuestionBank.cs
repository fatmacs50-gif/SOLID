using OpenClosedPrinciple.Before;
using System;
using System.Collections.Generic;

namespace OpenClosedPrinciple.After
{
    
    internal   static class QuestionBank
    {
        public static List<Question> Generate()
        {
            return new List<Question>
            {
                new WHQuestion
                {
                    Title = "What is the four pillars of OOP?",
                
                    Mark = 8
                },
                new MultipleChoiceQuestion
                {
                    Title = "Which of the following are value types?",
                   
                    Mark = 6,
                    Choices = new List<string>
                    {
                        "A: Integer",
                        "B: Array",
                        "C: Single",
                        "D: String",
                        "E: Long"
                    }
                },
                new TrueFalseQuestion
                {
                    Title = "Earth is Bigger than sun?",
                  
                    Mark = 4
                },
                
                new WHQuestion
                {
                    Title = "Explain the Open/Closed Principle in SOLID.",
                 
                    Mark = 10
                },
                new MultipleChoiceQuestion
                {
                    Title = "Which keyword prevents a class from being inherited in C#?",
                 
                    Mark = 5,
                    Choices = new List<string>
                    {
                        "A: static",
                        "B: sealed",
                        "C: abstract",
                        "D: virtual"
                    }
                },
                new TrueFalseQuestion
                {
                    Title = "Interfaces in C# can contain fields.",
                    Mark = 3
                },

                new MatchQuestion
                {
                    Title = "Match the following programming languages with their creators:",
                    Mark = 7,
                    Rows = new Dictionary<string, string>
                    {
                        { "A: Python",      "1: Guido van Rossum" },
                        { "B: Java" ,        "2: James Gosling" },
                        { "C: C#" ,         "3: Anders Hejlsberg" },
                        { "D: Ruby",        "4: Yukihiro Matsumoto" }
                    }
                }
            };
        }
    }
}
// لو انا حبيت اضيف نوع جديد من الاسئلة لازم اعدل على كلاس الكويز و اضيف case جديد في ال switch statement و ده مخالف لمبدأ Open/Closed Principle
// يعني هضطر اروح اعدل  ف اكتر من مكان لو انا حبيت اضيف نوع جديد من الاسئلة و ده مخالف لمبدأ Open/Closed Principle
// Closed for modification , open for extension


