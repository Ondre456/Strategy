using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class ResourcePhysics : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private Collider _collider;

    public bool IsKinematic
    {
        get
        {
            CacheComponents();
            return _rigidbody.isKinematic;
        }
    }

    private void Awake()
    {
        CacheComponents();
    }

    public void SetActive(bool isActive)
    {
        CacheComponents();
        _collider.enabled = isActive;
        _rigidbody.isKinematic = !isActive;
    }

    public void Launch(Vector3 force)
    {
        CacheComponents();

        _rigidbody.interpolation = RigidbodyInterpolation.None;
        _rigidbody.position = transform.position;
        _rigidbody.rotation = transform.rotation;

        SetActive(true);

        _rigidbody.useGravity = true;
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;

        _rigidbody.AddForce(force, ForceMode.Impulse);
    }


    private void CacheComponents()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
        }
    }
}
