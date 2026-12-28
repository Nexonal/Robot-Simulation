using UnityEngine;

public class BOID_CODE : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float steeringTime;
    [SerializeField][Range(0, 1)] private float SeekWeight;
    private Rigidbody rb;
    [SerializeField] private float lookAheadDistance;
    [SerializeField] private float avoidDistance;
    [SerializeField][Range(0, 1)] private float obstacleAvoidanceWeight;
    private Vector3 velocity;


    private void FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        float closestDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemy.transform;
            }
        }

        target = closest;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        FindClosestEnemy();
    }


    private Vector3 Seek()
    {

        if (target == null)
            return Vector3.zero;

        var desiredVelocity = Vector3.ClampMagnitude(
            target.position - transform.position,
            maxSpeed);

        var steeringVector = desiredVelocity - rb.linearVelocity;
        return steeringVector * SeekWeight;

    }

    private Vector3 obstacleAvoidance()
    {
        var steeringVector = Vector3.zero;
        bool obstacleDetected = Physics.SphereCast(
            transform.position, 2f, rb.linearVelocity.normalized,
            out RaycastHit hitInfo, lookAheadDistance,
            LayerMask.GetMask("Ground"));
        if (!obstacleDetected)
        {
            return steeringVector;
        }

        var avoidDirection = Vector3.Cross(transform.up, rb.linearVelocity).normalized;
        var targetPosition = hitInfo.point + avoidDirection * avoidDistance;
        var desiredVelocity = Vector3.ClampMagnitude(targetPosition - transform.position, maxSpeed);
        steeringVector = desiredVelocity - rb.linearVelocity;
        return steeringVector * obstacleAvoidanceWeight;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {


        Vector3 steeringVector = Seek() + obstacleAvoidance();
        var expectedEndPosition = transform.position +
            Vector3.ClampMagnitude(rb.linearVelocity + steeringVector, maxSpeed);
        Vector3.SmoothDamp(transform.position, expectedEndPosition, ref velocity, steeringTime);
        rb.linearVelocity = velocity;
        transform.LookAt(transform.position + rb.linearVelocity);
    }
}
