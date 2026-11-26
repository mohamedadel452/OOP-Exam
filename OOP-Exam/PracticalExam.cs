using System;

namespace OOP_Exam
{
    /// <summary>
    /// Represents a practical exam containing only MCQ questions.
    /// </summary>
    public class PracticalExam : Exam
    {
        #region Properties
        public override string ExamType => "Practical Exam";
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a practical exam with time and question count.
        /// </summary>
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }
        #endregion

        #region Question Creation
        /// <summary>
        /// Configures practical exam questions (MCQ only).
        /// </summary>
        public override void CreateQuestions()
        {
            for (int i = 0; i < NumberOfQuestions; i++)
            {
                Console.WriteLine($"Enter details for question {i + 1}:");
                Questions[i] = new McqQuestion();
                Questions[i].Create(i + 1);
                Validator.ClearScreen();
            }
        }
        #endregion
    }
}
