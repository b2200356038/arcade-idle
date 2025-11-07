public class CollectableStorage : Storage, ICollectable
{
    public Item CollectItem() => RemoveItem();
    bool ICollectable.HasItems() => HasItems;
}