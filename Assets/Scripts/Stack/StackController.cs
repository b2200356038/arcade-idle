using System.Collections.Generic;
using UnityEngine;

public class StackController : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private StackSettings settings;
    [SerializeField] private Transform stackHolder;

    private readonly List<Item> _stackItems = new();
    private readonly List<Transform> _slots = new();

    private Vector3[] _targetPositions;
    private Quaternion[] _targetRotations;
    private bool _needsUpdate;
    private float _previousSpeed;
    private int _currentCount;
    private float _tilt;
    private float _offset;

    private int _maxStackSize;
    private float _itemHeight;
    private float _speedChangeThreshold;
    private float _tiltMultiplier;
    private float _maxTilt;
    private float _offsetMultiplier;
    private float _maxOffset;
    private float _curveFactor;
    private float _tiltPerLevelMultiplier;
    private float _offsetSmoothness;
    private float _tiltSmoothness;

    public bool IsFull => _currentCount >= _maxStackSize;
    public bool IsEmpty => _currentCount == 0;

    private void Awake()
    {
        CacheSettings();
        _targetPositions = new Vector3[_maxStackSize];
        _targetRotations = new Quaternion[_maxStackSize];
    }

    private void CacheSettings()
    {
        _maxStackSize = settings.maxStackSize;
        _itemHeight = settings.itemHeight;
        _speedChangeThreshold = settings.speedChangeThreshold;
        _tiltMultiplier = settings.tiltMultiplier;
        _maxTilt = settings.maxTilt;
        _offsetMultiplier = settings.offsetMultiplier;
        _maxOffset = settings.maxOffset;
        _curveFactor = settings.curveFactor;
        _tiltPerLevelMultiplier = settings.tiltPerLevelMultiplier;
        _offsetSmoothness = settings.offsetSmoothness;
        _tiltSmoothness = settings.tiltSmoothness;
    }

    private void Start()
    {
        CreateInitialSlots();
    }

    private void CreateInitialSlots()
    {
        if (settings == null) return;
        _slots.Capacity = _maxStackSize;
        
        for (int i = 0; i < _maxStackSize; i++)
        {
            GameObject slotObj = new($"StackSlot_{i:00}");
            Transform slotTransform = slotObj.transform;
            slotTransform.SetParent(stackHolder, false);
            slotTransform.localPosition = new Vector3(0, i * _itemHeight, 0);
            slotTransform.localRotation = Quaternion.identity;
            slotObj.SetActive(false);
            _slots.Add(slotTransform);
        }
    }

    public void UpdateStackMovement(float forwardSpeed)
    {
        if (_currentCount == 0) return;

        if (Mathf.Abs(forwardSpeed - _previousSpeed) < _speedChangeThreshold)
            return;

        _previousSpeed = forwardSpeed;
        RecalculateStackTargets(forwardSpeed);
    }

    private void RecalculateStackTargets(float forwardSpeed)
    {
        if (_currentCount == 0) return;
        
        _tilt = Mathf.Clamp(
            forwardSpeed * _tiltMultiplier,
            -_maxTilt,
            _maxTilt
        );
        
        _offset = Mathf.Clamp(
            -forwardSpeed * _offsetMultiplier,
            -_maxOffset,
            _maxOffset
        );

        float invSlotCount = 1f / _slots.Count;
        float curveFactorInv = 1f - _curveFactor;
        float offsetCurveMultiplied = _offset * _currentCount * _curveFactor;

        for (int i = 0; i < _slots.Count; i++)
        {
            _targetPositions[i].y = i * _itemHeight;
            
            float t = i * invSlotCount;
            float curve = t * t * _curveFactor;
            float linearPos = _offset * i;
            
            _targetPositions[i].z = linearPos * curveFactorInv + offsetCurveMultiplied * curve;
            
            float tiltPerLevel = _tilt * (-i * _tiltPerLevelMultiplier);
            _targetRotations[i] = Quaternion.Euler(tiltPerLevel, 0f, 0f);
        }

        _needsUpdate = true;
    }

    private void LateUpdate()
    {
        if (!_needsUpdate || _currentCount == 0) return;

        float deltaOffset = Time.deltaTime * _offsetSmoothness;
        float deltaTilt = Time.deltaTime * _tiltSmoothness;

        for (int i = 0; i < _currentCount; i++)
        {
            Transform slot = _slots[i];
            slot.localPosition = Vector3.Lerp(slot.localPosition, _targetPositions[i], deltaOffset);
            slot.localRotation = Quaternion.Slerp(slot.localRotation, _targetRotations[i], deltaTilt);
        }
    }

    public bool TryCollect(ICollectable collectable)
    {
        if (IsFull || !collectable.HasItems())
            return false;

        Item item = collectable.CollectItem();
        if (item != null)
        {
            AddItem(item);
            return true;
        }

        return false;
    }

    public bool TryDrop(IDroppable droppable)
    {
        if (IsEmpty) return false;

        Item itemToDrop = _stackItems[_currentCount - 1];
        if (itemToDrop == null || !droppable.CanReceiveItem(itemToDrop))
            return false;

        if (droppable.DropItem(itemToDrop))
        {
            RemoveTopItem();
            return true;
        }

        return false;
    }

    private void AddItem(Item item)
    {
        if (IsFull) return;
    
        _stackItems.Add(item);
        Transform slot = _slots[_currentCount];
        slot.gameObject.SetActive(true);
        item.MoveTo(parent: slot);        _currentCount++;
    }

    private void RemoveTopItem()
    {
        if (IsEmpty) return;

        _currentCount--;
        _stackItems.RemoveAt(_currentCount);
        _slots[_currentCount].gameObject.SetActive(false);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying && settings != null)
        {
            CacheSettings();
        }
    }
#endif
}