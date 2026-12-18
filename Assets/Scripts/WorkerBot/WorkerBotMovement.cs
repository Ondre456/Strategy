using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WorkerBotMovement : MonoBehaviour
{
    private WorkerBotConfig _config;
    private Rigidbody _rb;
    private Transform _target;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void Initialize(WorkerBotConfig config)
    {
        _config = config;
    }

    private void FixedUpdate()
    {
        if (_target == null || _config == null)
        {
            return;
        }

        Vector3 direction = _target.position - _rb.position;
        direction.y = 0f;

        if (direction.magnitude <= _config.StopDistance)
        {
            return;
        }

        direction.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Quaternion rotation = Quaternion.RotateTowards(
            _rb.rotation,
            targetRotation,
            _config.RotationSpeed * Time.fixedDeltaTime
        );

        _rb.MoveRotation(rotation);
        _rb.MovePosition(_rb.position + direction * _config.MoveSpeed * Time.fixedDeltaTime);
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
