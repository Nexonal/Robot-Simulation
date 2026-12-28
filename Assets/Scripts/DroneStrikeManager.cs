using System.Collections.Generic;
using UnityEngine;

public class DroneStrikeManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private Camera droneCamera;

    [Header("Drone Prefabs")]
    [SerializeField] private GameObject leadDronePrefab;
    [SerializeField] private GameObject wingDronePrefab;

    [Header("Spawn")]
    [SerializeField] private Transform launchPoint;

    [Header("V Formation")]
    [SerializeField] private int wingDronePairs = 3;      // Number of pairs
    [SerializeField] private float sideSpacing = 2f;      // Horizontal spacing
    [SerializeField] private float backSpacing = 2f;      // Distance behind leader

    private GameObject leadDrone;
    private readonly List<GameObject> drones = new List<GameObject>();

    public bool StrikeActive { get; private set; }

    void Start()
    {
        StrikeActive = false;

        droneCamera.enabled = false;
        player.ThirdPersonCamera.enabled = true;
        player.CannonCamera.enabled = false;
    }

    public void StartStrike()
    {
        if (StrikeActive)
            return;

        StrikeActive = true;

        player.enabled = false;

        SpawnDrones();

        player.ThirdPersonCamera.enabled = false;
        player.CannonCamera.enabled = false;
        droneCamera.enabled = true;
    }

    private void SpawnDrones()
    {
        drones.Clear();

        //=========================
        // Leader
        //=========================
        leadDrone = Instantiate(
            leadDronePrefab,
            launchPoint.position,
            launchPoint.rotation);

        drones.Add(leadDrone);

        DroneCollision leadCollision = leadDrone.GetComponent<DroneCollision>();

        if (leadCollision != null)
        {
            leadCollision.SetManager(this, true);
        }

        //=========================
        // V Formation Wing Drones
        //=========================
        for (int i = 0; i < wingDronePairs; i++)
        {
            float side = sideSpacing * (i + 1);
            float back = backSpacing * (i + 1);

            // Left side
            SpawnWingDrone(
                -launchPoint.right * side - launchPoint.forward * back);

            // Right side
            SpawnWingDrone(
                 launchPoint.right * side - launchPoint.forward * back);
        }

        //=========================
        // Camera Follow
        //=========================
        DroneCameraFollow follow = droneCamera.GetComponent<DroneCameraFollow>();

        if (follow != null)
        {
            follow.SetTarget(leadDrone.transform);
        }
    }

    private void SpawnWingDrone(Vector3 offset)
    {
        GameObject drone = Instantiate(
            wingDronePrefab,
            launchPoint.position + offset,
            launchPoint.rotation);

        drones.Add(drone);

        DroneCollision collision = drone.GetComponent<DroneCollision>();

        if (collision != null)
        {
            collision.SetManager(this, false);
        }

        WingDroneController wing = drone.GetComponent<WingDroneController>();

        if (wing != null)
        {
            wing.SetLeader(leadDrone.transform, drones);
        }
    }

    public void DroneDestroyed(GameObject drone)
    {
        drones.Remove(drone);

        if (drone == leadDrone)
        {
            EndStrike();
        }
    }

    public void EndStrike()
    {
        StrikeActive = false;

        foreach (GameObject drone in drones)
        {
            if (drone != null)
            {
                Destroy(drone);
            }
        }

        drones.Clear();

        droneCamera.enabled = false;

        player.ThirdPersonCamera.enabled = true;
        player.CannonCamera.enabled = false;

        player.enabled = true;
    }
}