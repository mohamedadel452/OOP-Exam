using System;

namespace OOP_Exam
{
    /// <summary>
    /// Base abstract class representing a question.
    /// </summary>
    public abstract class Question
    {
        #region Properties
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }
        public Answer? UserAnswer { get; set; }
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes question with header, body, mark, and answer capacity.
        /// </summary>
        protected Question(string? header, string? body, int mark, int answerCount)
        {
            Header = header ?? string.Empty;
            Body = body ?? string.Empty;
            Mark = mark;
            AnswerList = new Answer[answerCount];
            RightAnswer = new Answer();
            UserAnswer = null;
        }
        #endregion

        #region Abstract Methods
        /// <summary>
        /// Interactively creates and configures the question.
        /// </summary>
        public abstract void Create(int questionNumber);
        #endregion

        #region Methods
        /// <summary>
        /// ask user for common question details (body and mark).
        /// </summary>
        protected static (string Body, int Mark) SetQuestionDetails(int questionNumber)
        {
            string body = Validator.GetValidString($"Please enter question {questionNumber} body:");
            int mark = Validator.GetPositiveInt($"Please enter question {questionNumber} mark:");
            return (body, mark);
        }

        /// <summary>
        /// Displays the question And  choices.
        /// </summary>
        public virtual void DisplayQuestion()
        {
            Console.WriteLine($"{Header}:    Mark {Mark}");
            foreach (var answer in AnswerList)
            {
                if (answer != null)
                    Console.WriteLine(answer);
            }
        }

        /// <summary>
        /// Displays the question and captures user's answer.
        /// </summary>
        public void ShowAndAnswer(int questionNumber)
        {
            Console.WriteLine($"Question {questionNumber}: {Body}");
            DisplayQuestion();

            int answerId = Validator.GetValidInt("Enter your answer ID:", 1, AnswerList.Length);
            UserAnswer = AnswerList[answerId - 1];
        }

        /// <summary>
        /// Displays question result with student answer vs correct answer.
        /// </summary>
        public void DisplayResult(int questionNumber)
        {
            Console.WriteLine($"Question {questionNumber}: {Body}");
            Console.WriteLine($"Your Answer => {UserAnswer?.AnswerText}");
            Console.WriteLine($"Correct Answer => {RightAnswer?.AnswerText}");
            Console.WriteLine();
        }

        /// <summary>
        /// Checks if student's answer matches the right answer.
        /// </summary>
        public virtual bool IsCorrect()
        {
            return UserAnswer != null && RightAnswer != null && UserAnswer.AnswerId == RightAnswer.AnswerId;
        }
        #endregion

        #region Overrides
        /// <summary>
        /// Returns question summary string.
        /// </summary>
        public override string ToString()
        {
            return $"{Header}:    Mark {Mark}\n{Body}";
        }
        #endregion
    }
}
