using UnityEngine;
using System;
using System.Collections.Generic;

public class RoofBuilder : MonoBehaviour, IDroppable, IProgressSource
{
    [Header("Roof Settings")]
    [SerializeField] private Transform roofHolder;
    [SerializeField] private ItemType acceptedItemType = ItemType.Transformed;

    [Header("Preview")]
    [SerializeField] private GameObject previewPrefab;
    [SerializeField] private bool showPreview = true;

    [Header("Roof Shape")]
    [SerializeField] private int roofWidth = 7;
    [SerializeField] private int roofLayers = 5;
    [SerializeField] private float itemWidth = 0.4f;
    [SerializeField] private float itemHeight = 0.2f;
    [SerializeField] private float itemDepth = 0.2f;
    [SerializeField] private float roofSlopeAngle = 35f;

    [Header("UI")]
    [SerializeField] private ProgressUI progressUI;

    [Header("AI Settings")]
    [SerializeField] private Transform aiWaitingPoint;
    private readonly List<Item> placedItems = new();
    private readonly List<GameObject> previews = new();

    public int TotalCount { get; private set; }
    public int CurrentCount => placedItems.Count;
    public event Action<int> OnProgressChanged;
    public event Action OnCompleted;

    public bool IsComplete => placedItems.Count >= TotalCount;

    private void Awake()
    {
        if (roofHolder == null)
            roofHolder = transform;

        TotalCount = roofWidth * roofLayers;

        // Runtime'da mevcut preview'ları listele
        FindExistingPreviews();

        if (progressUI != null)
            progressUI.BindTo(this);
    }

    private void FindExistingPreviews()
    {
        previews.Clear();
        
        // roofHolder altındaki ilk TotalCount kadar child'ı preview olarak al
        int childCount = Mathf.Min(roofHolder.childCount, TotalCount);
        
        for (int i = 0; i < childCount; i++)
        {
            Transform child = roofHolder.GetChild(i);
            previews.Add(child.gameObject);
        }
    }

    public bool CanReceiveItem(Item item)
    {
        if (item == null) return false;
        if (IsComplete) return false;
        if (acceptedItemType != ItemType.None && item.Type != acceptedItemType)
            return false;
        return true;
    }

    public bool DropItem(Item item)
    {
        if (!CanReceiveItem(item)) return false;

        int slotIndex = placedItems.Count;
        if (slotIndex >= TotalCount) return false;

        DestroyPreviewAtIndex(slotIndex);
        placedItems.Add(item);

        Vector3 localPosition = CalculateSlotPosition(slotIndex);
        Vector3 localRotation = new Vector3(-roofSlopeAngle, 180f, 0f);

        item.MoveTo(
            parent: roofHolder,
            localPosition: localPosition,
            localRotation: localRotation,
            onComplete: OnItemPlaced
        );

        return true;
    }

    private Vector3 CalculateSlotPosition(int index)
    {
        float halfWidth = (roofWidth - 1) * itemWidth * 0.5f;
        float halfDepth = roofLayers * itemDepth * 0.5f;

        int layer = index / roofWidth;
        int columnInLayer = index % roofWidth;

        float zOffset = Mathf.Lerp(halfDepth, 0f, (float)layer / (roofLayers - 1));
        float yPos = layer * itemHeight;
        float xPos = -halfWidth + columnInLayer * itemWidth;

        return new Vector3(xPos, yPos, zOffset);
    }

    private Quaternion CalculateSlotRotation()
    {
        return Quaternion.Euler(-roofSlopeAngle, 180f, 0f);
    }

    private void OnItemPlaced()
    {
        OnProgressChanged?.Invoke(placedItems.Count);

        if (IsComplete)
            OnCompleted?.Invoke();
    }

    private void DestroyPreviewAtIndex(int index)
    {
        if (index < 0 || index >= previews.Count) return;

        var preview = previews[index];
        if (preview != null)
        {
            #if UNITY_EDITOR
            if (!Application.isPlaying)
                DestroyImmediate(preview);
            else
                Destroy(preview);
            #else
            Destroy(preview);
            #endif
            
            previews[index] = null;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        TotalCount = roofWidth * roofLayers;
    }

    [ContextMenu("Recreate Preview")]
    public void RecreatePreview()
    {
        if (roofHolder == null)
            roofHolder = transform;

        if (previewPrefab != null && showPreview)
        {
            ClearPreviews();
            CreatePreviewItems();
            UnityEditor.EditorUtility.SetDirty(gameObject);
        }
    }

    [ContextMenu("Clear Preview")]
    public void ClearPreviewObjects()
    {
        ClearPreviews();
        UnityEditor.EditorUtility.SetDirty(gameObject);
    }

    private void CreatePreviewItems()
    {
        TotalCount = roofWidth * roofLayers;
        previews.Clear();

        for (int i = 0; i < TotalCount; i++)
        {
            Vector3 localPosition = CalculateSlotPosition(i);
            Quaternion localRotation = CalculateSlotRotation();

            GameObject preview = UnityEditor.PrefabUtility.InstantiatePrefab(previewPrefab) as GameObject;
            if (preview == null)
                preview = Instantiate(previewPrefab);

            preview.transform.SetParent(roofHolder, false);
            preview.transform.localPosition = localPosition;
            preview.transform.localRotation = localRotation;
            preview.name = $"Preview_{i:00}";
            previews.Add(preview);
        }
    }

    private void ClearPreviews()
    {
        foreach (var preview in previews)
        {
            if (preview != null)
                DestroyImmediate(preview);
        }
        previews.Clear();
    }
#endif
}