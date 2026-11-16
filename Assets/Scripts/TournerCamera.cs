using UnityEngine;
using UnityEngine.InputSystem;

public class TournerCamera : MonoBehaviour
{
    [SerializeField]
    private Transform cameraTransform;

    [SerializeField]
    public float sensitivity = 0.1f;

    private float rotationX;

    private float rotationY;

    [SerializeField]
    private InputActionReference regarder;

    private void OnEnable()
    {
        regarder.action.Enable();
    }

    private void OnDisable()
    {
        regarder.action.Disable();
    }

    void Update()
    {
        DeplacementCamera();
    }

    private void DeplacementCamera()
    {
        Vector2 mouse = regarder.action.ReadValue<Vector2>();

        rotationY += mouse.x * sensitivity;
        rotationX -= mouse.y * sensitivity;

        rotationX = Mathf.Clamp(rotationX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0);
    }
}
