using System.Collections.Generic;
using UnityEngine;

public class DroneFlocking : MonoBehaviour
{
    [Header("Flocking")]
    [SerializeField] private float separationRadius = 3f;
    [SerializeField] private float separationWeight = 2f;

    [SerializeField] private float alignmentWeight = 1f;

    [SerializeField] private float cohesionWeight = 1f;

    [Header("Obstacle Avoidance")]
    [SerializeField] private float obstacleDistance = 5f;
    [SerializeField] private float avoidanceWeight = 3f;

    public Vector3 CalculateSteering(
        Transform leader,
        List<GameObject> drones)
    {
        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 cohesion = Vector3.zero;

        int neighbours = 0;

        foreach (GameObject drone in drones)
        {
            if (drone == null)
                continue;

            if (drone == gameObject)
                continue;

            float distance =
                Vector3.Distance(transform.position,
                                 drone.transform.position);

            if (distance > separationRadius)
                continue;

            neighbours++;

            // Separation
            separation +=
                (transform.position - drone.transform.position).normalized
                / Mathf.Max(distance, 0.1f);

            // Alignment
            alignment += drone.transform.forward;

            // Cohesion
            cohesion += drone.transform.position;
        }

        if (neighbours > 0)
        {
            alignment =
                (alignment / neighbours).normalized;

            cohesion =
                ((cohesion / neighbours) - transform.position).normalized;
        }

        Vector3 avoidance = Vector3.zero;

        RaycastHit hit;

        if (Physics.Raycast(
            transform.position,
            transform.forward,
            out hit,
            obstacleDistance))
        {
            avoidance = hit.normal;
        }

        Vector3 steering =
            separation * separationWeight +
            alignment * alignmentWeight +
            cohesion * cohesionWeight +
            avoidance * avoidanceWeight;

        return steering.normalized;
    }
}