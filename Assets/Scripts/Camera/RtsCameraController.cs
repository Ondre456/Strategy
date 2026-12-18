
using UnityEngine;
using UnityEngine.InputSystem;

public class RtsCameraController : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float edgeSize = 15f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 0.2f;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 20f;
    [SerializeField] private float minZoom = 10f;
    [SerializeField] private float maxZoom = 60f;

    [Header("Camera Bounds")]
    [SerializeField] private float minX = -50f;
    [SerializeField] private float maxX = 50f;
    [SerializeField] private float minZ = -50f;
    [SerializeField] private float maxZ = 50f;

    [Header("Smooth Movement")]
    [SerializeField] private float smoothSpeed = 10f;

    private Vector3 targetPosition;
    private Vector3 cameraOffset;

    private float targetZoom;

    private Vector2 lastMousePosition;

    private bool isRotating;

    private void Start()
    {
        targetPosition = transform.position;

        cameraOffset = cameraTransform.localPosition;

        targetZoom = cameraOffset.magnitude;

        LookAtPivot();
    }

    private void Update()
    {
        HandleRotation();
        HandleMovement();
        HandleZoom();

        ApplyMovement();
        ApplyZoom();
    }

    // =========================
    // ROTATION
    // =========================

    private void HandleRotation()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.middleButton.wasPressedThisFrame)
        {
            isRotating = true;

            lastMousePosition = Mouse.current.position.ReadValue();
        }

        if (Mouse.current.middleButton.isPressed && isRotating)
        {
            Vector2 mousePosition =
                Mouse.current.position.ReadValue();

            float deltaX = mousePosition.x - lastMousePosition.x;

            transform.Rotate(
                Vector3.up,
                deltaX * rotationSpeed,
                Space.World
            );

            lastMousePosition = mousePosition;
        }

        if (Mouse.current.middleButton.wasReleasedThisFrame)
        {
            isRotating = false;
        }
    }

    // =========================
    // MOVEMENT
    // =========================

    private void HandleMovement()
    {
        if (isRotating)
            return;

        Vector3 direction = Vector3.zero;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                vertical += 1;

            if (Keyboard.current.sKey.isPressed)
                vertical -= 1;

            if (Keyboard.current.dKey.isPressed)
                horizontal += 1;

            if (Keyboard.current.aKey.isPressed)
                horizontal -= 1;
        }

        if (Mouse.current != null)
        {
            Vector2 mousePosition =
                Mouse.current.position.ReadValue();

            if (mousePosition.y >= Screen.height - edgeSize)
                vertical += 1;

            if (mousePosition.y <= edgeSize)
                vertical -= 1;

            if (mousePosition.x >= Screen.width - edgeSize)
                horizontal += 1;

            if (mousePosition.x <= edgeSize)
                horizontal -= 1;
        }

        // Направления относительно поворота Pivot
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        direction = forward * vertical + right * horizontal;

        direction.y = 0f;

        direction.Normalize();

        targetPosition += direction * moveSpeed * Time.deltaTime;

        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);
    }

    // =========================
    // ZOOM
    // =========================

    private void HandleZoom()
    {
        if (Mouse.current == null || isRotating)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        targetZoom -= scroll * zoomSpeed * Time.deltaTime;

        targetZoom = Mathf.Clamp(
            targetZoom,
            minZoom,
            maxZoom
        );
    }

    // =========================
    // APPLY MOVEMENT
    // =========================

    private void ApplyMovement()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        LookAtPivot();
    }

    // =========================
    // APPLY ZOOM
    // =========================

    private void ApplyZoom()
    {
        if (cameraTransform == null)
            return;

        Vector3 direction = cameraOffset.normalized;

        cameraOffset = direction * targetZoom;

        cameraTransform.localPosition = cameraOffset;

        LookAtPivot();
    }
    // =========================
    // CAMERA LOOK
    // =========================

    private void LookAtPivot()
    {
        if (cameraTransform == null)
            return;

        cameraTransform.LookAt(transform.position);
    }
}
