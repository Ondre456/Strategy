using UnityEngine;

public class WorkerBotCarrier : MonoBehaviour
{
    [SerializeField] private Transform _carryPoint;

    private WorkerBotConfig _config;
    private Resource _carriedResource;

    public bool IsCarrying => _carriedResource != null;
    public Resource CarriedResource => _carriedResource;

    public void Initialize(WorkerBotConfig config)
    {
        _config = config;

        if (_carryPoint == null)
        {
            GameObject point = new GameObject("CarryPoint");
            point.transform.SetParent(transform);
            point.transform.localPosition = _config != null ? _config.CarryOffset : new Vector3(0f, 0.5f, 0.8f);
            point.transform.localRotation = Quaternion.identity;
            _carryPoint = point.transform;
        }
    }

    public void PickUp(Resource resource)
    {
        if (resource == null || IsCarrying)
        {
            return;
        }

        float scaleMultiplier = _config != null ? _config.CarryScaleMultiplier : 0.4f;

        _carriedResource = resource;
        _carriedResource.SetPhysicsActive(false);
        _carriedResource.transform.SetParent(_carryPoint);
        _carriedResource.transform.localScale *= scaleMultiplier;

        float halfDepth = _carriedResource.transform.localScale.z * 0.5f;
        _carriedResource.transform.localPosition = new Vector3(0f, 0f, halfDepth);
        _carriedResource.transform.localRotation = Quaternion.identity;
    }

    public Resource Release()
    {
        Resource released = _carriedResource;
        _carriedResource = null;
        return released;
    }
}
