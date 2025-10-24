
using System.Reflection.Metadata.Ecma335;
// KRAV #4:
// 1: Factory Method Pattern
// 2: En abrstrakt (IItemFactory) har två konkreta fabriker med olika implementationer,
// som skapar olika konkreta produkter (IHint och IPowerUp) av supertypen IItem.
// 3: Eftersom man inte vet hur många rundor som kommer köras och därför inte vet hur många offers som behövs,
// så kan dessa fabriker skapa dem vid behov.
interface IItemFactory<IItem>
{
    IItem CreateItem();
}

class RndIHintFactory : IItemFactory<IItem>
{
    Random rnd = new Random();    
    public IItem CreateItem()
    {
        int i = rnd.Next(1, 11);

        if (i % 2 == 0)
        {
            return new RandomLetterHint();
        }
        else
        {
            return new EliminateTwoWrongLettersHint();
        }
    }
}

class AlternatingIPowerUpFactory : IItemFactory<IItem>
{
    private int counter = 0;
    public IItem CreateItem()
    {
        if (counter % 3 == 0)
        {
            counter++;
            return new GamblePointsPowerUp();
        }
        else
        {
            counter++;
            return new DoublePointsInWalletPowerUP();
        }
    }
}
