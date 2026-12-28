using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Car : MonoBehaviour
{
    [Header("Driving")]
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float maxSpeed = 15f;

    [Header("Steering")]
    [SerializeField] private float rotationPerSecond = 120f;

    [Header("Drifting")]
    [SerializeField] private float driftRotationDivider = 1.5f;

    [Header("Player")]
    [SerializeField] private Transform driverSeat;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Transform exitPoint;

    public Transform DriverSeat => driverSeat;
    public Transform CameraPivot => cameraPivot;
    public Transform ExitPoint => exitPoint;

    [Header("Camera Look")]
    [SerializeField] private float lookSensitivity = 0.4f;
    [SerializeField] private float maxLookYaw = 180f;
    [SerializeField] private float maxLookUp = 70f;
    [SerializeField] private float maxLookDown = -40f;

    private float camYaw;
    private float camPitch;

    private Rigidbody rb;
    private Player driver;

    private float currentSpeed;

    private bool forwardPressed;
    private bool backPressed;
    private bool leftPressed;
    private bool rightPressed;
    private bool isDrifting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Enter(Player player)
    {
        driver = player;

        camYaw = 0f;
        camPitch = 0f;
        cameraPivot.localRotation = Quaternion.identity;
    }

    public void Exit()
    {
        driver = null;

        currentSpeed = 0f;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void Update()
    {
        if (driver == null)
            return;

        // Driving input
        forwardPressed = Keyboard.current.wKey.isPressed;
        backPressed = Keyboard.current.sKey.isPressed;
        leftPressed = Keyboard.current.aKey.isPressed;
        rightPressed = Keyboard.current.dKey.isPressed;

        isDrifting = Keyboard.current.leftShiftKey.isPressed;

        // Camera look
        Vector2 mouse = Mouse.current.delta.ReadValue();

        camYaw += mouse.x * lookSensitivity;
        camPitch -= mouse.y * lookSensitivity;

        camYaw = Mathf.Clamp(camYaw, -maxLookYaw, maxLookYaw);
        camPitch = Mathf.Clamp(camPitch, maxLookDown, maxLookUp);

        cameraPivot.localRotation =
            Quaternion.Euler(camPitch, camYaw, 0f);
    }

    void FixedUpdate()
    {
        if (driver == null)
            return;

        float deltaSpeed = acceleration * Time.fixedDeltaTime;

        if (forwardPressed)
            currentSpeed += deltaSpeed;
        else if (backPressed)
            currentSpeed -= deltaSpeed;
        else
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deltaSpeed);

        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);

        if (Mathf.Abs(currentSpeed) > 0.05f)
        {
            float rotationAmount =
                rotationPerSecond * Time.fixedDeltaTime;

            rotationAmount *= currentSpeed / maxSpeed;

            if (isDrifting)
                rotationAmount /= driftRotationDivider;

            if (leftPressed)
            {
                rb.MoveRotation(
                    rb.rotation *
                    Quaternion.Euler(0f, -rotationAmount, 0f));
            }

            if (rightPressed)
            {
                rb.MoveRotation(
                    rb.rotation *
                    Quaternion.Euler(0f, rotationAmount, 0f));
            }
        }

        Vector3 moveDirection = transform.forward;

        if (isDrifting)
        {
            if (leftPressed)
                moveDirection += transform.right;

            if (rightPressed)
                moveDirection -= transform.right;
        }

        Vector3 desiredVelocity =
            moveDirection.normalized * currentSpeed;

        desiredVelocity.y = rb.linearVelocity.y;

        rb.linearVelocity = desiredVelocity;
    }
}