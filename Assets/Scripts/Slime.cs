using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using Unity.VisualScripting;

public class Slime : MonoBehaviour
{
    [SerializeField] private float mass = 1;
    [SerializeField] private float Drag = 0;
    [SerializeField] private float angularDrag = 0.05f;
    [SerializeField] private float colliderSize = 0.035f;
    [SerializeField] private float spring = 100;
    private Mesh mesh;

    private List<Transform> bones = new List<Transform>();
    private Dictionary<Vector3, List<int>> vUsed = new Dictionary<Vector3, List<int>>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        for (int idx = 0; idx < mesh.vertices.Length; idx++)
        {
            var vPos = mesh.vertices[idx];
            if (!vUsed.ContainsKey(vPos)) vUsed.Add(vPos, new List<int>());
            vUsed[vPos].Add(idx);
        }

        foreach (var v in vUsed)
        {
            GameObject bone = new GameObject("bone");
            bone.transform.parent = transform;
            bone.transform.localPosition = v.Key;
            bones.Add(bone.transform);

        }
        foreach (var bone in bones)
        {
            var rb = bone.gameObject.AddComponent<Rigidbody>();
            var collider = bone.gameObject.AddComponent<SphereCollider>();
            var joint = bone.gameObject.AddComponent<SpringJoint>();


            rb.mass = mass;
            rb.linearDamping = Drag;
            rb.angularDamping = angularDrag;
            rb.constraints = RigidbodyConstraints.FreezeRotationY;
            collider.radius = colliderSize;
            joint.spring = spring;
            joint.connectedBody = GetComponent<Rigidbody>();

        }

        foreach (var bone in bones)
        {
            foreach (var otherbones in bones)
            {
                if (bone == otherbones) continue;
                var springJoint = bone.gameObject.AddComponent<SpringJoint>();
                springJoint.spring = spring;
                springJoint.connectedBody = otherbones.GetComponent<Rigidbody>();

            }
        }
        foreach (var bone in bones)
        {
            Debug.DrawLine(transform.position, bone.position, Color.red, 0.1f);
        }
    }
    private void FixedUpdate()
    {
        Vector3[] deformedV = new Vector3[mesh.vertices.Length];
        for (int i = 0; i < bones.Count; i++)
        {
            foreach (var idx in vUsed.ElementAt(i).Value)
            {
                deformedV[idx] = bones[i].transform.localPosition;
            }
        }
        mesh.vertices = deformedV;

        // Update the mesh
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }


    // Update is called once per frame
    void Update()
    {
        foreach (var bone in bones)
        {
            Debug.DrawLine(transform.position, bone.position, Color.red, 0.1f);
        }

    }

}
