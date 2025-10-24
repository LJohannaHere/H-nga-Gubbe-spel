using System.Dynamic;
// KRAV #2:
// 1: Bridge Pattern
// 2: En konkret superclass (IPlayer) har två subtyper (Human och Computer), och har referens till
// en annan abstraktion (IInventoryHandler) som har två konkretioner.
// 3: För att vara mer flexibla i hur man kombinerar beteenden och för att vara öppna för
// nya beteenden utan att behöva skapa nya subtyper med mycker duplicerad kod. Dessutom ska man kunna, ifall
// man vill, kunna ändra så användaren kan välja computern köp och användning av items eller ifall spelaren
// inte vill behöva bry sig om items och sitt inventory
abstract class IPlayer
{
    public string Name { get; }
    public int Wallet { get; set; }
    public int Lives { get; set; }
    public Inventory<IPowerUp> powerUpInventory { get; set; }
    public Inventory<IHint> hintInventory { get; set; }
    public IEnumerator<string> hangman { get; set; }
    public IInventoryHandler inventoryHandler { get; set; }

    public IPlayer(string name, IInventoryHandler inventoryHandler)
    {
        Name = name;
        Wallet = 0;
        Lives = 11;
        this.inventoryHandler = inventoryHandler;
        this.powerUpInventory = new Inventory<IPowerUp>();
        this.hintInventory = new Inventory<IHint>();
        this.hangman = new HangManGraphics().GetEnumerator();
    }
    public abstract char MakeGuess(List<char> availableLetters);


    public void ShowInventory<T>(Inventory<T> inventory) where T : IItem
    {
        Console.Clear();
        int i = 1;
        string result = "\n======Inventory======\n";
        foreach (var item in inventory)
        {
            result += $"{i}. {item.Name} \n {item.Description}\n\n";
            i++;
        }
        Console.WriteLine(result);
    }
}

class HumanPlayer : IPlayer
{
     public HumanPlayer(string name, IInventoryHandler inventoryHandler)
        : base(name, inventoryHandler)
    {
    }
    public override char MakeGuess(List<char> availableLetters)
    {
        while (true)
        {
           Console.Write("Guess a letter: ");
           ConsoleKeyInfo input = Console.ReadKey(true);

           if (input.Key == ConsoleKey.D1 || input.Key == ConsoleKey.D2 || input.Key == ConsoleKey.NumPad1 || input.Key == ConsoleKey.NumPad2)
           {
               return input.KeyChar;
           }
           else
           {               
               if (!char.IsLetter(input.KeyChar))
               {
                   Console.WriteLine("Please enter exactly one letter (A-Z).");
                   continue;
               }
               char guess = char.ToUpper(input.KeyChar);

               if (!availableLetters.Contains(guess))
               {
                   Console.WriteLine("That letter has already been guessed or is unavailable.");
                   continue;
               }
               return guess;
           }
       }
    }
}

class ComputerPlayer : IPlayer
{
    public IGuessStrategy GuessStrategy { get; }
    public ComputerPlayer(string name, IGuessStrategy guessStrategy, IInventoryHandler inventoryHandler)
        : base(name, inventoryHandler)
    {
        GuessStrategy = guessStrategy;
    }
    public override char MakeGuess(List<char> availableLetters)
    {
        if (hintInventory.Any())
        {
            return '1';
        }
        else if (powerUpInventory.Any())
        {
            return '2';
        }
         return GuessStrategy.MakeGuess(availableLetters);
    } 
    
}