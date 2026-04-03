using System.Security.Cryptography;

namespace Termo.ConsoleApp;

public static class GameLogic
{
    public const int GridStartX = 2;
    public const int GridStartY = 3;
    public const int BoxBottomY = 9;
    public const int MaxAttempts = 5;
    public const int WordLength = 5;
    public const string Boxes = "( )( )( )( )( )";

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
    public static void RunGame()
    {
        int attempt = 0;
        DrawGrid();
        string word = GetRandomWord();
        LetterResult[] result;
        do
        {
            string guess = GetGuess(attempt);
            result = CheckLetters(word, guess);
            PaintResult(result, attempt);
            if (HasWon(result)) break;
            attempt++;
        }
        while (attempt < MaxAttempts);
        if (!HasWon(result)) WriteMessage($"Você perdeu… A palavra era {word}", Boxes.Length);
        else WriteMessage($"Você venceu!", Boxes.Length);
    }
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
    public static bool HasWon(LetterResult[] guess)
    {
        return guess.All(lr => lr.State == LetterState.Correct);
    }
    public static void PaintResult(LetterResult[] word, int attempt)
    {
        for (int i = 0; i < word.Length; i++)
        {
            var (x, y) = CalculateCursorPosition(i, attempt);
            Console.SetCursorPosition(x, y);
            switch (word[i].State)
            {
                case LetterState.Correct:
                    WriteInColor($"{word[i].Letter}", ConsoleColor.DarkGreen);
                    break;
                case LetterState.Exists:
                    WriteInColor($"{word[i].Letter}", ConsoleColor.DarkYellow);
                    break;
                case LetterState.Wrong:
                    WriteInColor($"{word[i].Letter}", ConsoleColor.DarkRed);
                    break;
            }
        }
    }
    public static void WriteInColor(string msg, ConsoleColor colour, bool newLine = false)
    {
        Console.ForegroundColor = colour;
        if (newLine) Console.WriteLine(msg);
        else Console.Write(msg);
        Console.ResetColor();
    }
    public static void DrawGrid()
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("╭" + new string('─', Boxes.Length) + "╮");
        Console.WriteLine("│" + Center("TERMO", Boxes.Length) + "│");
        Console.WriteLine("├" + new string('─', Boxes.Length) + "┤");
        for (int i = 0; i < MaxAttempts; i++)
            Console.WriteLine("│" + Boxes + "│");
        Console.WriteLine("╰" + new string('─', Boxes.Length) + "╯");
        Console.ResetColor();

    }
    public static void WriteMessage(string msg, int width)
    {
        if (msg.Length > width) width = msg.Length;
        else msg = Center(msg, width);

        Console.SetCursorPosition(0, BoxBottomY);
        Console.WriteLine("╭" + new string('─', width) + "╮");
        Console.WriteLine("│" + msg + "│");
        Console.WriteLine("╰" + new string('─', width) + "╯");
    }
    public static string GetGuess(int attempt)
    {
        int index = 0;
        char[] typedLetters = new char[5];
        while (true)
        {
            var keyInfo = Console.ReadKey(true);

            if (char.IsLetter(keyInfo.KeyChar) && index < 5)
            {
                char guess = char.ToUpperInvariant(keyInfo.KeyChar);
                var (x, y) = CalculateCursorPosition(index, attempt);

                Console.SetCursorPosition(x, y);
                Console.Write(guess);

                typedLetters[index] = guess;

                if (index == 4) Console.CursorVisible = false;
                index++;
            }
            else if (keyInfo.Key == ConsoleKey.Backspace && index > 0)
            {
                if (index == 5) Console.CursorVisible = true;
                index--;

                var (x, y) = CalculateCursorPosition(index, attempt);

                Console.SetCursorPosition(x, y);
                Console.Write(' ');

                typedLetters[index] = '\0';
            }
            else if (keyInfo.Key == ConsoleKey.Enter && index == 5)
            {
                Console.CursorVisible = true;
                return new string(typedLetters);
            }
        }
    }
    public static (int x, int y) CalculateCursorPosition(int index, int attempt)
    {
        int x = GridStartX + (index * 3);
        int y = GridStartY + attempt;
        return (x, y);
    }
    public static string Center(string text, int width)
    {
        if (text.Length >= width)
            return string.Concat(text.AsSpan(0, width - 1), "…");

        return text.PadLeft((width + text.Length) / 2).PadRight(width);
    }
}
public enum LetterState
{
    Correct,
    Exists,
    Wrong
}