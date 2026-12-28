using UnityEngine;
using UnityEngine.InputSystem;

public class Cannon : MonoBehaviour
{
    [SerializeField] private PlayerController player;

    [Header("Rotation")]
    [SerializeField] private float rotateSpeed = 180f;
    [SerializeField] private float mouseSensitivity = 0.15f;

    [Header("Limits")]
    [SerializeField] private float maxYaw = 60f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 30f;

    private float currentYaw;
    private float currentPitch;

    private bool wasAiming = false;

    void Update()
    {
        if (!player.IsAiming)
        {
            wasAiming = false;

            // Follow third-person camera horizontally only
            float targetYaw =
                Mathf.DeltaAngle(
                    player.transform.eulerAngles.y,
                    player.ThirdPersonCamera.transform.eulerAngles.y);

            targetYaw = Mathf.Clamp(targetYaw, -maxYaw, maxYaw);

            currentYaw = Mathf.MoveTowards(
                currentYaw,
                targetYaw,
                rotateSpeed * Time.deltaTime);

            currentPitch = 0f;

            transform.localRotation =
                Quaternion.Euler(currentPitch, currentYaw, 0f);

            return;
        }

        // First frame entering aiming mode
        if (!wasAiming)
        {
            Vector3 angles = transform.localEulerAngles;

            currentPitch = angles.x;
            currentYaw = angles.y;

            if (currentPitch > 180f)
                currentPitch -= 360f;

            if (currentYaw > 180f)
                currentYaw -= 360f;

            wasAiming = true;
        }

        Vector2 mouse = Mouse.current.delta.ReadValue();

        currentYaw += mouse.x * mouseSensitivity;
        currentPitch -= mouse.y * mouseSensitivity;

        currentYaw = Mathf.Clamp(currentYaw, -maxYaw, maxYaw);
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        Quaternion target =
            Quaternion.Euler(currentPitch, currentYaw, 0f);

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            target,
            rotateSpeed * Time.deltaTime);
    }
}