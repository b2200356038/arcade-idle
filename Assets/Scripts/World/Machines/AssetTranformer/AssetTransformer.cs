using UnityEngine;
using System.Collections;

public class AssetTransformer : MonoBehaviour
{
    [Header("Storage References")]
    [SerializeField] private Storage inputStorage;
    [SerializeField] private Storage outputStorage;
    
    [Header("Modules")]
    [SerializeField] private ConsumeModule consumeModule;
    [SerializeField] private SpawnModule spawnModule;
    
    [Header("Settings")]
    [SerializeField] private float processingTime = 3f;
    [SerializeField] private ItemType outputType = ItemType.Transformed;
    
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string processTriggerName = "Process";
    
    private int _processTriggerHash;
    private IItemFactory _itemFactory;
    
    private bool _isConsuming;
    private bool _isProcessing;
    private Coroutine _processingCoroutine;
    
    private void Awake()
    {
        ValidateComponents();
        _processTriggerHash = Animator.StringToHash(processTriggerName);
    }
    
    private void Start()
    {
        _itemFactory = ServiceLocator.GetService<IItemFactory>();
    }
    
    private void ValidateComponents()
    {
        animator ??= GetComponent<Animator>();
        consumeModule ??= GetComponentInChildren<ConsumeModule>();
        spawnModule ??= GetComponentInChildren<SpawnModule>();
    }
    
    private void OnEnable()
    {
        if (consumeModule != null)
        {
            consumeModule.OnItemConsumeCompleted += HandleConsumeCompleted;
        }
        
        if (inputStorage != null)
        {
            inputStorage.OnItemAdded += HandleInputStorageChanged;
        }
        
        if (outputStorage != null)
        {
            outputStorage.OnItemRemoved += HandleOutputStorageChanged;
        }
        TryStartConsuming();
    }
    
    private void OnDisable()
    {
        if (consumeModule != null)
        {
            consumeModule.OnItemConsumeCompleted -= HandleConsumeCompleted;
        }
        
        if (inputStorage != null)
        {
            inputStorage.OnItemAdded -= HandleInputStorageChanged;
        }
        
        if (outputStorage != null)
        {
            outputStorage.OnItemRemoved -= HandleOutputStorageChanged;
        }
        
        if (_processingCoroutine != null)
        {
            StopCoroutine(_processingCoroutine);
            _processingCoroutine = null;
        }
    }
    
    private void HandleInputStorageChanged(Item item)
    {
        TryStartConsuming();
    }
    
    private void HandleOutputStorageChanged(Item item)
    {
        TryStartConsuming();
    }
    
    private void TryStartConsuming()
    {
        if (_isConsuming || _isProcessing) return;
        
        if (!inputStorage.HasItems) return;
        if (outputStorage.IsFull) return;
        
        Item itemToConsume = inputStorage.RemoveItem();
        if (itemToConsume == null) return;
        
        _isConsuming = true;
        consumeModule.ConsumeItem(itemToConsume);
    }
    
    private void HandleConsumeCompleted(Item item)
    {
        _isConsuming = false;
        _isProcessing = true;
        
        StartProcessAnimation();
        _processingCoroutine = StartCoroutine(ProcessingRoutine());
    }
    
    private IEnumerator ProcessingRoutine()
    {
        yield return new WaitForSeconds(processingTime);
        
        ProduceOutput();
        
        _processingCoroutine = null;
        TryStartConsuming();
    }
    
    private void ProduceOutput()
    {
        if (outputStorage.IsFull)
        {
            _isProcessing = false;
            return;
        }
        
        Item newItem = spawnModule.SpawnItem(outputType);
        
        if (newItem != null)
        {
            if (!outputStorage.AddItem(newItem))
            {
                _itemFactory ??= ServiceLocator.GetService<IItemFactory>();
                _itemFactory?.RecycleItem(newItem);
            }
        }
        
        _isProcessing = false;
    }
    
    private void StartProcessAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger(_processTriggerHash);
        }
    }
}