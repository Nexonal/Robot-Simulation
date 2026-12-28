using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;



public class IKSolver : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    public LegManager manager;
    [SerializeField] private Transform arm, shoulder, elbow, wrist, tip;
    public Vector3 Target;
    private float upperLength, LowerLength, handLength;

    [SerializeField] private LayerMask groundMask;
    [SerializeField] float stretchThreshold = 4f;
    [SerializeField] float minThreshold = 0.2f;
    [SerializeField] float moveTime = 0.2f;
    private bool moving = false;
    private float startMoveTime = 0f;
    private Vector3 currTarget;
    private Vector3 newTarget;

    [SerializeField] private float angleOffset = 0f;


    [SerializeField] float legSmoothingSpeed = 50f;

    private Quaternion defaultArmRotation;


    void Start()
    {
        defaultArmRotation = arm.localRotation;

        upperLength = (elbow.position - shoulder.position).magnitude;
        LowerLength = (wrist.position - elbow.position).magnitude;
        handLength = (tip.position - wrist.position).magnitude;

        Debug.Log(upperLength);
        Debug.Log(LowerLength);
        Debug.Log(handLength);

        //Target = new Vector3(0, 0, 0);


        currTarget = Target;

    }

    void Update()
    {


        var ul = upperLength;
        var ll = LowerLength;
        var hl = handLength;

        var wristTarget = Target + Vector3.up * hl;
        float s2wt = (wristTarget - shoulder.position).magnitude;   //shoulder to wrist target
        float s2t = (Target - shoulder.position).magnitude;         //shoulder to final target
        if (ul + ll > s2wt)
        {
            Debug.Log("case 1");
            arm.transform.LookAt(wristTarget);


            //

            var theta = Mathf.Acos((ul * ul + s2wt * s2wt - ll * ll) / (2 * ul * s2wt)) * Mathf.Rad2Deg;
            var phi = Mathf.Acos((ul * ul + ll * ll - s2wt * s2wt) / (2 * ul * ll)) * Mathf.Rad2Deg;

            var lambda = 180 - phi;
            shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.AngleAxis(theta, Vector3.left), Time.deltaTime * legSmoothingSpeed);
            elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.AngleAxis(-lambda, Vector3.left), Time.deltaTime * legSmoothingSpeed);

            Vector3 parentEuler = wrist.parent.eulerAngles;
            wrist.transform.eulerAngles = new Vector3(90, parentEuler.y, parentEuler.z);
        }
        else if (ul + ll + hl > s2t)
        {
            Debug.Log("case 2");
            arm.transform.LookAt(Target);

            //Vector3 direction = Target - arm.position;

            //// Rotation that would normally look at the target
            //Quaternion lookRot = Quaternion.LookRotation(direction);

            //// Convert to Euler angles
            //Vector3 euler = lookRot.eulerAngles;

            //// Convert 0-360 to -180 to 180
            //float y = Mathf.DeltaAngle(0, euler.y);

            //// Clamp the Y rotation
            //y = Mathf.Clamp(y, -30f, 30f);

            //// Apply the clamped rotation
            //arm.rotation = Quaternion.Euler(euler.x, y, euler.z);

            //

            var theta = Mathf.Acos(((ul + ll) * (ul + ll) + s2t * s2t - hl * hl) / (2 * (ul + ll) * s2t)) * Mathf.Rad2Deg;
            var phi = Mathf.Acos(((ul + ll) * (ul + ll) + hl * hl - s2t * s2t) / (2 * (ul + ll) * hl)) * Mathf.Rad2Deg;

            var lambda = 180 - phi;
            shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.AngleAxis(theta, Vector3.left), Time.deltaTime * legSmoothingSpeed);
            elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.AngleAxis(0, Vector3.left), Time.deltaTime * legSmoothingSpeed);
            wrist.localRotation = Quaternion.Slerp(wrist.localRotation, Quaternion.AngleAxis(-lambda, Vector3.left), Time.deltaTime * legSmoothingSpeed);
        }
        else
        {
            Debug.Log("Case 3");
            arm.transform.LookAt(Target);

            //Vector3 direction = Target - arm.position;

            //// Rotation that would normally look at the target
            //Quaternion lookRot = Quaternion.LookRotation(direction);

            //// Convert to Euler angles
            //Vector3 euler = lookRot.eulerAngles;

            //// Convert 0-360 to -180 to 180
            //float y = Mathf.DeltaAngle(0, euler.y);

            //// Clamp the Y rotation
            //y = Mathf.Clamp(y, -30f, 30f);

            //// Apply the clamped rotation
            //arm.rotation = Quaternion.Euler(euler.x, y, euler.z);


            //

            shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.AngleAxis(0, Vector3.left), Time.deltaTime * legSmoothingSpeed);
            elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.AngleAxis(0, Vector3.left), Time.deltaTime * legSmoothingSpeed);
            wrist.localRotation = Quaternion.Slerp(wrist.localRotation, Quaternion.AngleAxis(0, Vector3.left), Time.deltaTime * legSmoothingSpeed);
        }

        Vector3 transformShadow = new Vector3(transform.position.x, 0, transform.position.z);
        //var dist = (transformShadow - Target).magnitude;

        var dist = (transform.position - Target).magnitude;

        Debug.Log($"dist = {dist}, transform.position = {transform.position}, Target = {Target}");


        //if ((dist > stretchThreshold || dist < minThreshold) && !moving)
        //{
        //    moving = true;
        //    startMoveTime = Time.time;
        //    currTarget = Target;

        //    Debug.Log($"Transform Position: {transform.position}");
        //    newTarget = new Vector3(transform.position.x + 3f, 0, transform.position.z);
        //}
        Debug.Log($"{name} CanStep = {manager.CanStep(this)}");
        if ((dist > stretchThreshold || dist < minThreshold) && !moving && manager.CanStep(this))
        {
            moving = true;
            startMoveTime = Time.time;
            currTarget = Target;
            //newTarget = new Vector3(transform.position.x + 3f, 0, transform.position.z);

            Vector3 moveDir = player.MoveDirection;

            Vector3 desired = transform.position + moveDir * 3f;

            if (moveDir.sqrMagnitude > 0.001f)
            {
                //newTarget = transform.position + moveDir * 3f;
                //newTarget.y = Target.y;


                RaycastHit hit;

                //if (Physics.Raycast(desired + Vector3.up * 5f,
                //                    Vector3.down,
                //                    out hit,
                //                    10f))
                //{
                //    newTarget = hit.point;
                //}
                Vector3 rayOrigin = desired + Vector3.up * 10f;

                if (Physics.Raycast(rayOrigin,
                    Vector3.down,
                    out hit,
                    float.MaxValue,
                    groundMask))
                {
                    newTarget = hit.point;
                }
                else
                {
                    // If no ground is found, just use the desired position.
                    newTarget = desired;
                }
                Debug.DrawRay(desired + Vector3.up * 5f, Vector3.down * 10f,Color.red, 10f);
            }
            //else
            //{
            //    newTarget = transform.position;
            //}
            //newTarget.y = 0f;


            Debug.DrawRay(
                desired + Vector3.up * 5f,
                Vector3.down * 10f,
                Color.red
            );

        }
        if (moving)
        {
            Debug.Log($"moving = {moving}");

            float timePassed = Time.time - startMoveTime;
            float t = timePassed / moveTime;
            Target.x = Mathf.Lerp(currTarget.x, newTarget.x, t);
            Target.y = Mathf.Lerp(currTarget.y, newTarget.y, t);

            Target.z = Mathf.Lerp(currTarget.z, newTarget.z, t);

            //if ((Target - newTarget).magnitude < minThreshold)
            //{
            //    //Target = newTarget;
            //    moving = false;
            //}
            if ((Target - newTarget).magnitude < minThreshold)
            {
                Debug.Log(name + " finished");
                moving = false;
                manager.FinishedStep(this);
            }
        }
        Debug.Log($"Current: {currTarget}");
        Debug.Log($"Current: {currTarget}");
        Debug.Log($"New: {newTarget}");

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(Target, 0.1f);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(newTarget, 0.15f);


    }
}