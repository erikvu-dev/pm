using UnityEngine;
using UnityEngine.InputSystem;

public class camera_rotation : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;
    [SerializeField] private Transform playertransform;
    [SerializeField] private float rotationSpeed;

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();
        Vector3 eulerAngles = transform.rotation.eulerAngles;

        xRotation -= input.y * rotationSpeed;
        yRotation += input.x * rotationSpeed;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        eulerAngles.x = xRotation;
        eulerAngles.y = yRotation;

        transform.rotation = Quaternion.Euler(eulerAngles);
    }
}
