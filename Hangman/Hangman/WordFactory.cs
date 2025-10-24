using System.Reflection.Metadata.Ecma335;

class WordFactory
{
    private List<string> words;
    private Random rnd = new Random();

    public WordFactory(List<string> words)
    {
        this.words = words;
    }

    public Word CreateWord()
    {
        int index = rnd.Next(words.Count);
        return new Word(words[index]);
    }
}