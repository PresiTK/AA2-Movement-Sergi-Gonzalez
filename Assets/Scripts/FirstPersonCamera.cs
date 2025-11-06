using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCamera : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 100f;

    [SerializeField] private float minVAngle = -85f;
    [SerializeField] private float maxVAngle = 85f;

    [SerializeField] private Transform camera;

    private float verticalRotation = 0f;

    void Start()
    {
        if (camera == null)
            camera = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        if (verticalRotation < minVAngle)
        {
            verticalRotation = minVAngle;
        }
        else if (verticalRotation > maxVAngle)
        {
            verticalRotation = maxVAngle;
        }
        camera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }
}
