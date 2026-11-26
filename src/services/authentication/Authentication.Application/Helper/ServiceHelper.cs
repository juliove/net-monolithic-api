namespace Authentication.Application.Helper
{
    /// <summary>
    /// Global methods to use on some service class.
    /// </summary>
    public static class ServiceHelper
    {
        #region Methos

        /// <summary>
        /// Generate password random with the follow requirements:
        /// Total of 8 characters.
        /// Include at least one capital letter.
        /// Includes at least one lowercase letter.
        /// Includes at least one number.
        /// Include a special character.
        /// </summary>
        /// <returns>A new password.</returns>
        public static string GeneratePasswordRandom()
        {
            string uppercaseLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string lowercaseLetters = "abcdefghijklmnopqrstuvwxyz";
            string specialCharacters = "!@#$%^&*()_+[]{}|;:,.<>?";
            string numbers = "0123456789";

            Random random = new Random();
            char randomUpper = uppercaseLetters[random.Next(uppercaseLetters.Length)];
            char randomLower = lowercaseLetters[random.Next(lowercaseLetters.Length)];
            char randomSpecial = specialCharacters[random.Next(specialCharacters.Length)];
            char randomNumber = numbers[random.Next(numbers.Length)];

            string remainingChars = new string(Enumerable.Repeat(uppercaseLetters + lowercaseLetters + specialCharacters, 4)
                .Select(s => s[random.Next(s.Length)]).ToArray());

            string password = new string(new[] { randomUpper, randomLower, randomNumber, randomSpecial }.Concat(remainingChars).ToArray());
            return password;
        }

        #endregion
    }
}
