using System.Formats.Asn1;
using System.Net;

class Round
{
    public IPlayer player1 { get; }
    public IPlayer player2 { get; }
    public Word word1 { get; }
    public Word word2 { get; }

    public Round(IPlayer player1, IPlayer player2, Word word1, Word word2)
    {
        this.player1 = player1;
        this.player2 = player2;
        this.word1 = word1;
        this.word2 = word2;
    }
    public void RunRound()
    {
        Turn(word1, player1);
        Turn(word2, player2);
        Console.WriteLine("The round has ended!");
    }

    public void Turn(Word word, IPlayer player)
    {
        player.hangman.MoveNext();
        while (!word.IsWordComplete() && player.Lives > 0)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.ResetColor();
            Console.WriteLine($"It's {player.Name} turn:");
            Console.WriteLine(player.hangman.Current);
            word.PrintWordProgress();
            Console.WriteLine($"\nWrong guessed letters: {word.wrongLetters}");

            char guess = player.MakeGuess(word.GetAvailableLetters());

            if (guess == '1')
            {
                player.ShowInventory(player.hintInventory);
                player.inventoryHandler.UseHintInventoryItem(word, player);
            }
            else if (guess == '2')
            {
                player.ShowInventory(player.powerUpInventory);
                player.inventoryHandler.ActivatePowerUpInventoryItem(player);
            }

            if (char.IsLetter(guess))
            {
                if (!word.IsCorrect(guess))
                {
                    word.points -= 100;
                    player.Lives--;
                    player.hangman.MoveNext();
                }
            }
        }
        if (word.IsWordComplete())
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        Console.Clear();
        Console.WriteLine($"\n{player.hangman.Current}");
        Console.WriteLine($"The word was: {word.GetCorrectWord()}");
        Thread.Sleep(3000);
        Console.ResetColor();
        Console.Clear();
        player.hangman.Reset();
        player.Lives = 11;
    }

    public void DistributePoints()
    {
        player1.Wallet += word1.points;
        player2.Wallet += word2.points;
    }

    public IPlayer DecideWinner()
    {
        Console.WriteLine($"{player1.Name}: {word1.points}\n{player2.Name}: {word2.points}\n");
        if( word1.points == word2.points)
        {
            Console.WriteLine("You have the same amount of points, the winner will be decided by the jury!");
            Random rnd = new Random();
            int i = rnd.Next(1, 3);
            if (i == 1)
            {
                return player1;
            }
            else
            {
                return player2;
            }
        }
        else if (word1.points > word2.points)
        {
            return player1;
        }
        else
        {
            return player2;
        }
    }
}