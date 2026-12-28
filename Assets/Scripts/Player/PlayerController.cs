using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;



public class PlayerController : MonoBehaviour

{
    [Header("Drone Strike")]
    [SerializeField] private DroneStrikeManager droneStrikeManager;

    [SerializeField] private ParticleSystem fireEffect;

    [SerializeField] private Camera thirdPersonCamera;
    [SerializeField] private Camera cannonCamera;

    public Camera ThirdPersonCamera => thirdPersonCamera;
    public Camera CannonCamera => cannonCamera;

    public bool IsAiming { get; private set; }
    public Camera ActiveCamera { get; private set; }

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Sonar")]
    [SerializeField] private Transform sonarSphere;
    [SerializeField] private float maxRadius = 10f;
    [SerializeField] private float expandSpeed = 15f;

    private Rigidbody rb;

    private bool isFwdInput;
    private bool isBackInput;
    private bool isLeftInput;
    private bool isRightInput;

    private bool scanning = false;

    private float camRotSpeed = 5f;
    private float mouseX;
    private float mouseY;

    // Used by the IK Solver
    public Vector3 MoveDirection { get; private set; }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {

        // Keyboard input
        isFwdInput = Keyboard.current.wKey.isPressed;
        isBackInput = Keyboard.current.sKey.isPressed;
        isLeftInput = Keyboard.current.aKey.isPressed;
        isRightInput = Keyboard.current.dKey.isPressed;



        // Mouse look

        // Mouse look
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        mouseX += mouseDelta.x * camRotSpeed * Time.deltaTime;
        mouseY -= mouseDelta.y * camRotSpeed * Time.deltaTime;

        mouseY = Mathf.Clamp(mouseY, -90f, 90f);

        IsAiming = Mouse.current.rightButton.isPressed;

        if (!IsAiming)
        {
            thirdPersonCamera.enabled = true;
            cannonCamera.enabled = false;

            thirdPersonCamera.transform.rotation =
                Quaternion.Euler(mouseY, mouseX, 0);

            thirdPersonCamera.transform.position =
                transform.position -
                thirdPersonCamera.transform.forward * 10f;

            cannonCamera.transform.rotation =
                Quaternion.Euler(mouseY, mouseX, 0);

            cannonCamera.transform.position = cannonCamera.transform.position;

            ActiveCamera = thirdPersonCamera;
        }
        else
        {
            thirdPersonCamera.enabled = false;
            cannonCamera.enabled = true;

            cannonCamera.transform.rotation =
                Quaternion.Euler(mouseY, mouseX, 0);

            cannonCamera.transform.position = cannonCamera.transform.position;


            ActiveCamera = cannonCamera;
        }


        // ---------------- Movement ----------------

        Vector3 direction = Vector3.zero;

        if (isFwdInput)
            direction += thirdPersonCamera.transform.forward;

        if (isBackInput)
            direction -= thirdPersonCamera.transform.forward;

        if (isLeftInput)
            direction -= thirdPersonCamera.transform.right;

        if (isRightInput)
            direction += thirdPersonCamera.transform.right;

        direction.y = 0f;

        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        MoveDirection = direction;

        transform.position += MoveDirection * moveSpeed * Time.deltaTime;

        if (MoveDirection != Vector3.zero)
        {
            float targetAngle =
                Mathf.Atan2(MoveDirection.x, MoveDirection.z) * Mathf.Rad2Deg;

            Quaternion targetRotation =
                Quaternion.Euler(0f, targetAngle, 0f);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetRotation,
                8f * Time.deltaTime);
        }



        // Sonar
        if (Keyboard.current.eKey.wasPressedThisFrame && !scanning)
        {
            StartCoroutine(SonarScan());
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {

            Fire();

        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            shoot();
        }
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            droneStrikeManager.StartStrike();
        }
    }



    IEnumerator SonarScan()
    {
        scanning = true;

        float radius = 0f;
        sonarSphere.localScale = Vector3.zero;
        sonarSphere.gameObject.SetActive(true);

        while (radius < maxRadius)
        {
            radius += expandSpeed * Time.deltaTime;
            sonarSphere.localScale = Vector3.one * radius * 2f;

            yield return null;
        }


        Collider[] hits = Physics.OverlapSphere(transform.position, maxRadius);

        foreach (Collider hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.Reveal(10f);
            }
        }

        sonarSphere.gameObject.SetActive(false);
        sonarSphere.localScale = Vector3.zero;

        scanning = false;
    }

    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject missilePrefab;


    public void Fire()
    {

        Instantiate(
    missilePrefab,
    muzzle.position,
    muzzle.rotation);
        if (fireEffect != null)
        {
            ParticleSystem effect = Instantiate(
                fireEffect,
                muzzle.position,
                muzzle.rotation);

            // Destroy after it finishes playing
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
        }

    }


    [SerializeField] private Transform Gun;
    [SerializeField] private Transform CannonCam;
    [SerializeField] private GameObject bullet;


    public void shoot()
    {
        Instantiate(
    bullet,
    Gun.position,
    Gun.rotation);



    }
}
