using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using Timer = System.Timers.Timer;

// KRAV #2:
// 1: Strategy pattern.
// 2: Kontexten (ComputerPlayer) injiceras med en strategi (IGuessStrategy), som kan 
// computer-random eller computer-smart.
// 3: Vi använder oss av strategy pattern för att kunna variera ComputerPlayer beteende
// utan att behöva skapa en ny IPlayer subtyp för computer (som skulle ha samma logik som de andra ComputerPlayers i övrigt)
interface IGuessStrategy
{
    char MakeGuess(List<char> availableletters);
}

class ComputerRndGuessStrategy : IGuessStrategy
{
    private readonly int timer = 2000;
    Random rnd = new Random();
    public char MakeGuess(List<char> availableletters)
    {
        Thread.Sleep(timer);
        int index = rnd.Next(availableletters.Count);
        return availableletters[index];
    }
}

class ComputerSmartGuessStrategy : IGuessStrategy
{
    private readonly int timer = 2000;
    public char MakeGuess(List<char> availableletters)
    {
        Thread.Sleep(timer);
        return GetAvaialbeFrequentLetters(availableletters)[0];
    }

    private List<char> GetAvaialbeFrequentLetters (List<char> availableletters)
    {
        List<char> letterFrequency = "ETAOINSHRDLCUMWFGYPBVKJXQZ"
        .Where(x => availableletters.Contains(x))
        .ToList();

        return letterFrequency;
    }
}