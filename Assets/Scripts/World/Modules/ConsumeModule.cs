using UnityEngine;
using System;

public class ConsumeModule : MonoBehaviour
{
    [Header("Consume Settings")]
    [SerializeField] private Transform consumePoint;
    [SerializeField] private bool recycleAfterConsume = true;
    
    private IItemFactory _itemFactory;
    public event Action<Item> OnItemConsumeStarted;
    public event Action<Item> OnItemConsumeCompleted;
    
    private void Start()
    {
        _itemFactory = ServiceLocator.GetService<IItemFactory>();
    }
    
    public void ConsumeItem(Item item)
    {
        if (item == null)
        {
            return;
        }
        
        OnItemConsumeStarted?.Invoke(item);
        item.MoveTo(consumePoint, onComplete:() => CompleteConsumption(item));
    }
    private void CompleteConsumption(Item consumedItem)
    {
        if (consumedItem == null) return;
        
        OnItemConsumeCompleted?.Invoke(consumedItem);
        
        if (recycleAfterConsume)
        {
            if (_itemFactory != null)
            {
                _itemFactory.RecycleItem(consumedItem);
            }
            else
            {
                Destroy(consumedItem.gameObject);
            }
        }
        else
        {
            Destroy(consumedItem.gameObject);
        }
    }
    
}