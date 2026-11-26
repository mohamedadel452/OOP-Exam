using System;

namespace OOP_Exam
{
    /// <summary>
    /// Represents an academic subject associated with an exam.
    /// </summary>
    public class Subject
    {
        #region Properties
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam? SubjectExam { get; set; }
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a subject with an ID and name.
        /// </summary>
        public Subject(int subjectId, string? subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName ?? string.Empty;
        }
        #endregion

        #region Exam Creation
        /// <summary>
        /// Gathers exam info and delegates questions creation to the exam instance.
        /// </summary>
        public void CreateExam()
        {
            int examType = Validator.GetValidInt(
                "Enter the type of exam (1 for Practical, 2 for Final):", 1, 2);

            int time = Validator.GetValidInt(
                "Please enter the time for the exam (30 to 180 minutes):", 30, 180);

            int numberOfQuestions = Validator.GetPositiveInt(
                "Please enter the number of questions:");

            SubjectExam = (examType == 1)
                ? new PracticalExam(time, numberOfQuestions)
                : new FinalExam(time, numberOfQuestions);

            Validator.ClearScreen();

            // Polymorphic delegation: each exam sets up its own questions
            SubjectExam.CreateQuestions();
        }
        #endregion

        #region Overrides
        /// <summary>
        /// Returns subject summary string.
        /// </summary>
        public override string ToString()
        {
            return $"Subject ID: {SubjectId}, Subject Name: {SubjectName}";
        }
        #endregion
    }
}
