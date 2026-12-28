using UnityEngine;

public class Missile : MonoBehaviour
{
    [Header("Launch")]
    [SerializeField] private float launchSpeed = 30f;
    [SerializeField] private float activationDelay = 0.75f;

    [Header("Homing")]
    [SerializeField] private float maxSpeed = 30f;
    [SerializeField] private float steeringTime = 0.3f;
    [SerializeField, Range(0, 1)] private float seekWeight = 1f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private float lookAheadDistance = 5f;
    [SerializeField] private float avoidDistance = 2f;
    [SerializeField, Range(0, 1)] private float obstacleAvoidanceWeight = 0.8f;

    [Header("Rotation")]
    [SerializeField] private float rotateSpeed = 1f; // Degrees per second


    [Header("Explosion")]
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionForce = 10f;
    [SerializeField] private float upwardsModifier = 1f;
    [SerializeField] private float damage = 100f;

    private Rigidbody rb;
    private Transform target;

    private Vector3 velocity;
    private bool homingActive;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Fire straight ahead once
        rb.linearVelocity = transform.forward * launchSpeed;

        Invoke(nameof(ActivateHoming), activationDelay);
    }

    private void ActivateHoming()
    {
        homingActive = true;
    }

    private void FixedUpdate()
    {
        // Always face the direction we're moving
        RotateTowardsVelocity();

        // Fly straight until homing activates
        if (!homingActive)
            return;

        FindClosestEnemy();

        Vector3 steering = Seek() + ObstacleAvoidance();

        Vector3 desiredVelocity =
            Vector3.ClampMagnitude(rb.linearVelocity + steering, maxSpeed);

        rb.linearVelocity = Vector3.SmoothDamp(
            rb.linearVelocity,
            desiredVelocity,
            ref velocity,
            steeringTime);
    }


    private void RotateTowardsVelocity()
    {
        if (rb.linearVelocity.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(rb.linearVelocity.normalized) *
            Quaternion.Euler(90f, 0f, 0f); // was 180f, 0f, 0f

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.fixedDeltaTime);
    }
    private void FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        float closestDistance = Mathf.Infinity;
        target = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = enemy.transform;
            }
        }
    }

    private Vector3 Seek()
    {
        if (target == null)
            return Vector3.zero;

        Vector3 desiredVelocity =
            (target.position - transform.position).normalized * maxSpeed;

        return (desiredVelocity - rb.linearVelocity) * seekWeight;
    }

    private Vector3 ObstacleAvoidance()
    {
        if (rb.linearVelocity.sqrMagnitude < 0.01f)
            return Vector3.zero;

        if (!Physics.SphereCast(
                transform.position,
                0.5f,
                rb.linearVelocity.normalized,
                out RaycastHit hit,
                lookAheadDistance,
                LayerMask.GetMask("ground")))
        {
            return Vector3.zero;
        }

        Vector3 avoidDirection =
            Vector3.Cross(Vector3.up, rb.linearVelocity).normalized;

        Vector3 targetPosition =
            hit.point + avoidDirection * avoidDistance;

        Vector3 desiredVelocity =
            (targetPosition - transform.position).normalized * maxSpeed;

        return (desiredVelocity - rb.linearVelocity) * obstacleAvoidanceWeight;
    }

    private void Explode()
    {
        // Spawn explosion particles
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity);

            ParticleSystem ps = explosion.GetComponent<ParticleSystem>();

            if (ps != null)
            {
                Destroy(explosion, ps.main.duration + ps.main.startLifetime.constantMax);
            }
            else
            {
                // Fallback if there's no ParticleSystem on the root
                Destroy(explosion, 5f);
            }
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider hit in hits)
        {
            Rigidbody body = hit.attachedRigidbody;

            if (body != null)
            {
                body.AddExplosionForce(
                    explosionForce,
                    transform.position,
                    explosionRadius,
                    upwardsModifier,
                    ForceMode.Impulse);
            }

            if (hit.CompareTag("Enemy"))
            {
                Enemy enemy = hit.GetComponent<Enemy>();

                // Damage logic here
            }
        }

        Destroy(gameObject);

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") ||
            collision.gameObject.layer == LayerMask.NameToLayer("ground"))
        {
            Explode();
        }
    }
}