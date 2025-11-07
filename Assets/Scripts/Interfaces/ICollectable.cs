using UnityEngine;

public interface ICollectable
{
    Item CollectItem();
    bool HasItems();
}