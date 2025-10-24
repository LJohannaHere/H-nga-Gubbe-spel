class RoundFactory
{
    private WordFactory wordFactory;
    public RoundFactory(WordFactory wordFactory)
    {
        this.wordFactory = wordFactory;
    }
    public Round CreateRound(IPlayer p1, IPlayer p2)
    => new Round(p1, p2, wordFactory.CreateWord(), wordFactory.CreateWord());
}