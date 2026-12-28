using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlatformCarrier : MonoBehaviour
{
    private Rigidbody rb;

    private MovingPlatform currentPlatform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (currentPlatform != null)
        {
            rb.MovePosition(rb.position + currentPlatform.Velocity * Time.fixedDeltaTime);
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
        if (collision.collider.GetComponent<MovingPlatform>() == currentPlatform)
        {
            currentPlatform = null;
        }
    }
}