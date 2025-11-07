using UnityEngine;

public interface IDroppable
{
    bool DropItem(Item item);
    bool CanReceiveItem(Item item);
}