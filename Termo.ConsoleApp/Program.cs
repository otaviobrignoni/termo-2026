using static Termo.ConsoleApp.GameLogic;

internal class Program
{
    private static void Main(string[] args)
    {
        RunGame();
        ExitPrompt();
    }
    public static void ExitPrompt()
    {
        Console.WriteLine("\nPressione ENTER para sair…");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter);
    }
}