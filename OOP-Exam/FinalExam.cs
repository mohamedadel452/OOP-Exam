using System;

namespace OOP_Exam
{
    /// <summary>
    /// Represents a final exam containing MCQ and True/False questions.
    /// </summary>
    public class FinalExam : Exam
    {
        #region Properties
        public override string ExamType => "Final Exam";
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a final exam with time and question count.
        /// </summary>
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {
        }
        #endregion

        #region Question Creation
        /// <summary>
        /// Configures final exam questions (supports both MCQ and True/False).
        /// </summary>
        public override void CreateQuestions()
        {
            for (int i = 0; i < NumberOfQuestions; i++)
            {
                Console.WriteLine($"Enter details for question {i + 1}:");
                int qType = Validator.GetValidInt(
                    "Choose question type: 1 for MCQ, 2 for True/False:", 1, 2);

                Validator.ClearScreen();

                Questions[i] = (qType == 1)
                    ? new McqQuestion()
                    : new TrueFalseQuestion();

                Questions[i].Create(i + 1);

                Validator.ClearScreen();
            }
        }
        #endregion
    }
}
