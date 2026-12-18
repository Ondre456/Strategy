using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WorkerBotTargetTrigger : MonoBehaviour
{
    private Transform _target;

    public event Action<Transform> TargetReached;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_target == null)
        {
            return;
        }

        Transform otherTransform = other.transform;

        if (otherTransform != _target && !otherTransform.IsChildOf(_target))
        {
            return;
        }

        Transform reachedTarget = _target;
        _target = null;

        TargetReached?.Invoke(reachedTarget);
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    public void ClearTarget()
    {
        _target = null;
    }
}
