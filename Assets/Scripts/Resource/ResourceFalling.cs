using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class ResourceFalling : MonoBehaviour
{
    private Rigidbody _rb;

    public event Action<Vector3, Vector3, Vector3> Landed;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_rb.isKinematic)
        {
            return;
        }

        if (collision.collider is TerrainCollider)
        {
            Vector3 impactVelocity = _rb.linearVelocity;
            Vector3 impactPoint = collision.contacts[0].point;
            Vector3 impactNormal = collision.contacts[0].normal;

            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.isKinematic = true;

            Landed?.Invoke(impactPoint, impactVelocity, impactNormal);
        }
    }
}
