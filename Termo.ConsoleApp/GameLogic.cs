using System.Security.Cryptography;

namespace Termo.ConsoleApp;

public static class GameLogic
{
    public const int maxAttempts = 6;
    public record LetterResult(char Letter, LetterState State);
    private static readonly string[] words = [
        "AMIGO", "BLOCO", "CASAL", "DENTE", "FALSO",
        "GOSTO", "HOTEL", "IDEAL", "JOGAR", "LIMPO",
        "MAGIA", "NOBRE", "OPERA", "PONTO", "QUASE",
        "RISCO", "SORTE", "TEMPO", "UNICO", "VALOR",
        "ZERAR", "BANCO", "CARGO", "DADOS", "ETAPA",
        "FREIO", "GRUPO", "HUMOR", "IMPAR", "JANTA",
        "LEGAL", "MORTE", "NIVEL", "ORDEM", "PLANO",
        "QUEDA", "RAIVA", "SALTO", "TEXTO", "USADO",
        "VIVER", "ZEBRA", "AREIA", "BRISA", "CLARO",
        "DUPLA", "EXATO", "FOLHA", "GRAFO", "HASTE",
        "ICONE", "JUNTO", "LARGO", "MASSA", "NEVAR",
        "OCEAN", "PRATO", "QUILO", "ROCHA", "SINAL",
        "TRONO", "URUBU", "VAPOR", "XADRE", "ZONAL"
    ];
    public static LetterResult[] CheckLetters(string word, string guess)
    {
        LetterResult[] result = new LetterResult[5];
        char[] remaining = word.ToCharArray();
        for (int i = 0; i < word.Length; i++)
        {
            if (guess[i] == remaining[i])
            {
                result[i] = new LetterResult(guess[i], LetterState.Correct);
                remaining[i] = '\0';
            }

        }
        for (int i = 0; i < word.Length; i++)
        {
            if (result[i] is not null && result[i].State == LetterState.Correct) continue;
            int index = Array.IndexOf(remaining, guess[i]);

            if (index != -1)
            {
                result[i] = new LetterResult(guess[i], LetterState.Exists);
                remaining[index] = '\0';
            }
            else
            {
                result[i] = new LetterResult(guess[i], LetterState.Wrong);
            }
        }
        return result;
    }
    public static string GetRandomWord()
    {
        return words[RandomNumberGenerator.GetInt32(0, words.Length)];
    }
    public static string GetValidGuess()
    {
        Console.Write("> ");
        string? guess = Console.ReadLine()?.Trim().ToUpperInvariant();
        while (string.IsNullOrEmpty(guess) || guess.Length != 5)
        {
            Console.WriteLine("Entrada inválida, tente novamente.");
            Console.Write("> ");
            guess = Console.ReadLine()?.Trim().ToUpperInvariant();
        }
        return guess;
    }
    public static bool HasWon(LetterResult[] guess)
    {
        return guess.All(lr => lr.State == LetterState.Correct);
    }
    public static void PrintResult(LetterResult[] word)
    {
        foreach (LetterResult lr in word)
        {
            switch (lr.State)
            {
                case LetterState.Correct:
                    WriteInColor($"{lr.Letter}", ConsoleColor.DarkGreen);
                    break;
                case LetterState.Exists:
                    WriteInColor($"{lr.Letter}", ConsoleColor.DarkYellow);
                    break;
                case LetterState.Wrong:
                    WriteInColor($"{lr.Letter}", ConsoleColor.DarkRed);
                    break;
            }
        }
        Console.WriteLine();
    }
    public static void WriteInColor(string msg, ConsoleColor colour, bool newLine = false)
    {
        Console.ForegroundColor = colour;
        if (newLine) Console.WriteLine(msg);
        else Console.Write(msg);
        Console.ResetColor();
    }
}
public enum LetterState
{
    Correct,
    Exists,
    Wrong
}