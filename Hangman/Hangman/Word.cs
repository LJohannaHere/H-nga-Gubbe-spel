using System.ComponentModel;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;

class Word
{
    public char[] word { get; }
    public bool[] correctLetters;
    public List<char> availableLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToList();
    public string wrongLetters;
    public int points = 1100;

    public Word(string word)
    {
        this.word = word.ToCharArray();
        correctLetters = new bool[word.Length];
        wrongLetters = "";
    }
    public bool IsCorrect(char letter)
    {
        availableLetters.Remove(letter);
        if (word.Contains(letter))
        {
            FillInCorrectGuesses(letter);
            return true;
        }
        else
        {
            wrongLetters += letter + " ";
        }
        return false;
    }
    public void FillInCorrectGuesses(char letter)
    {
        List<int> indexes = word //ChatGTP
                .Select((c, i) => new { Char = c, Index = i })
                .Where(x => x.Char == letter)
                .Select(x => x.Index)
                .ToList();

        foreach (int i in indexes)
        {
            correctLetters[i] = true;
        }
    }
    public bool IsWordComplete()
    {
        List<bool> list = correctLetters
        .Select(x => x)
        .Where(x => !x)
        .ToList();

        return !list.Any();
    }

    public List<char> GetAvailableLetters() => availableLetters;

    public void PrintWordProgress()
    {
        int i = 0;
        foreach (bool correct in correctLetters)
        {
            if (correct)
            {
                Console.Write($"{word[i]} ");
            }
            else
            {
                Console.Write($"_ ");
            }
            i++;
        }
    }

    public string GetCorrectWord()
    {
        string stringWord = "";
        foreach (char letter in word)
        {
            stringWord += letter;
        }
        return stringWord;
    }
}