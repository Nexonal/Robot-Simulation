using UnityEngine;

public class Balance : MonoBehaviour
{
    private Rigidbody[] bodies;
    private bool activated = false;

    private void Awake()
    {
        bodies = GetComponentsInChildren<Rigidbody>();

        // Freeze every rigidbody
        foreach (Rigidbody rb in bodies)
        {
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (activated)
            return;

        if (collision.gameObject.CompareTag("Hit"))
        {
            activated = true;

            // Unfreeze every rigidbody
            foreach (Rigidbody rb in bodies)
            {
                rb.constraints = RigidbodyConstraints.None;
            }
        }
    }
}