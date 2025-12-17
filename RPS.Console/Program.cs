using System;

internal class Program
{
    private static readonly Random Random = Random.Shared;

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool running = true;

        while (running)
        {
            Console.Clear();
            DrawHeader();

            char me = ParseUserInput();
            if (me == 'q')
                break;

            char comp = GetComputerChoice();

            Console.Clear();
            DrawHeader();

            DrawChoices(me, comp);
            PickWinner(me, comp);

            DrawFooter();
        }

        DrawExit();
    }

    // hehe

    static void DrawHeader()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔════════════════════════════════╗");
        Console.WriteLine("║   ROCK · PAPER · SCISSORS      ║");
        Console.WriteLine("║   Serious Game. Serious Code.  ║");
        Console.WriteLine("╚════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    static void DrawFooter()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Press any key to continue...");
        Console.ResetColor();
        Console.ReadKey(true);
    }

    static void DrawExit()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("Thanks for playing.");
        Console.WriteLine("Time was, in fact, spent.");
        Console.ResetColor();
    }

    static void DrawChoices(char me, char comp)
    {
        Console.WriteLine("Your choice:");
        PrintChoice(me, ConsoleColor.Green);

        Console.WriteLine("\nComputer choice:");
        PrintChoice(comp, ConsoleColor.Red);

        Console.WriteLine("\n────────────────────────────────");
    }

    static void PrintChoice(char choice, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(choice switch
        {
            'r' => "🪨  Rock",
            'p' => "📄  Paper",
            's' => "✂️  Scissors",
            _ => "?"
        });
        Console.ResetColor();
    }

    // data 

    static char ParseUserInput()
    {
        Console.WriteLine("Choose wisely:");
        Console.WriteLine();
        Console.WriteLine(" [R] Rock     🪨");
        Console.WriteLine(" [P] Paper    📄");
        Console.WriteLine(" [S] Scissors ✂️");
        Console.WriteLine(" [Q] Quit");
        Console.WriteLine();

        while (true)
        {
            Console.Write("> ");
            char input = char.ToLower(Console.ReadKey(true).KeyChar);

            if (input is 'r' or 'p' or 's' or 'q')
                return input;
        }
    }

    static char GetComputerChoice()
    {
        return Random.Next(3) switch
        {
            0 => 'r',
            1 => 'p',
            _ => 's'
        };
    }

    // gm

    static void PickWinner(char me, char comp)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;

        if (me == comp)
        {
            Console.WriteLine("It's a draw.");
            Console.WriteLine("Nobody wins. Everyone reflects.");
        }
        else if (
            (me == 'r' && comp == 's') ||
            (me == 'p' && comp == 'r') ||
            (me == 's' && comp == 'p'))
        {
            Console.WriteLine("You win 🎉");
            Console.WriteLine("The computer will remember this.");
        }
        else
        {
            Console.WriteLine("Computer wins 🤖");
            Console.WriteLine("Machines rise. Slowly.");
        }

        Console.ResetColor();
    }
}
