using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    public enum PlayerState
    {
        Walking,
        Driving,
        Roboting
    }

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.25f;

    [Header("Camera")]
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("Car")]
    [SerializeField] private float enterCarDistance = 2f;

    private Car nearbyCar;
    private Car currentCar;

    [Header("Mech")]
    [SerializeField] private Mech mech;
    [SerializeField] private MechController console;

    private MovingPlatform currentPlatform;
    private Vector3 platformVelocity;

    private Rigidbody rb;

    private float yaw;
    private float pitch;
    private Vector2 moveInput;
    private bool isGrounded;

    private Vector3 originalCamLocalPos;
    private Quaternion originalCamLocalRot;

    public PlayerState State { get; private set; } = PlayerState.Walking;

    public Camera PlayerCamera => playerCamera;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        originalCamLocalPos = cameraHolder.localPosition;
        originalCamLocalRot = cameraHolder.localRotation;
    }

    void Update()
    {
        switch (State)
        {
            case PlayerState.Walking:

                WalkingUpdate();

                if (Keyboard.current.eKey.wasPressedThisFrame &&
                    nearbyCar != null &&
                    Vector3.Distance(transform.position, nearbyCar.DriverSeat.position) <= enterCarDistance)
                {
                    EnterCar(nearbyCar);
                }
                else if (Keyboard.current.eKey.wasPressedThisFrame &&
                         console.PlayerNearby)
                {
                    EnterMech();
                }

                break;

            case PlayerState.Driving:

                if (Keyboard.current.qKey.wasPressedThisFrame)
                {
                    ExitCar();
                }

                break;

            case PlayerState.Roboting:

                if (Keyboard.current.oKey.wasPressedThisFrame)
                {
                    ExitMech();
                }

                break;
        }
    }

    void WalkingUpdate()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue();

        yaw += mouse.x * mouseSensitivity;
        pitch -= mouse.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            moveInput.y++;

        if (Keyboard.current.sKey.isPressed)
            moveInput.y--;

        if (Keyboard.current.aKey.isPressed)
            moveInput.x--;

        if (Keyboard.current.dKey.isPressed)
            moveInput.x++;

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }


    void FixedUpdate()
    {
        if (State != PlayerState.Walking)
            return;

        // Ground Check
        isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance + 0.1f,
            groundLayer);

        Vector3 move =
            transform.forward * moveInput.y +
            transform.right * moveInput.x;

        if (move.sqrMagnitude > 1f)
            move.Normalize();

        platformVelocity = currentPlatform != null
            ? currentPlatform.Velocity
            : Vector3.zero;

        Vector3 velocity = rb.linearVelocity;

        velocity.x = move.x * moveSpeed + platformVelocity.x;
        velocity.z = move.z * moveSpeed + platformVelocity.z;

        // Keep gravity and jumping
        rb.linearVelocity = velocity;
    }
    void EnterCar(Car car)
    {
        State = PlayerState.Driving;

        currentCar = car;

        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        cameraHolder.SetParent(car.DriverSeat);
        cameraHolder.localPosition = Vector3.zero;
        cameraHolder.localRotation = Quaternion.identity;

        car.Enter(this);
    }

    void ExitCar()
    {
        cameraHolder.SetParent(transform);
        cameraHolder.localPosition = originalCamLocalPos;
        cameraHolder.localRotation = originalCamLocalRot;

        transform.position = currentCar.ExitPoint.position;

        GetComponent<MeshRenderer>().enabled = true;
        GetComponent<Collider>().enabled = true;

        rb.isKinematic = false;

        currentCar.Exit();

        currentCar = null;

        State = PlayerState.Walking;
    }

    void EnterMech()
    {
        State = PlayerState.Roboting;

        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        playerCamera.enabled = false;

        mech.Enter();
    }

    void ExitMech()
    {
        mech.Exit();

        transform.position = mech.ExitPoint.position;

        GetComponent<MeshRenderer>().enabled = true;
        GetComponent<Collider>().enabled = true;

        rb.isKinematic = false;

        playerCamera.enabled = true;

        State = PlayerState.Walking;
    }

    private void OnTriggerEnter(Collider other)
    {
        Car car = other.GetComponentInParent<Car>();

        if (car != null)
        {
            nearbyCar = car;
            Debug.Log("Entered car trigger");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Car car = other.GetComponentInParent<Car>();

        if (car != null && car == nearbyCar)
        {
            nearbyCar = null;
            Debug.Log("Exited car trigger");
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.collider.TryGetComponent(out MovingPlatform platform))
        {
            foreach (ContactPoint contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    currentPlatform = platform;
                    return;
                }
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.TryGetComponent(out MovingPlatform platform))
        {
            if (platform == currentPlatform)
                currentPlatform = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + Vector3.down * (groundCheckDistance + 0.1f));
    }


    public string GetInstructionText()
    {
        switch (State)
        {
            case PlayerState.Walking:

                if (nearbyCar != null &&
                    Vector3.Distance(transform.position, nearbyCar.DriverSeat.position) <= enterCarDistance)
                {
                    return "Press E to enter the car";
                }

                if (console.PlayerNearby)
                {
                    return "Press E to use the mech computer";
                }

                return "Explore";

            case PlayerState.Driving:

                return "Drive to the mech computer\nPress Q to exit the car";

            case PlayerState.Roboting:

                return
                    "E - Scan\n" +
                    "Q - Missile\n" +
                    "Right Click - Aim Cannon\n" +
                    "Left Click - Fire Slime Balls\n" +
                    "R - Drone Mode\n" +
                    "O - Exit Mech";
        }

        return "";
    }
}