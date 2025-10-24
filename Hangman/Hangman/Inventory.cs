using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Transactions;

// KRAV #1:
// 1: Generics
// 2: Inventory har samma implementation för flera typer och använder då T som typ-parameter.
// Constraints används för att begränsa till typer av IITem.
// 3: IPowerUps och IHints hantera lika i inventory och generic används för att unvika duplicerad kod.
// Constraints används för att vi antar att typen har egenskaperna Name och Description, vilket endast IItem har.
// Inventory konstrueras i IPlayer med IItems subtyper (Ihint och IPowerUp).

class Inventory<T> : IEnumerable<T>
{
    public List<T> inventory;

    public Inventory()
    {
        inventory = new List<T>();
    }    
    public void AddToInventory(T item)
    {
        inventory.Add(item);
    }

    public void RemoveFromInventory(T item)
    {
        inventory.Remove(item);
    }
    public int GetCount() => inventory.Count;

    public IEnumerator<T> GetEnumerator() => inventory.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

class InventoryIterator : IEnumerator<IItem>
{
    private int currentIndex = -1;
    private Inventory<IItem> inventory;

    public InventoryIterator(Inventory<IItem> inventory)
    {
        this.inventory = inventory;
    }
    public IItem Current
    {
        get { return inventory.inventory[currentIndex]; }
    }
    object System.Collections.IEnumerator.Current => Current;
    public bool MoveNext()
    {
        currentIndex++;
        return currentIndex < inventory.inventory.Count;
    }

    public void Reset() => currentIndex = -1;
    
    public void Dispose() { }
}
