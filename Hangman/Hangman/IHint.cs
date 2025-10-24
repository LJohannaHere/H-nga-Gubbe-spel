interface IHint : IItem
{
    void Use(Word word);
}

class RandomLetterHint : IHint
{
    Random rnd = new Random();
    public string Name { get; }
    public string Description { get; }
    public int Cost { get; }

    public RandomLetterHint()
    {
        Name = "Give letter";
        Description = "Gives a random unknown letter in the word.";
        Cost = 100; //byt när vi har ett poäng system!
    }
    public void Use(Word word)
    {
        int index = rnd.Next(word.word.Length);
        char letter = word.word[index];
        word.FillInCorrectGuesses(letter);
    }

    public void AddToInventory(IPlayer player)
    {
        player.hintInventory.AddToInventory(this);
    }
}

class EliminateTwoWrongLettersHint : IHint 
{
    public string Name { get; }
    public string Description { get; }
    public int Cost { get; }

    public EliminateTwoWrongLettersHint()
    {
        Name = "Eliminate 2 letters";
        Description = "Eliminates 2 letters that are not in the word.";
        Cost = 100; //byt när vi har ett poäng system!
    }

    // KRAV #6:
    // 1: LINQ
    // 2: LINQ skapar en lista med boksräver som inte gissats och som är inkorrekta
    // och ger en lista med de två första bokstäverna.
    // 3: För att simplifiera algoritmen och slippa flera loopar och if-satser.
    public void Use(Word word)
    {
        List<char> notCorrectLetters = word.availableLetters
            .Select(x => x)
            .Where(x => !word.word.Contains(x))
            .Take(2)
            .ToList();

        foreach (char c in notCorrectLetters)
        {
            word.availableLetters.Remove(c);
            word.wrongLetters += c + " ";
        }
    }
    public void AddToInventory(IPlayer player)
    {
        player.hintInventory.AddToInventory(this);
    }
}