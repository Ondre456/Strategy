using System;
using UnityEngine;

[RequireComponent(typeof(ResourceData))]
[RequireComponent(typeof(ResourcePhysics))]
[RequireComponent(typeof(ResourceFalling))]
[RequireComponent(typeof(ResourceFallingEffects))]
public class Resource : MonoBehaviour
{
    private ResourceData _data;
    private ResourcePhysics _physics;
    private ResourceFalling _falling;
    private ResourceFallingEffects _effects;

    public int Amount => _data != null ? _data.Amount : 0;

    public event Action<Resource> Collected;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        CacheComponents();
        _falling.Landed += _effects.PlayImpactEffect;
    }

    private void OnDisable()
    {
        _falling.Landed -= _effects.PlayImpactEffect;
    }

    public void Initialize(int amount, Vector3 spawnScale)
    {
        CacheComponents();

        transform.SetParent(null);
        _data.SetAmount(amount);
        _effects.ResetEffects(spawnScale);
        _physics.SetActive(true);
    }

    public void Launch(Vector3 force)
    {
        CacheComponents();
        _physics.Launch(force);
    }

    public void SetPhysicsActive(bool isActive)
    {
        CacheComponents();
        _physics.SetActive(isActive);
    }

    public void ReturnToPool()
    {
        transform.SetParent(null);
        Collected?.Invoke(this);
    }

    private void CacheComponents()
    {
        if (_data == null)
        {
            _data = GetComponent<ResourceData>();
            _physics = GetComponent<ResourcePhysics>();
            _falling = GetComponent<ResourceFalling>();
            _effects = GetComponent<ResourceFallingEffects>();
        }
    }
}
