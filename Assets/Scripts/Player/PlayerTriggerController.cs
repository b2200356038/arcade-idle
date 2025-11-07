using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTriggerController : MonoBehaviour
{
    [SerializeField] private StackController stackController;
    [SerializeField] private StackSettings settings;

    private readonly Dictionary<object, Coroutine> _activeRoutines = new();
    private WaitForSeconds _interactionWait;

    private void Awake()
    {
        _interactionWait = new WaitForSeconds(settings.interactionInterval);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryStartRoutine<ICollectable>(other, HandleCollectRoutine);
        TryStartRoutine<IDroppable>(other, HandleDropRoutine);
    }

    private void OnTriggerExit(Collider other)
    {
        TryStopRoutine<ICollectable>(other);
        TryStopRoutine<IDroppable>(other);
    }

    private void TryStartRoutine<T>(Collider other, System.Func<T, IEnumerator> routineFunc)
    {
        if (other.TryGetComponent(out T component) && !_activeRoutines.ContainsKey(component))
        {
            Coroutine routine = StartCoroutine(routineFunc(component));
            _activeRoutines.Add(component, routine);
        }
    }

    private void TryStopRoutine<T>(Collider other)
    {
        if (other.TryGetComponent(out T component) && _activeRoutines.TryGetValue(component, out var routine))
        {
            StopCoroutine(routine);
            _activeRoutines.Remove(component);
        }
    }

    private IEnumerator HandleCollectRoutine(ICollectable collectable)
    {
        while (true)
        {
            if (stackController.TryCollect(collectable))
                yield return _interactionWait;
            else
                yield return null;
        }
    }

    private IEnumerator HandleDropRoutine(IDroppable droppable)
    {
        while (true)
        {
            if (stackController.TryDrop(droppable))
                yield return _interactionWait;
            else
                yield return null;
        }
    }
}
