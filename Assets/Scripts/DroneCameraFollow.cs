using UnityEngine;
using UnityEngine.InputSystem;

public class DroneCameraFollow : MonoBehaviour
{
    [Header("Follow")]
    [SerializeField] private Vector3 behindOffset = new Vector3(0f, 2f, -8f);
    [SerializeField] private Vector3 frontOffset = new Vector3(0f, 2f, 8f);

    [SerializeField] private float followSpeed = 8f;
    [SerializeField] private float rotationSpeed = 8f;

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        bool lookBehind = Mouse.current != null && Mouse.current.rightButton.isPressed;

        Vector3 offset = lookBehind ? frontOffset : behindOffset;

        Vector3 desiredPosition = target.TransformPoint(offset);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime);

        Quaternion desiredRotation;

        if (lookBehind)
        {
            // Look back at the drone
            Vector3 direction = (target.position - transform.position).normalized;
            desiredRotation = Quaternion.LookRotation(direction, Vector3.up);
        }
        else
        {
            // Normal chase camera
            desiredRotation = Quaternion.LookRotation(target.forward, Vector3.up);
        }

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotationSpeed * Time.deltaTime);
    }
}