using UnityEngine;

public class CameraBillboard : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    private Transform _cameraTransform;

    private void Awake()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
        }

        if (_camera != null)
        {
            _cameraTransform = _camera.transform;
        }
    }

    private void LateUpdate()
    {
        if (_cameraTransform == null)
        {
            return;
        }

        transform.rotation = _cameraTransform.rotation;
    }
}
