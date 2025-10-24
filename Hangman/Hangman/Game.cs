using System.Net;
using System.Runtime.CompilerServices;

class Game
{
    private IPlayer player1 { get; }
    private IPlayer player2 { get; }
    private List<IPlayer> roundWinners;
    private RoundFactory roundFactory;
    private bool playGame = true;


    public Game(IPlayer player1, IPlayer player2, RoundFactory roundFactory)
    {
        this.player1 = player1;
        this.player2 = player2;
        this.roundFactory = roundFactory;
        roundWinners = new List<IPlayer>();

    }

    public void PlayGame()
    {
        IItemFactory<IItem> hintFactory = new RndIHintFactory();
        IItemFactory<IItem> powerUpFactory = new AlternatingIPowerUpFactory();
        while (playGame)
        {
            Round round = roundFactory.CreateRound(player1, player2);
            round.RunRound();
            IPlayer winner = round.DecideWinner();
            roundWinners.Add(winner);
            Console.WriteLine($"The winner of this round is {winner.Name}!!!");
            round.DistributePoints();
            GiveOffers(player1, hintFactory, powerUpFactory);
            GiveOffers(player2, hintFactory, powerUpFactory);
            Thread.Sleep(2000);
            Console.Clear();
            playGame = PlayAnotherRound();
        }
        PrintWinners();
    }
    private bool PlayAnotherRound()
    {
        while (true)
        {
            Console.WriteLine("Do you want to play another round? Y/N");
            var input = Console.ReadKey().Key;
            if (input == ConsoleKey.Y)
            {
                return true;
            }
            if (input == ConsoleKey.N)
            {
                return false;
            }
            else
            {
                Console.WriteLine("You have to press the 'Y' or 'N' key on your keyboard!");
                continue;
            }
        }
    }

    private void GiveOffers(IPlayer player, IItemFactory<IItem> hintFactory, IItemFactory<IItem> powerUpFactory)
    {
        var hintOffer = new Offer(hintFactory);
        hintOffer.ShowOffer(player);

        var powerUpOffer = new Offer(powerUpFactory);
        powerUpOffer.ShowOffer(player);
    }

    private void PrintWinners()
    {
        Console.Clear();
        int counter = 0;
        foreach (IPlayer player in roundWinners)
        {
            counter++;
            Console.WriteLine($"\nRound {counter} was won by {player.Name}");
        }   
    }
}





