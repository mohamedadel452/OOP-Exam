using System;

namespace OOP_Exam
{
    /// <summary>
    /// Represents a question answer choice.
    /// </summary>
    public class Answer
    {
        #region Properties
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor chaining to parameterized constructor.
        /// </summary>
        public Answer() : this(0, string.Empty)
        {
        }

        /// <summary>
        /// Initializes an answer with an ID and text.
        /// </summary>
        public Answer(int answerId, string? answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText ?? string.Empty;
        }
        #endregion

        #region Overrides
        /// <summary>
        /// Formats the answer choice (e.g., "1- Choice").
        /// </summary>
        public override string ToString()
        {
            return $"{AnswerId}- {AnswerText}";
        }
        #endregion
    }
}
