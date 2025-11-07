using UnityEngine;
[RequireComponent(typeof(ConsumeModule))]
[RequireComponent(typeof(Collider))]
public class TrashCan : MonoBehaviour, IDroppable
{
    [Header("Modules")]
    private ConsumeModule _consumeModule;

    private void Awake()
    {
        ValidateComponents();
    }

    private void ValidateComponents()
    {
        _consumeModule ??= GetComponent<ConsumeModule>();    

    }

    public bool CanReceiveItem(Item item)
    {
        return item != null;
    }
    
    public bool DropItem(Item item)
    {
        _consumeModule.ConsumeItem(item);
        return true;
    }
}