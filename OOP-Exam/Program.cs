using System;

namespace OOP_Exam
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(10, "C# Programming");
            subject.CreateExam();

            StartExamSession(subject.SubjectExam);

            WaitForExit();
        }

        #region Helper Methods
        /// <summary>
        /// Prompts user to start the exam and runs it if confirmed.
        /// </summary>
        private static void StartExamSession(Exam? exam)
        {
            Validator.ClearScreen();

            char startChoice = Validator.GetValidChar("Do You Want To Start Exam (Y | N)", 'Y', 'N');

            if (startChoice == 'Y')
            {
                Validator.ClearScreen();
                exam?.ShowExam();
            }
            else
            {
                Console.WriteLine("\nExam cancelled. Thank you.");
            }
        }

        /// <summary>
        /// Keeps the console window open when running interactively.
        /// </summary>
        private static void WaitForExit()
        {
            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }
        #endregion
    }
}
