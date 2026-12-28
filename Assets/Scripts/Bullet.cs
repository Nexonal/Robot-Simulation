using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [Header("Bullet")]
    [SerializeField] private float speed = 40f;
    [SerializeField] private float lifeTime = 5f;

    [Header("Slime")]
    [SerializeField] private GameObject slimePrefab;
    [SerializeField] private Vector3 groundSlimeScale = Vector3.one;

    private Rigidbody rb;
    private bool hasCollided;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifeTime);
    }

    private void OnDestroy()
    {
        // Bullet expired without hitting anything
        if (!hasCollided)
        {
            SpawnGroundSlime(transform.position);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        hasCollided = true;

        // Hit an enemy
        Enemy enemy = collision.collider.GetComponent<Enemy>();

        if (enemy != null)
        {
            GameObject slimeObj = Instantiate(
                slimePrefab,
                enemy.transform.position,
                Quaternion.identity);

            slime1 slime = slimeObj.GetComponent<slime1>();

            Collider enemyCollider = enemy.GetComponent<Collider>();
            slime.transform.localScale = enemyCollider.bounds.size;

            slime.AttachToEnemy(enemy);

            Destroy(gameObject);
            return;
        }

        // Hit existing slime
        slime1 existingSlime = collision.collider.GetComponent<slime1>();

        if (existingSlime != null)
        {
            existingSlime.Grow();

            Destroy(gameObject);
            return;
        }

        // Hit the ground
        if (collision.gameObject.layer == LayerMask.NameToLayer("ground"))
        {
            SpawnGroundSlime(collision.contacts[0].point);
        }

        Destroy(gameObject);
    }

    private void SpawnGroundSlime(Vector3 position)
    {
        GameObject slimeObj = Instantiate(
            slimePrefab,
            position,
            Quaternion.identity);

        slimeObj.transform.localScale = groundSlimeScale;
    }
}