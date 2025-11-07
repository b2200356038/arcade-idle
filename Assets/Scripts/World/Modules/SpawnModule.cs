using UnityEngine;
using System;

public class SpawnModule : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private ItemType itemTypeToSpawn = ItemType.Raw;
    
    private IItemFactory _itemFactory;
    
    public event Action<Item> OnItemSpawned;
    
    private void Awake()
    {
        if (spawnPoint == null)
        {
            spawnPoint = transform;
        }
    }
    private void Start()
    {
        _itemFactory = ServiceLocator.GetService<IItemFactory>();
    }
    
    public Item SpawnItem()
    {
        if (_itemFactory == null)
        {
            _itemFactory = ServiceLocator.GetService<IItemFactory>();
            if (_itemFactory == null)
            {
                return null;
            }
        }
        
        Item item = _itemFactory.CreateItem(
            itemTypeToSpawn,
            spawnPoint.position,
            spawnPoint.rotation
        );
        
        if (item != null)
        {
            OnItemSpawned?.Invoke(item);
        }
        
        return item;
    }
    
    public Item SpawnItem(ItemType type)
    {
        if (_itemFactory == null)
        {
            _itemFactory = ServiceLocator.GetService<IItemFactory>();
            if (_itemFactory == null)
            {
                return null;
            }
        }
        
        Item item = _itemFactory.CreateItem(
            type,
            spawnPoint.position,
            spawnPoint.rotation
        );
        
        if (item != null)
        {
            OnItemSpawned?.Invoke(item);
        }
        
        return item;
    }
    
    public void SetSpawnType(ItemType type)
    {
        itemTypeToSpawn = type;
    }
}