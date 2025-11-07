using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AIWorker : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private StackController stackController;
    [SerializeField] private Animator animator;

    [Header("Targets")]
    [SerializeField] private CollectableStorage[] collectTargets;
    [SerializeField] private MonoBehaviour[] dropTargets; 

    [Header("Settings")]
    [SerializeField] private float stoppingDistance = 0.5f;

    private readonly int _speed = Animator.StringToHash("Speed");

    [Header("DEBUG")]
    [SerializeField] private AIState currentState;
    [SerializeField] private Transform currentTarget;
    [SerializeField] private bool isRunning;

    private void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
        
        if (stackController == null)
            stackController = GetComponentInChildren<StackController>();
        
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Start()
    {
        agent.stoppingDistance = stoppingDistance;
        currentState = AIState.FindingCollectTarget;
        _lastPosition = transform.position;
    }

    private Vector3 _lastPosition;

    private void Update()
    {
        UpdateBehaviour();
        UpdateAnimation();
        UpdateStackMovement();
    }

    private void UpdateBehaviour()
    {
        switch (currentState)
        {
            case AIState.FindingCollectTarget:
                HandleFindingCollectTarget();
                break;

            case AIState.MovingToCollect:
                HandleMovingToCollect();
                break;

            case AIState.Collecting:
                HandleCollecting();
                break;

            case AIState.FindingDropTarget:
                HandleFindingDropTarget();
                break;

            case AIState.MovingToDrop:
                HandleMovingToDrop();
                break;

            case AIState.Dropping:
                HandleDropping();
                break;
        }
    }

    private void HandleFindingCollectTarget()
    {
        if (stackController.IsFull)
        {
            currentState = AIState.FindingDropTarget;
            return;
        }

        CollectableStorage nearest = FindNearestCollectTarget();
        if (nearest != null)
        {
            currentTarget = nearest.transform;
            Vector3 destination = GetWaitingPoint(nearest.transform);
            agent.SetDestination(destination);
            
            currentState = AIState.MovingToCollect;
        }
    }

    private void HandleMovingToCollect()
    {
        if (currentTarget == null)
        {
            currentState = AIState.FindingCollectTarget;
            return;
        }
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            currentState = AIState.Collecting;
        }
    }

    private void HandleCollecting()
    {
        if (stackController.IsFull)
        {
            currentState = AIState.FindingDropTarget;
        }
        else if (currentTarget != null)
        {
            var collectable = currentTarget.GetComponent<ICollectable>();
            if (collectable != null && !collectable.HasItems())
            {
                currentState = AIState.FindingCollectTarget;
            }
        }
    }

    private void HandleFindingDropTarget()
    {
        if (stackController.IsEmpty)
        {
            currentState = AIState.FindingCollectTarget;
            return;
        }

        Transform nearest = FindNearestDropTarget();
        if (nearest != null)
        {
            currentTarget = nearest;
            Vector3 destination = GetWaitingPoint(nearest);
            agent.SetDestination(destination);
            
            currentState = AIState.MovingToDrop;
        }
    }

    private void HandleMovingToDrop()
    {
        if (currentTarget == null)
        {
            currentState = AIState.FindingDropTarget;
            return;
        }
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            currentState = AIState.Dropping;
        }
    }

    private void HandleDropping()
    {
        if (stackController.IsEmpty)
        {
            currentState = AIState.FindingCollectTarget;
        }
        else if (currentTarget != null)
        {
            var droppable = currentTarget.GetComponent<IDroppable>();
            if (droppable != null)
            {
                if (droppable is Storage storage && storage.IsFull)
                {
                    currentState = AIState.FindingDropTarget;
                }
                else if (droppable is RoofBuilder roof && roof.IsComplete)
                {
                    currentState = AIState.FindingDropTarget;
                }
            }
        }
    }

    private CollectableStorage FindNearestCollectTarget()
    {
        CollectableStorage nearest = null;
        float nearestDist = float.MaxValue;

        foreach (var target in collectTargets)
        {
            if (target == null) continue;

            ICollectable collectable = target;
            if (!collectable.HasItems()) continue;

            float dist = Vector3.Distance(transform.position, target.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = target;
            }
        }

        return nearest;
    }

    private Transform FindNearestDropTarget()
    {
        Transform nearest = null;
        float nearestDist = float.MaxValue;

        foreach (var target in dropTargets)
        {
            if (target == null) continue;

            IDroppable droppable = target as IDroppable;
            if (droppable == null) continue;
            if (droppable is Storage storage && storage.IsFull)
                continue;
            if (droppable is RoofBuilder roof && roof.IsComplete)
                continue;
            float dist = Vector3.Distance(transform.position, target.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = target.transform;
            }
        }
        return nearest;
    }
    
    private Vector3 GetWaitingPoint(Transform target)
    {
        if (target == null) return target.position;
        var storage = target.GetComponent<Storage>();
        if (storage != null && storage.AIWaitingPoint != null)
        {
            return storage.AIWaitingPoint.position;
        }
        return target.position;
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;
        float speed = agent.velocity.magnitude / agent.speed;
        animator.SetFloat(_speed, speed);
        isRunning = speed > 0.1f;
    }
    
    private void UpdateStackMovement()
    {
        if (stackController == null) return;
        stackController.UpdateStackMovement(agent.velocity.magnitude);
        _lastPosition = transform.position;
    }

    public void SetActive(bool active)
    {
        agent.isStopped = !active;
    }
}

public enum AIState
{
    FindingCollectTarget,
    MovingToCollect,
    Collecting,
    FindingDropTarget,
    MovingToDrop,
    Dropping
}