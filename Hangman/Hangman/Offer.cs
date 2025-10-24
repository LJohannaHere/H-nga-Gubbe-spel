class Offer
{
    IItemFactory<IItem> itemFactory;

    public Offer(IItemFactory<IItem> itemFactory)
    {
        this.itemFactory = itemFactory;
    }

    public void ShowOffer(IPlayer player)
    {
        Console.WriteLine("\n--- Offer ---");
        Console.Write($"Wallet: ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"{player.Wallet} points");
        Console.ResetColor();
        IItem offer = itemFactory.CreateItem();
        Console.WriteLine($"Here is today's offer for {player.Name}!");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"{offer.Name} --- {offer.Cost}\n{offer.Description}\n");
        Console.ResetColor();
        Console.WriteLine("Do you want to buy it? Y/N");
        player.inventoryHandler.ChooseItemToBuy(player, offer);
    }
}