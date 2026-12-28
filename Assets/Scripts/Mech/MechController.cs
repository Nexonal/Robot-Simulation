using UnityEngine;

public class MechController : MonoBehaviour
{
    public bool PlayerNearby { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            PlayerNearby = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            PlayerNearby = false;
    }
}
