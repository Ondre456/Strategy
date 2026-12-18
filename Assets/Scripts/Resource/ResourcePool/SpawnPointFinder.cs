using System.Collections.Generic;
using UnityEngine;

public class SpawnPointFinder : MonoBehaviour
{
    [Header("Area")]
    [SerializeField] private Terrain _terrain;
    [SerializeField] private float _spawnRadius = 50f;

    [Header("Obstacle Check")]
    [SerializeField] private float _minDistanceBetweenResources = 3.5f;
    [SerializeField] private float _obstacleCheckRadius = 2f;
    [SerializeField] private LayerMask _obstacleMask = ~0;
    [SerializeField] private int _maxAttempts = 30;

    private readonly Dictionary<Resource, Vector3> _reservedPoints = new Dictionary<Resource, Vector3>();

    public bool TryReserveFreePoint(Resource resource, out Vector3 freePoint)
    {
        for (int i = 0; i < _maxAttempts; i++)
        {
            Vector3 candidate = GetRandomGroundPoint();

            if (!IsTooCloseToReserved(candidate) && !HasPhysicalObstacles(candidate))
            {
                _reservedPoints[resource] = candidate;
                freePoint = candidate;
                return true;
            }
        }

        freePoint = Vector3.zero;
        return false;
    }

    public void ReleasePoint(Resource resource)
    {
        if (resource != null)
        {
            _reservedPoints.Remove(resource);
        }
    }

    private Vector3 GetRandomGroundPoint()
    {
        Vector2 randomCircle = Random.insideUnitCircle * _spawnRadius;
        float x = transform.position.x + randomCircle.x;
        float z = transform.position.z + randomCircle.y;

        float groundY = _terrain != null
            ? _terrain.SampleHeight(new Vector3(x, 0f, z)) + _terrain.transform.position.y
            : transform.position.y;

        return new Vector3(x, groundY, z);
    }

    private bool IsTooCloseToReserved(Vector3 candidate)
    {
        float minSqrDistance = _minDistanceBetweenResources * _minDistanceBetweenResources;

        foreach (Vector3 reserved in _reservedPoints.Values)
        {
            Vector3 diff = candidate - reserved;
            diff.y = 0f;

            if (diff.sqrMagnitude < minSqrDistance)
            {
                return true;
            }
        }

        return false;
    }

    private bool HasPhysicalObstacles(Vector3 groundPoint)
    {
        Vector3 checkCenter = groundPoint + Vector3.up * (_obstacleCheckRadius * 0.5f);

        Collider[] hits = Physics.OverlapSphere(
            checkCenter,
            _obstacleCheckRadius,
            _obstacleMask,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider hit in hits)
        {
            if (hit is TerrainCollider)
            {
                continue;
            }

            return true;
        }

        return false;
    }
}
