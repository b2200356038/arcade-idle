public class DroppableStorage : Storage, IDroppable
{
    public bool DropItem(Item item) => AddItem(item);
    public bool CanReceiveItem(Item item) => CanAddItem(item);
}