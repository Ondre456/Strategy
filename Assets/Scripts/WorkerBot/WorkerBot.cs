using System;
using UnityEngine;

[RequireComponent(typeof(WorkerBotMovement))]
[RequireComponent(typeof(WorkerBotTargetTrigger))]
[RequireComponent(typeof(WorkerBotCarrier))]
public class WorkerBot : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private WorkerBotConfig _config;

    private WorkerBotMovement _movement;
    private WorkerBotTargetTrigger _targetTrigger;
    private WorkerBotCarrier _carrier;

    private Base _base;
    private Resource _targetResource;
    private Transform _moveTarget;

    public WorkerBotConfig Config => _config;
    public bool IsBusy => _targetResource != null || _carrier.IsCarrying || _moveTarget != null;

    public event Action<WorkerBot, Resource> ResourceDelivered;

    private void Awake()
    {
        _movement = GetComponent<WorkerBotMovement>();
        _targetTrigger = GetComponent<WorkerBotTargetTrigger>();
        _carrier = GetComponent<WorkerBotCarrier>();

        _movement.Initialize(_config);
        _carrier.Initialize(_config);
    }

    private void OnEnable()
    {
        _targetTrigger.TargetReached += OnTargetReached;
    }

    private void OnDisable()
    {
        _targetTrigger.TargetReached -= OnTargetReached;
    }

    public void SetBase(Base ownerBase)
    {
        _base = ownerBase;
    }

    public void AssignResource(Resource resource)
    {
        if (resource == null || IsBusy)
        {
            return;
        }

        _targetResource = resource;
        MoveTo(_targetResource.transform);
    }

    private void MoveTo(Transform target)
    {
        if (target == null)
        {
            return;
        }

        _moveTarget = target;
        _movement.SetTarget(target);
        _targetTrigger.SetTarget(target);
    }

    private void OnTargetReached(Transform reachedTarget)
    {
        _moveTarget = null;
        _movement.ClearTarget();

        if (_targetResource != null && reachedTarget == _targetResource.transform)
        {
            Resource resourceToPick = _targetResource;
            _targetResource = null;

            _carrier.PickUp(resourceToPick);

            if (_base != null)
            {
                MoveTo(_base.transform);
            }

            return;
        }

        if (_base != null && reachedTarget == _base.transform && _carrier.IsCarrying)
        {
            Resource delivered = _carrier.Release();
            _base.ReceiveResources(delivered.Amount);
            delivered.ReturnToPool();

            ResourceDelivered?.Invoke(this, delivered);
        }
    }
}
