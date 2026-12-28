using UnityEngine;

public class BodyHeightController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask ground;

    [Header("Body Settings")]
    [SerializeField] private float bodyHeight = 1.2f;
    [SerializeField] private float raycastHeight = 5f;
    [SerializeField] private float raycastDistance = 10f;
    [SerializeField] private float smoothSpeed = 8f;

    private void LateUpdate()
    {
        RaycastHit hit;

        Vector3 rayOrigin = transform.position + Vector3.up * raycastHeight;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, float.MaxValue, ground))
        {
            float desiredY = hit.point.y + bodyHeight;

            Vector3 pos = transform.position;
            pos.y = Mathf.Lerp(pos.y, desiredY, Time.deltaTime * smoothSpeed);

            transform.position = pos;
        }

        Debug.DrawRay(rayOrigin, Vector3.down * raycastDistance, Color.green);
    }
}