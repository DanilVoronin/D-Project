namespace Inventorys
{
    public interface IInventory<Item> where Item : Items.Item
    {
        public void AddItem(Item item);
    }
}
