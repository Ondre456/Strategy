using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ResourceSpawner))]
public class ResourcePool : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private Resource _resourcePrefab;
    [SerializeField] private int _poolSize = 20;

    [Header("Spawn Timing")]
    [SerializeField] private float _spawnInterval = 3f;
    [SerializeField] private int _maxActiveResources = 10;

    private ResourceSpawner _spawner;
    private readonly Queue<Resource> _pool = new Queue<Resource>();
    private readonly List<Resource> _activeResources = new List<Resource>();

    private void Awake()
    {
        _spawner = GetComponent<ResourceSpawner>();
    }

    private void Start()
    {
        CreatePool();
        StartCoroutine(SpawnRoutine());
    }

    private void OnDestroy()
    {
        UnsubscribeAll(_pool);
        UnsubscribeAll(_activeResources);
    }

    private void CreatePool()
    {
        int instantiateCount = _poolSize;

        if (_resourcePrefab != null && _resourcePrefab.gameObject.scene.IsValid())
        {
            _resourcePrefab.Collected += ReturnResource;
            _resourcePrefab.gameObject.SetActive(false);
            _pool.Enqueue(_resourcePrefab);
            instantiateCount--;
        }

        for (int i = 0; i < instantiateCount; i++)
        {
            Resource item = Instantiate(_resourcePrefab);
            item.Collected += ReturnResource;
            item.gameObject.SetActive(false);
            _pool.Enqueue(item);
        }
    }


    private IEnumerator SpawnRoutine()
    {
        while (enabled)
        {
            yield return new WaitForSeconds(_spawnInterval);

            if (_activeResources.Count < _maxActiveResources && _pool.Count > 0)
            {
                Resource item = _pool.Dequeue();

                if (_spawner.TrySpawn(item))
                {
                    _activeResources.Add(item);
                }
                else
                {
                    _pool.Enqueue(item);
                }
            }
        }
    }


    private void ReturnResource(Resource resource)
    {
        if (resource == null || !_activeResources.Remove(resource))
        {
            return;
        }

        _spawner.ReleaseSpawnPoint(resource);
        resource.gameObject.SetActive(false);
        _pool.Enqueue(resource);
    }


    private void UnsubscribeAll(IEnumerable<Resource> resources)
    {
        foreach (Resource item in resources)
        {
            if (item != null)
            {
                item.Collected -= ReturnResource;
            }
        }
    }
}
