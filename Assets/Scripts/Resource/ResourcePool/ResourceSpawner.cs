using UnityEngine;

[RequireComponent(typeof(SpawnPointFinder))]
public class ResourceSpawner : MonoBehaviour
{
    [Header("Spawn Height")]
    [SerializeField] private float _spawnHeight = 30f;

    [Header("Resource Parameters")]
    [SerializeField] private Vector2Int _amountRange = new Vector2Int(10, 100);
    [SerializeField] private Vector3 _minScale = Vector3.one * 0.5f;
    [SerializeField] private Vector3 _maxScale = Vector3.one * 1.5f;

    [Header("Launch")]
    [SerializeField] private float _downwardForce = 100f;

    private SpawnPointFinder _pointFinder;

    private void Awake()
    {
        _pointFinder = GetComponent<SpawnPointFinder>();
    }

    public bool TrySpawn(Resource item)
    {
        if (!_pointFinder.TryReserveFreePoint(item, out Vector3 targetGroundPoint))
        {
            return false;
        }

        int amount = Random.Range(_amountRange.x, _amountRange.y + 1);
        float progress = Mathf.InverseLerp(_amountRange.x, _amountRange.y, amount);
        Vector3 scale = Vector3.Lerp(_minScale, _maxScale, progress);

        Vector3 spawnPosition = targetGroundPoint + Vector3.up * _spawnHeight;
        Quaternion spawnRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        item.transform.SetParent(null);
        item.transform.SetPositionAndRotation(spawnPosition, spawnRotation);

        item.gameObject.SetActive(true);
        item.Initialize(amount, scale);
        item.Launch(Vector3.down * _downwardForce);

        return true;
    }


    public void ReleaseSpawnPoint(Resource item)
    {
        _pointFinder.ReleasePoint(item);
    }
}
