using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StorageData
{
    public int maxCapacity = 10;
    public ItemType acceptedType = ItemType.None;
    public StorageLayoutSettings layoutSettings;
}

[System.Serializable]
public class StorageLayoutSettings
{
    public int columns = 3;
    public int rows = 3;
    public float itemWidth = 0.5f;
    public float itemDepth = 0.5f;
    public float itemHeight = 0.3f;
}

public abstract class Storage : MonoBehaviour
{
    [SerializeField] protected StorageData storageData;
    [SerializeField] protected Transform storageHolder;

    [Header("AI Settings")] [SerializeField]
    protected Transform aiWaitingPoint; 

    protected readonly List<Item> items = new List<Item>();

    public event Action<Item> OnItemAdded;
    public event Action<Item> OnItemRemoved;

    public bool HasItems => items.Count > 0;
    public bool IsFull => items.Count >= storageData.maxCapacity;
    public int ItemCount => items.Count;
    public int MaxCapacity => storageData.maxCapacity;
    public ItemType AcceptedType => storageData.acceptedType;
    public Transform AIWaitingPoint => aiWaitingPoint;

    protected virtual void Awake()
    {
        if (storageHolder == null) storageHolder = transform;
    }

    public virtual bool CanAddItem(Item item)
    {
        if (item == null) return false;
        if (IsFull) return false;
        if (storageData.acceptedType != ItemType.None && item.Type != storageData.acceptedType)
            return false;

        return true;
    }

    public virtual bool AddItem(Item item)
    {
        if (!CanAddItem(item)) return false;

        items.Add(item);

        Vector3 targetLocalPosition = CalculateSlotPosition(items.Count - 1);
        item.MoveTo(parent: storageHolder, localPosition: targetLocalPosition);

        OnItemAdded?.Invoke(item);
        return true;
    }

    public virtual Item RemoveItem()
    {
        if (!HasItems) return null;

        Item item = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        OnItemRemoved?.Invoke(item);
        return item;
    }

    protected Vector3 CalculateSlotPosition(int index)
    {
        var layout = storageData.layoutSettings;
        if (layout == null) return Vector3.zero;

        int itemsPerLayer = layout.columns * layout.rows;
        if (itemsPerLayer <= 0) itemsPerLayer = 1;

        Vector3 gridOffset = new Vector3(
            -(layout.columns - 1) * layout.itemWidth * 0.5f,
            0,
            (layout.rows - 1) * layout.itemDepth * 0.5f
        );

        int layer = index / itemsPerLayer;
        int indexInLayer = index % itemsPerLayer;
        int row = indexInLayer / layout.columns;
        int col = indexInLayer % layout.columns;

        Vector3 position = gridOffset + new Vector3(
            col * layout.itemWidth,
            layer * layout.itemHeight,
            -row * layout.itemDepth
        );

        return position;
    }

    public void Clear()
    {
        var itemFactory = ServiceLocator.GetService<IItemFactory>();

        foreach (var item in items)
        {
            if (itemFactory != null)
            {
                itemFactory.RecycleItem(item);
            }
            else
            {
                Destroy(item.gameObject);
            }
        }

        items.Clear();
    }
}