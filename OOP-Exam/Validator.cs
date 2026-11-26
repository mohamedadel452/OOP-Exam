using System;

namespace OOP_Exam
{
    /// <summary>
    /// Helper class for console input validation.
    /// </summary>
    public static class Validator
    {
        #region String Validation
        /// <summary>
        /// Reads a non-empty string from the console.
        /// </summary>
        public static string GetValidString(string? message)
        {
            string? input;
            do
            {
                if (!string.IsNullOrWhiteSpace(message))
                    Console.WriteLine(message);

                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));

            return input.Trim();
        }
        #endregion

        #region Integer Validation
        /// <summary>
        /// Reads an integer within a specified range [min, max].
        /// </summary>
        public static int GetValidInt(string? message, int min, int max)
        {
            int number;
            bool isValid;
            do
            {
                if (!string.IsNullOrWhiteSpace(message))
                    Console.WriteLine(message);

                isValid = int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max;
            } while (!isValid);

            return number;
        }

        /// <summary>
        /// Reads a positive integer greater than zero.
        /// </summary>
        public static int GetPositiveInt(string? message)
        {
            int number;
            bool isValid;
            do
            {
                if (!string.IsNullOrWhiteSpace(message))
                    Console.WriteLine(message);

                isValid = int.TryParse(Console.ReadLine(), out number) && number > 0;
            } while (!isValid);

            return number;
        }
        #endregion

        #region Character Validation
        /// <summary>
        /// Reads a character matching the allowed options (case-insensitive).
        /// </summary>
        public static char GetValidChar(string? message, params char[] validChars)
        {
            char result = '\0';
            bool isValid;
            do
            {
                if (!string.IsNullOrWhiteSpace(message))
                    Console.WriteLine(message);

                string? input = Console.ReadLine();
                isValid = !string.IsNullOrEmpty(input) &&
                          char.TryParse(input.Trim(), out result) &&
                          Array.Exists(validChars, c => char.ToUpper(c) == char.ToUpper(result));
            } while (!isValid);

            return char.ToUpper(result);
        }
        #endregion

        #region Screen Helper
        /// <summary>
        /// Safely clears the console screen.
        /// </summary>
        public static void ClearScreen()
        {
            try
            {
                if (!Console.IsOutputRedirected)
                {
                    Console.Clear();
                }
            }
            catch
            {
                // Ignored for non-interactive console environments
            }
        }
        #endregion
    }
}
