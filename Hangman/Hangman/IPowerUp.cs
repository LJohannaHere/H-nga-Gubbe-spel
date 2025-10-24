interface IPowerUp : IItem
{
    void Activate(IPlayer player);
}

class GamblePointsPowerUp : IPowerUp
{
    public string Name { get; }
    public string Description { get; }
    public int Cost { get; }

    public GamblePointsPowerUp()
    {
        Name = "Gamble points";
        Description = "Gives a random number of points. No gaurantee for profit.";
        Cost = 100; //byt
    }
    public void Activate(IPlayer player)
    {
        Random rnd = new Random();
        int points = rnd.Next(0, 200);
        player.Wallet += points;
        Console.WriteLine($"You got {points} extra points!");
        Thread.Sleep(2000);
    }
    
    public void AddToInventory(IPlayer player)
    {
        player.powerUpInventory.AddToInventory(this);
    }
}

class DoublePointsInWalletPowerUP : IPowerUp
{
    public string Name { get; }
    public string Description { get; }
    public int Cost { get; }

    public DoublePointsInWalletPowerUP()
    {
        Name = "Doublle wallet";
        Description = "Double the points in your wallet!";
        Cost = 500; //byt
    }
    public void Activate(IPlayer player)
    {
        player.Wallet *= 2;
        Console.WriteLine($"You now have {player.Wallet} points in your wallet!");
        Thread.Sleep(2000);
    }   
    
    public void AddToInventory(IPlayer player)
    {
        player.powerUpInventory.AddToInventory(this);
    }
}

