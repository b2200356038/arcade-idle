using UnityEngine;
using System;
using System.Collections;

public class Spawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Storage storage;
    [SerializeField] private SpawnModule spawnModule;
    
    [Header("Settings")]
    [SerializeField] private float productionInterval = 2f;
    [SerializeField] private ItemType itemTypeToSpawn = ItemType.Raw;
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string produceTriggerName = "Produce";
    
    private int _produceTriggerHash;
    private bool _isProducing;
    private Coroutine _productionCoroutine;
    private IItemFactory _itemFactory;
    
    private void Awake()
    {
        ValidateComponents();
        _produceTriggerHash = Animator.StringToHash(produceTriggerName);
    }
    
    private void ValidateComponents()
    {
        animator ??= GetComponent<Animator>();
        spawnModule ??= GetComponentInChildren<SpawnModule>();
        
        if (storage == null)
        {
            Debug.LogError("Storage reference is missing!");
        }
    }
    
    private void Start()
    {
        _itemFactory = ServiceLocator.GetService<IItemFactory>();
    }
    
    private void OnEnable()
    {
        if (storage != null)
        {
            storage.OnItemRemoved += HandleStorageChanged;
        }
        TryStartProduction();
    }
    
    private void OnDisable()
    {
        if (storage != null)
        {
            storage.OnItemRemoved -= HandleStorageChanged;
        }
        
        if (_productionCoroutine != null)
        {
            StopCoroutine(_productionCoroutine);
            _productionCoroutine = null;
        }
    }
    
    private void HandleStorageChanged(Item item)
    {
        TryStartProduction();
    }
    
    private void TryStartProduction()
    {
        if (_isProducing) return;
        if (storage == null || storage.IsFull) return;
        
        _productionCoroutine = StartCoroutine(ProductionRoutine());
    }
    
    private IEnumerator ProductionRoutine()
    {
        _isProducing = true;
        if (animator != null)
        {
            animator.SetTrigger(_produceTriggerHash);
        }
        yield return new WaitForSeconds(productionInterval);
        ProduceItem();
        
        _productionCoroutine = null;
        _isProducing = false;
        TryStartProduction();
    }
    
    private void ProduceItem()
    {
        if (storage.IsFull) return;
        
        spawnModule.SetSpawnType(itemTypeToSpawn);
        Item item = spawnModule.SpawnItem();
        
        if (item != null)
        {
            if (!storage.AddItem(item))
            {
                _itemFactory ??= ServiceLocator.GetService<IItemFactory>();
                _itemFactory?.RecycleItem(item);
            }
        }
    }
    
    
    public void SetItemType(ItemType newType)
    {
        itemTypeToSpawn = newType;
    }
}