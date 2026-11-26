using System;

namespace OOP_Exam
{
    /// <summary>
    /// Represents a True/False question with 2 choices.
    /// </summary>
    public class TrueFalseQuestion : Question
    {
        #region Constructors
        /// <summary>
        /// Default constructor initializing predefined choices.
        /// </summary>
        public TrueFalseQuestion() : base("True | False Question", string.Empty, 0, 2)
        {
            AnswerList[0] = new Answer(1, "True");
            AnswerList[1] = new Answer(2, "False");
        }

        /// <summary>
        /// Initializes a True/False question and sets up predefined choices.
        /// </summary>
        public TrueFalseQuestion(string body, int mark) : this()
        {
            Body = body;
            Mark = mark;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Interactively creates and configures a True/False question.
        /// </summary>
        public override void Create(int questionNumber)
        {
            var (body, mark) = SetQuestionDetails(questionNumber);
            Body = body;
            Mark = mark;

            int rightAnswerId = Validator.GetValidInt(
                "Please enter the ID of the correct answer (1 for True, 2 for False):", 1, 2);
            RightAnswer = AnswerList[rightAnswerId - 1];
        }
        #endregion
    }
}
