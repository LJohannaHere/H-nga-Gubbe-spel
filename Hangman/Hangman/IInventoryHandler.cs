abstract class IInventoryHandler
{
    public abstract void UseHintInventoryItem(Word word, IPlayer player);
    public abstract void ActivatePowerUpInventoryItem(IPlayer player);
    public abstract void ChooseItemToBuy(IPlayer player, IItem offer);
    public void BuyItem(IItem offer, IPlayer player)
    {
        if (player.Wallet >= offer.Cost)
        {
            Thread.Sleep(2000);
            player.Wallet -= offer.Cost;
            offer.AddToInventory(player);
            Console.Clear();
            Console.WriteLine($"\nYou bought {offer.Name}!");
            Console.WriteLine($"\nYou have {player.Wallet} points left.\n");
            Thread.Sleep(2000);
        }
        else
        {
            Thread.Sleep(2000);
            Console.Clear();
            Console.WriteLine("Not enough points!");
            Thread.Sleep(2000);
        }
    }
}

class ManualInventoryHandler : IInventoryHandler
{
    public override void ChooseItemToBuy(IPlayer player, IItem offer)
    {
        if (Console.ReadKey().Key == ConsoleKey.Y)
        {
            BuyItem(offer, player);
        }
    }
    public override void UseHintInventoryItem(Word word, IPlayer player)
    {
        if(!player.hintInventory.Any())
        {
            Console.WriteLine("Inventory of hints is empty.");
            Thread.Sleep(2000);
            return;
        }
        Console.WriteLine("Press ENTER to exit the inventory!\nWhat hint do you want to use? Enter the power up's number.");
        string input = Console.ReadLine();
        int index;

        if (int.TryParse(input, out index))
        {
            index--;

            if (index >= player.hintInventory.GetCount() || index < 0)
            {
                Console.WriteLine("Not a valid number.");
                return;
            }

            var iterator = player.hintInventory.GetEnumerator();

            for (int y = 0; y <= index; y++)
            {
                iterator.MoveNext();
            }

            IHint hint = iterator.Current;
            hint.Use(word);
            player.hintInventory.RemoveFromInventory(hint);
        }
    }
    
    public override void ActivatePowerUpInventoryItem(IPlayer player)
    {
        if (!player.powerUpInventory.Any())
        {
            Console.WriteLine("Inventory of power ups is empty.");
            Thread.Sleep(2000);
            return;
        }
        Console.WriteLine("Press ENTER to exit the inventory!\nWhat power up do you want to use? Enter the power up's number.");
        string input = Console.ReadLine();
        int index;

        if (int.TryParse(input, out index))
        {
            index--;

            if (index >= player.powerUpInventory.GetCount() || index < 0)
            {
                Console.WriteLine("Not a valid number.");
                return;
            }

            var iterator = player.powerUpInventory.GetEnumerator();


            for (int y = 0; y <= index; y++)
            {
                iterator.MoveNext();
            }

            IPowerUp powerUp = iterator.Current;
            powerUp.Activate(player);
            player.powerUpInventory.RemoveFromInventory(powerUp);
        }
    }
}

class AutomaticInventoryHandler : IInventoryHandler
{
    public override void ChooseItemToBuy(IPlayer player, IItem offer) => BuyItem(offer, player);
    public override void UseHintInventoryItem(Word word, IPlayer player)
    {
        var iterator = player.hintInventory.GetEnumerator();
        iterator.MoveNext();
        IHint hint = iterator.Current;
        hint.Use(word);
        player.hintInventory.RemoveFromInventory(hint);
    }
    public override void ActivatePowerUpInventoryItem(IPlayer player)
    {
        var iterator = player.powerUpInventory.GetEnumerator();
        iterator.MoveNext();
        IPowerUp powerUp = iterator.Current;
        powerUp.Activate(player);
        player.powerUpInventory.RemoveFromInventory(powerUp);
    }  
}