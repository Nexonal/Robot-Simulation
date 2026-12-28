using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class LeadDroneController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float flySpeed = 30f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float pitchSpeed = 70f;
    [SerializeField] private float maxRoll = 30f;
    [SerializeField] private float rollSmooth = 5f;

    private Rigidbody rb;

    private float yawInput;
    private float pitchInput;
    private float rollAngle;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        ReadInput();
        HandleMovement();
    }

    void ReadInput()
    {
        yawInput = 0f;
        pitchInput = 0f;

        if (Keyboard.current.aKey.isPressed)
            yawInput = -1f;

        if (Keyboard.current.dKey.isPressed)
            yawInput = 1f;

        if (Keyboard.current.wKey.isPressed)
            pitchInput = -1f;

        if (Keyboard.current.sKey.isPressed)
            pitchInput = 1f;
    }

    void HandleMovement()
    {
        // Calculate new rotation
        Quaternion deltaRotation = Quaternion.Euler(
            pitchInput * pitchSpeed * Time.fixedDeltaTime,
            yawInput * turnSpeed * Time.fixedDeltaTime,
            0f);

        Quaternion targetRotation = rb.rotation * deltaRotation;

        // Smooth banking
        float targetRoll = -yawInput * maxRoll;
        rollAngle = Mathf.Lerp(
            rollAngle,
            targetRoll,
            rollSmooth * Time.fixedDeltaTime);

        Vector3 euler = targetRotation.eulerAngles;
        targetRotation = Quaternion.Euler(euler.x, euler.y, rollAngle);

        rb.MoveRotation(targetRotation);

        // Fly forward using velocity
        rb.linearVelocity = targetRotation * Vector3.forward * flySpeed;
    }
}