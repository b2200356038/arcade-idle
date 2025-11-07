using UnityEngine;
using System.Collections.Generic;

public class ServiceLocator : MonoBehaviour
{
    private static ServiceLocator _instance;
    private readonly Dictionary<System.Type, object> _services = new Dictionary<System.Type, object>();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
    }
    
    public static void RegisterService<T>(T service) where T : class
    {
        if (_instance == null)
        {
            return;
        }
        
        var type = typeof(T);
        if (_instance._services.ContainsKey(type))
        {
            Debug.LogWarning($"Service {type.Name} is already registered!");
            return;
        }
        
        _instance._services[type] = service;
    }
    
    public static T GetService<T>() where T : class
    {
        if (_instance == null)
        {
            return null;
        }
        
        var type = typeof(T);
        if (_instance._services.TryGetValue(type, out var service))
        {
            return service as T;
        }
        
        Debug.LogError($"Service {type.Name} not found!");
        return null;
    }
    
    public static void UnregisterService<T>() where T : class
    {
        if (_instance == null) return;
        
        var type = typeof(T);
        _instance._services.Remove(type);
    }
    
    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}