using UnityEngine;
using UnityEngine.InputSystem;

public class DroneMovement : MonoBehaviour
{
    [Header("Seguimiento del mouse")]
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float followGain = 5f;
    [SerializeField] private float maxAcceleration = 60f;

    private Rigidbody rb;
    private Camera cam;

    private Vector2 screenPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
    }

    public void GetMouseInWorldPosition(InputAction.CallbackContext cbx)
    {
        screenPos = cbx.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            screenPos = mouse.position.ReadValue();
        }

        Vector2 clamped = screenPos;
        clamped.x = Mathf.Clamp(clamped.x, 0f, Screen.width);
        clamped.y = Mathf.Clamp(clamped.y, 0f, Screen.height);

        Vector3 mouseWorld = cam.ScreenToWorldPoint(new Vector3(clamped.x, clamped.y, 0f));

        Vector3 toMouse = mouseWorld - transform.position;
        toMouse.z = 0f;
        Vector3 desiredVelocity = Vector3.ClampMagnitude(toMouse * followGain, maxSpeed);
        Vector3 velocityError = desiredVelocity - rb.velocity;
        Vector3 acceleration = velocityError / Time.fixedDeltaTime;
        acceleration = Vector3.ClampMagnitude(acceleration, maxAcceleration);
        rb.AddForce(acceleration, ForceMode.Acceleration);
    }
}