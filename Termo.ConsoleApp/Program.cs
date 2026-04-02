using static Termo.ConsoleApp.GameLogic;

internal class Program
{
    private static void Main(string[] args)
    {
        int attempts = 0;
        string word = GetRandomWord();
        LetterResult[] result;
        do
        {
            string guess = GetValidGuess();
            result = CheckLetters(word, guess); 
            PrintResult(result);
            attempts++;
        }
        while (!HasWon(result) && attempts < maxAttempts);
    }
}