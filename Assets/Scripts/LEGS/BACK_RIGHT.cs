using UnityEngine;

public class BACK_RIGHT : MonoBehaviour
{
    [SerializeField] private Transform arm, shoulder, elbow, wrist, tip;
    public Vector3 Target;
    private float upperLength, LowerLength, handLength;


    [SerializeField] float stretchThreshold = 4f;
    [SerializeField] float minThreshold = 0.2f;
    [SerializeField] float moveTime = 0.2f;
    [SerializeField] float stepHeight = 3.0f;
    private bool moving = false;
    private float startMoveTime = 0f;
    private Vector3 currTarget;
    private Vector3 newTarget;


    [SerializeField] float legSmoothingSpeed = 50f;


    void Start()
    {
        upperLength = (elbow.position - shoulder.position).magnitude;
        LowerLength = (wrist.position - elbow.position).magnitude;
        handLength = (tip.position - wrist.position).magnitude;

        Debug.Log(upperLength);
        Debug.Log(LowerLength);
        Debug.Log(handLength);

        Target = new Vector3(0, 0, 0);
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
            shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.AngleAxis(0, Vector3.left), Time.deltaTime * legSmoothingSpeed);
            elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.AngleAxis(0, Vector3.left), Time.deltaTime * legSmoothingSpeed);
            wrist.localRotation = Quaternion.Slerp(wrist.localRotation, Quaternion.AngleAxis(0, Vector3.left), Time.deltaTime * legSmoothingSpeed);
        }

        Vector3 transformShadow = new Vector3(transform.position.x, 0, transform.position.z);
        var dist = (transformShadow - Target).magnitude;

        Debug.Log($"dist = {dist}, transform.position = {transform.position}, Target = {Target}");


        if ((dist > stretchThreshold || dist < minThreshold) && !moving)
        {
            moving = true;
            startMoveTime = Time.time;
            currTarget = Target;

            Debug.Log($"Transform Position: {transform.position}");
            newTarget = new Vector3(transform.position.x - 3f, 0, transform.position.z - 1.5f);
        }
        if (moving)
        {
            Debug.Log($"moving = {moving}");

            //float timePassed = Time.time - startMoveTime;
            //float t = timePassed / moveTime;
            //Target.x = Mathf.Lerp(currTarget.x, newTarget.x, t);
            //Target.y = Mathf.Lerp(currTarget.y, newTarget.y, t);

            //Target.z = Mathf.Lerp(currTarget.z, newTarget.z, t);

            float timePassed = Time.time - startMoveTime;
            float t = Mathf.Clamp01(timePassed / moveTime);

            // Move horizontally
            Vector3 pos = Vector3.Lerp(currTarget, newTarget, t);

            // Lift the foot during the step
            pos.y += Mathf.Sin(t * Mathf.PI) * stepHeight;

            Target = pos;

            if ((Target - newTarget).magnitude < minThreshold)
            {
                Target = newTarget;
                moving = false;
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


    }
}
