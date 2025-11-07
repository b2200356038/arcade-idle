using System;
using UnityEngine;

public interface IPoolable
{
    void OnSpawn();
    void OnDespawn();
    bool IsActive { get; set; }
}
public class ObjectPool<T> where T : Component, IPoolable
{
    private T[] _pool;
    private int _poolIndex;
    
    private readonly Transform _poolParent;
    private readonly T _prefab;
    private readonly int _initialSize;
    private readonly int _maxSize;
    private int _currentCount;
    
    public ObjectPool(T prefab, Transform poolParent, int initialSize = 10, int maxSize = 50)
    {
        _prefab = prefab;
        _poolParent = poolParent;
        _initialSize = initialSize;
        _maxSize = maxSize;
        
        _pool = new T[_maxSize];
        _poolIndex = 0;
        
        InitializePool();
    }
    
    private void InitializePool()
    {
        for (int i = 0; i < _initialSize; i++)
        {
            CreateNewObject();
        }
    }
    
    private T CreateNewObject()
    {
        if (_currentCount >= _maxSize)
        {
            return null;
        }
        
        T newObject = GameObject.Instantiate(_prefab, _poolParent);
        newObject.gameObject.SetActive(false);
        newObject.IsActive = false;
        _pool[_currentCount] = newObject;
        _currentCount++;
        
        return newObject;
    }
    
    public T Get()
    {
        T obj = null;
        if (_poolIndex > 0)
        {
            _poolIndex--;
            obj = _pool[_poolIndex];
            _pool[_poolIndex] = null; 
        }
        else
        {
            obj = CreateNewObject();
            if (obj == null)
            {
                return null;
            }
        }
        obj.gameObject.SetActive(true);
        obj.IsActive = true;
        obj.OnSpawn();
        
        return obj;
    }
    
    public void Return(T obj)
    {
        if (obj == null) return;
        if (_poolIndex >= _maxSize)
        {
            GameObject.Destroy(obj.gameObject);
            return;
        }
        
        obj.OnDespawn();
        obj.gameObject.SetActive(false);
        obj.IsActive = false;
        obj.transform.SetParent(_poolParent);
        
        _pool[_poolIndex] = obj;
        _poolIndex++;
    }
    
    public void Clear()
    {
        for (int i = 0; i < _currentCount; i++)
        {
            T obj = _pool[i];
            if (obj != null)
            {
                GameObject.Destroy(obj.gameObject);
            }
        }
        Array.Clear(_pool, 0, _pool.Length);
        _poolIndex = 0;
        _currentCount = 0;
    }
    
    public int ActiveCount => _currentCount - _poolIndex;
    public int AvailableCount => _poolIndex;
    public int TotalCapacity => _maxSize;
}