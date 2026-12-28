//using NUnit.Framework;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]




public class BOID : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float maxSpeed;
    [SerializeField] private float steeringTime;
    [SerializeField, Range(0, 1)] private float SeekWeight;
    [SerializeField] private float activationDistance = 10f;

    private Rigidbody rb;
    private Vector3 velocity;
    private bool isDisabled = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private Vector3 Seek()
    {
        var desiredVelocity = Vector3.ClampMagnitude(target.position - transform.position, maxSpeed);
        var steeringVector = desiredVelocity - rb.linearVelocity;
        return steeringVector * SeekWeight;
    }

    public void DisableBoid()
    {
        isDisabled = true;
        rb.linearVelocity = Vector3.zero;
        enabled = false;   // Stops FixedUpdate from running
    }

    private void FixedUpdate()
    {
        if (isDisabled)
            return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance <= activationDistance)
        {
            Vector3 steeringVector = Seek();

            Vector3 expectedEndPosition = transform.position +
                Vector3.ClampMagnitude(rb.linearVelocity + steeringVector, maxSpeed);

            rb.linearVelocity = Vector3.SmoothDamp(
                rb.linearVelocity,
                expectedEndPosition - transform.position,
                ref velocity,
                steeringTime
            );

            if (rb.linearVelocity.sqrMagnitude > 0.01f)
            {
                transform.LookAt(transform.position + rb.linearVelocity);
            }
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

}
