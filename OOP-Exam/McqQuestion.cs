using System;

namespace OOP_Exam
{
    /// <summary>
    /// Represents a Multiple Choice Question (MCQ) with 4 choices.
    /// </summary>
    public class McqQuestion : Question
    {
        #region Constructors
        /// <summary>
        /// Default constructor.
        /// </summary>
        public McqQuestion() : base("MCQ Question", string.Empty, 0, 4)
        {
        }

        /// <summary>
        /// Initializes an MCQ question with 4 choices capacity.
        /// </summary>
        public McqQuestion(string body, int mark) 
            : base("MCQ Question", body, mark, 4)
        {
        }
        #endregion

        #region Methods
        /// <summary>
        /// Interactively creates and configures an MCQ question.
        /// </summary>
        public override void Create(int questionNumber)
        {
            var (body, mark) = SetQuestionDetails(questionNumber);
            Body = body;
            Mark = mark;

            Console.WriteLine("Choices of Question:");
            for (int i = 0; i < 4; i++)
            {
                string choice = Validator.GetValidString($"Please enter choice number {i + 1}:");
                AnswerList[i] = new Answer(i + 1, choice);
            }

            int rightAnswerId = Validator.GetValidInt(
                "Please enter the ID of the correct answer (1 to 4):", 1, 4);
            RightAnswer = AnswerList[rightAnswerId - 1];
        }
        #endregion
    }
}
