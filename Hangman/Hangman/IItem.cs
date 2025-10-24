interface IItem
{
    string Name { get; }
    string Description { get; }
    int Cost { get; }
    void AddToInventory(IPlayer player);
}