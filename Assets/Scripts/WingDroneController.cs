using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(DroneFlocking))]
public class WingDroneController : MonoBehaviour
{
    [Header("Formation")]
    [SerializeField] private Vector3 formationOffset;
    [SerializeField] private float flySpeed = 30f;
    [SerializeField] private float rotationSpeed = 5f;

    [Header("Formation Weight")]
    [SerializeField] private float formationWeight = 3f;

    private Rigidbody rb;
    private DroneFlocking flocking;

    private Transform leader;
    private List<GameObject> drones;

    public void SetLeader(Transform leaderTransform, List<GameObject> allDrones)
    {
        leader = leaderTransform;
        drones = allDrones;
    }

    // Allows the manager to assign a unique slot in the formation
    public void SetFormationOffset(Vector3 offset)
    {
        formationOffset = offset;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        flocking = GetComponent<DroneFlocking>();

        rb.useGravity = false;
        rb.linearDamping = 0f;
        rb.angularDamping = 5f;
    }

    void FixedUpdate()
    {
        if (leader == null)
            return;

        MoveToFormation();
    }

    void MoveToFormation()
    {

        // Position this drone should occupy in the V formation
        Vector3 targetPosition = leader.TransformPoint(formationOffset);

        // Direction toward its assigned slot
        Vector3 formationDirection =
            (targetPosition - rb.position).normalized;

        // Flocking (separation, alignment, cohesion, avoidance)
        Vector3 flockDirection = Vector3.zero;

        if (flocking != null)
        {
            flockDirection = flocking.CalculateSteering(leader, drones);
        }

        // Blend formation and flocking
        Vector3 desiredDirection =
            formationDirection * formationWeight +
            flockDirection;

        if (desiredDirection.sqrMagnitude > 0.001f)
        {
            desiredDirection.Normalize();

            // Move using velocity
            rb.linearVelocity = desiredDirection * flySpeed;

            // Face movement direction
            Quaternion targetRotation = Quaternion.LookRotation(desiredDirection);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime));
        }

    }
}