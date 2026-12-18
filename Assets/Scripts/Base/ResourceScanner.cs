using UnityEngine;

public class ResourceScanner : MonoBehaviour
{
    [Header("Scanning")]
    [SerializeField] private float _scanRadius = 100f;
    [SerializeField] private float _scanInterval = 2f;
    [SerializeField] private LayerMask _resourceLayerMask = ~0;

    private readonly ResourceRegistry _registry = new ResourceRegistry();
    private float _scanTimer;

    private void Start()
    {
        ScanResources();
    }

    private void Update()
    {
        _scanTimer += Time.deltaTime;

        if (_scanTimer < _scanInterval)
        {
            return;
        }

        _scanTimer = 0f;
        ScanResources();
    }

    public Resource GetFreeResource()
    {
        return _registry.GetFreeResource();
    }

    public void RemoveResource(Resource resource)
    {
        _registry.RemoveResource(resource);
    }

    private void ScanResources()
    {
        _registry.CleanInvalid();

        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            _scanRadius,
            _resourceLayerMask
        );

        foreach (Collider item in colliders)
        {
            Resource resource = item.GetComponentInParent<Resource>();

            if (resource != null)
            {
                _registry.AddFreeResource(resource);
            }
        }
    }
}
