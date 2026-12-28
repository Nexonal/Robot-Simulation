using UnityEngine;

public class DroneCollision : MonoBehaviour
{
    [SerializeField] private GameObject explosionPrefab;

    private DroneStrikeManager manager;
    private bool isLeader;

    private bool exploded = false;

    public void SetManager(DroneStrikeManager strikeManager, bool leader)
    {
        manager = strikeManager;
        isLeader = leader;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (exploded)
            return;

        if (collision.gameObject.CompareTag("Enemy") ||
            collision.gameObject.layer == LayerMask.NameToLayer("ground"))
        {
            Explode();
        }
    }

    void Explode()
    {
        exploded = true;

        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }

        if (manager != null)
        {
            if (isLeader)
                manager.EndStrike();
            else
                manager.DroneDestroyed(gameObject);
        }

        Destroy(gameObject);
    }
}