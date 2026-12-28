using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector3 moveDirection = Vector3.right;
    [SerializeField] private float distance = 5f;
    [SerializeField] private float speed = 2f;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Vector3 lastPosition;

    public Vector3 Velocity { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        startPosition = transform.position;
        lastPosition = transform.position;

        moveDirection.Normalize();
    }

    private void FixedUpdate()
    {
        float offset = Mathf.Sin(Time.time * speed) * distance;

        Vector3 newPosition =
            startPosition +
            transform.TransformDirection(moveDirection) * offset;

        Velocity = (newPosition - lastPosition) / Time.fixedDeltaTime;

        rb.MovePosition(newPosition);

        lastPosition = newPosition;
    }
}