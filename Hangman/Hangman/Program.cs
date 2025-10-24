using System;
using System.Drawing;

class Program
{
    static void GameIntro()
    {
        Console.WriteLine("Welcome to a game of");
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(@"
        ██╗  ██╗ █████╗ ███╗   ██╗ ██████╗  ███╗   ███╗ █████╗ ███╗   ██╗
        ██║  ██║██╔══██╗████╗  ██║██╔═══██╗ ████╗ ████║██╔══██╗████╗  ██║
        ███████║███████║██╔██╗ ██║██║     ║ ██╔████╔██║███████║██╔██╗ ██║
        ██╔══██║██╔══██║██║╚██╗██║██║  ███║ ██║╚██╔╝██║██╔══██║██║╚██╗██║
        ██║  ██║██║  ██║██║ ╚████║╚██████╔╝ ██║ ╚═╝ ██║██║  ██║██║ ╚████║
        ╚═╝  ╚═╝╚═╝  ╚═╝╚═╝  ╚═══╝ ╚═════╝  ╚═╝     ╚═╝╚═╝  ╚═╝╚═╝  ╚═══╝
        ");
        Console.ResetColor();
        Console.WriteLine("1.Start new Game\n2.Explanation\n3.Exit");

        bool valid = false;
        while (!valid)
        {
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.D1:
                    valid = true;
                    Console.Clear();
                    break;

                case ConsoleKey.D2:
                    valid = true;
                    ShowRules();
                    break;

                case ConsoleKey.D3:
                    valid = true;
                    Console.WriteLine("\nGoodbye!");
                    Thread.Sleep(800);
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("\nInvalid choice. Please press 1, 2 or 3.");
                    break;
            }
        }
    }

    private static void ShowRules()
    {
        Console.Clear();
        Console.WriteLine("~*.~*.~*.~ GAME EXPLANATION ~*.~*.~*.~");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("1. Guess one letter at a time to reveal the hidden word.");
        Console.WriteLine("2. Each incorrect guess brings the man closer to being hanged!");
        Console.WriteLine("3. You will get points if you guess the word correcty.");
        Console.WriteLine("4. After a round you will be offered a hint and a power-up that you can buy if you can afford it!");
        Console.WriteLine("5. You can use hints and power-ups if available during the round.");
        Console.WriteLine($"    -To open hint-inventory press '1' during your round.");
        Console.WriteLine($"    -To open hint-inventory press '2' during your round.");
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the main menu.");
        Console.ReadKey(true);
        GameIntro();
    }
    private static void EndGame()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n============================================");
        Console.WriteLine("         THANK YOU FOR PLAYING!");
        Console.WriteLine("============================================");
        Console.ResetColor();
        string[] messages =
        {
        "Your bravery will be remembered... for at least five minutes.",
        "The gallows are empty... for now.",
        "You fought the dictionary valiantly.",
        "Farewell, word warrior — may your vowels be ever in your favor.",
        "You came, you guessed, you made some letters very nervous.",
        "Somewhere, a random word laughs quietly.",
        "Even Shakespeare had bad spelling days.",
        "Your ghost will haunt the alphabet forever.",
        "Your legend lives on in the vowels of time.",
        "Remember: every letter counts, even the silent ones.",
        "The alphabet salutes your effort.",
        "Your keyboard thanks you for the workout.",
        "Whether you triumphed or stumbled, the words remember you."
        };
        Random rnd = new Random();
        int i = rnd.Next(messages.Length);

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine(messages[i]);
        Console.ResetColor();
        
    }

    static IPlayer[] ChooseGame()
    {
        IPlayer[] players = new IPlayer[2];

        Console.WriteLine("What name should player 1 have?");
        string namePlayer1 = Console.ReadLine() ?? "Player1";

        ConsoleKey input;

        while (true) //CHATGTP felhantering
        {
            Console.WriteLine("\nTo play against a computer press C, to play against another player press P:");
            input = Console.ReadKey(true).Key;

            if (input == ConsoleKey.C || input == ConsoleKey.P)
                break;

            Console.WriteLine("Invalid choice! Please press C or P.");
        }
        if (input == ConsoleKey.C)
        {
            ConsoleKey computerChoice;

            while (true)
            {
                Console.WriteLine("\nDo you want to play against a regular computer (press R) or a smart computer (press S)?");
                computerChoice = Console.ReadKey(true).Key;

                if (computerChoice == ConsoleKey.R || computerChoice == ConsoleKey.S)
                    break;

                Console.WriteLine("Invalid choice! Please press R or S.");
            }

            IPlayer player1 = new HumanPlayer(namePlayer1, new ManualInventoryHandler());
            IPlayer player2;

            if (computerChoice == ConsoleKey.R)
                player2 = new ComputerPlayer("Computer", new ComputerRndGuessStrategy(), new AutomaticInventoryHandler());
            else
                player2 = new ComputerPlayer("AI", new ComputerSmartGuessStrategy(), new AutomaticInventoryHandler());

            players[0] = player1;
            players[1] = player2;
        }
        else if (input == ConsoleKey.P)
        {
            Console.WriteLine("\nWhat name should player 2 have?");
            string namePlayer2 = Console.ReadLine() ?? "Player2";

            IPlayer player1 = new HumanPlayer(namePlayer1, new ManualInventoryHandler());
            IPlayer player2 = new HumanPlayer(namePlayer2, new ManualInventoryHandler());
            players[0] = player1;
            players[1] = player2;
        }

        return players;
    }

    static void Main()
    {
        List<string> words = new List<string>
        {
            "ELEPHANT",
            "GUITAR",
            "PYRAMID",
            "COMPUTER",
            "JOURNAL",
            "RAINBOW",
            "ALONE",
            "ALIEN",
            "CHAIN",
            "CLOUD",
            "FLUID",
            "ROUND",
            "SOUND",
            "FOUND",
            "SHINE",
            "SLICE",
            "CLONE",
            "MOUND",
            "FRIEND",
            "FLOWN",
            "CURED",
            "JOHANNA",
            "ALICIA"
        };
        Console.Clear();
        GameIntro();

        WordFactory wordFactory = new WordFactory(words);
        RoundFactory roundFactory = new RoundFactory(wordFactory);
        IPlayer[] players = ChooseGame();

        Game game = new Game(players[0], players[1], roundFactory);
        game.PlayGame();
        EndGame();
    }
    
}

