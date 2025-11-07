using System;
using DG.Tweening;
using UnityEngine;

[Serializable]
public enum ItemType
{
    None = 0,
    Raw = 1,
    Transformed = 2,
}
public class Item : MonoBehaviour, IPoolable
{
    [Header("Item Settings")]
    [SerializeField] private ItemType itemType;
    
    [Header("Animation Settings")]
    [SerializeField] private float moveDuration = 0.4f;
    [SerializeField] private float jumpPower = 1f;
    [SerializeField] private int jumpCount = 1;
    [SerializeField] private Ease moveEase = Ease.OutQuad;
    [SerializeField] private Ease rotateEase = Ease.OutQuad;
    
    private Sequence _currentSequence;
    private Transform _cachedTransform;
    
    public ItemType Type => itemType;
    
    private void Awake()
    {
        _cachedTransform = transform;
    }
    
    public void Initialize(ItemType type)
    {
        itemType = type;
    }
    public void MoveTo(
        Transform parent = null, 
        Vector3? localPosition = null, 
        Vector3? localRotation = null, 
        Action onComplete = null)
    {
        KillCurrentAnimation();
        if (parent != null)
        {
            _cachedTransform.SetParent(parent, true);
        }
        Vector3 targetPosition = localPosition ?? Vector3.zero;
        Vector3 targetRotation = localRotation ?? Vector3.zero;
        
        _currentSequence = DOTween.Sequence();
        _currentSequence.Append(
            _cachedTransform.DOLocalJump(
                targetPosition, 
                jumpPower, 
                jumpCount, 
                moveDuration
            ).SetEase(moveEase)
        );
        
        // Rotation animasyonu
        _currentSequence.Join(
            _cachedTransform.DOLocalRotate(
                targetRotation, 
                moveDuration
            ).SetEase(rotateEase)
        );
        
        _currentSequence.OnComplete(() => 
        {
            _currentSequence = null;
            onComplete?.Invoke();
        });
    }
    
    private void KillCurrentAnimation()
    {
        if (_currentSequence != null && _currentSequence.IsActive())
        {
            _currentSequence.Kill();
            _currentSequence = null;
        }
    }
    
    public void OnSpawn()
    {
        KillCurrentAnimation();
        gameObject.SetActive(true);
    }
    
    public void OnDespawn()
    {
        KillCurrentAnimation();
        gameObject.SetActive(false);
    }

    public bool IsActive { get; set; }

    private void OnDestroy()
    {
        KillCurrentAnimation();
    }
    
    private void OnDisable()
    {
        KillCurrentAnimation();
    }
}