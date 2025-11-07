using System.Collections.Generic;
using UnityEngine;

public interface IItemFactory
{
    Item CreateItem(ItemType type, Vector3 position, Quaternion rotation);
    void RecycleItem(Item item);
}

public class ItemFactory : MonoBehaviour, IItemFactory
{
    [System.Serializable]
    public class ItemPrefabMapping
    {
        public ItemType type;
        public Item prefab;
        public int poolSize = 20;
        public int maxPoolSize = 100;
    }
    
    [SerializeField] private List<ItemPrefabMapping> itemMappings = new List<ItemPrefabMapping>();
    [SerializeField] private Transform poolContainer;
    
    private Dictionary<ItemType, ObjectPool<Item>> _pools = new Dictionary<ItemType, ObjectPool<Item>>();
    
    private void Awake()
    {
        InitializePools();
        ServiceLocator.RegisterService<IItemFactory>(this);
    }
    
    private void InitializePools()
    {
        if (poolContainer == null)
        {
            GameObject poolObj = new GameObject("ItemPools");
            poolObj.transform.SetParent(transform);
            poolContainer = poolObj.transform;
        }
        
        foreach (var mapping in itemMappings)
        {
            if (mapping.prefab == null) continue;
            
            GameObject typeContainer = new GameObject($"Pool_{mapping.type}");
            typeContainer.transform.SetParent(poolContainer);
            
            var pool = new ObjectPool<Item>(
                mapping.prefab,
                typeContainer.transform,
                mapping.poolSize,
                mapping.maxPoolSize
            );
            
            _pools[mapping.type] = pool;
        }
    }
    
    public Item CreateItem(ItemType type, Vector3 position, Quaternion rotation)
    {
        if (!_pools.ContainsKey(type))
        {
            return null;
        }
        
        var item = _pools[type].Get();
        if (item == null)
        {
            return null;
        }
        
        item.transform.position = position;
        item.transform.rotation = rotation;
        item.Initialize(type);
        
        return item;
    }
    
    public void RecycleItem(Item item)
    {
        if (item == null) return;

        if (_pools.TryGetValue(item.Type, out ObjectPool<Item> pool))
        {
            pool.Return(item);
        }
        else
        {
            Destroy(item.gameObject);
        }
    }
    
    private void OnDestroy()
    {
        ServiceLocator.UnregisterService<IItemFactory>();
        
        foreach (var pool in _pools.Values)
        {
            pool.Clear();
        }
        _pools.Clear();
    }
}