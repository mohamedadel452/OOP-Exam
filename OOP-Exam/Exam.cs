using System;
using System.Diagnostics;

namespace OOP_Exam
{
    /// <summary>
    /// Base abstract class representing an exam.
    /// </summary>
    public abstract class Exam
    {
        #region Properties
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public abstract string ExamType { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes an exam with time and question count.
        /// </summary>
        protected Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new Question[numberOfQuestions];
        }
        #endregion

        #region Abstract Methods
        /// <summary>
        /// Creates and populates questions according to specific exam rules.
        /// </summary>
        public abstract void CreateQuestions();
        #endregion

        #region Methods
        /// <summary>
        /// Runs the exam and shows results upon completion.
        /// </summary>
        public virtual void ShowExam()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            TakeExam();

            stopwatch.Stop();

            ShowResults(stopwatch.Elapsed);
        }

        /// <summary>
        /// Iterates over questions and takes student answers.
        /// </summary>
        private void TakeExam()
        {
            Console.WriteLine(ExamType);
            for (int i = 0; i < Questions.Length; i++)
            {
                Questions[i]?.ShowAndAnswer(i + 1);
            }
        }

        /// <summary>
        /// Displays final exam report, answers, score, and elapsed time.
        /// </summary>
        private void ShowResults(TimeSpan elapsedTime)
        {
            Validator.ClearScreen();
            Console.WriteLine($"{ExamType} Results:");

            int userScore = 0;
            int totalMarks = 0;

            for (int i = 0; i < Questions.Length; i++)
            {
                var question = Questions[i];
                if (question != null)
                {
                    question.DisplayResult(i + 1);
                    totalMarks += question.Mark;
                    if (question.IsCorrect())
                    {
                        userScore += question.Mark;
                    }
                }
            }

            Console.WriteLine($"Your Grade is {userScore} from {totalMarks}");
            Console.WriteLine($"Time = {elapsedTime}");
            Console.WriteLine("Thank you");
        }
        #endregion

        #region Overrides
        /// <summary>
        /// Returns exam summary string.
        /// </summary>
        public override string ToString()
        {
            return $"{ExamType} - Time: {Time} min(s), Questions: {NumberOfQuestions}";
        }
        #endregion
    }
}
