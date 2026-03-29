using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(CircleMesh))]
public class CircleDeformation : MeshDeformation
{
    private CircleMesh mesh;

    [SerializeField] private float range = 0.3f;

    protected void Start()
    {
        mesh = GetComponent<CircleMesh>();
    }

    public override void Hit(Vector2 pos)
    {
        if (mesh == null) return;

        Vector2 local = (Vector2)transform.InverseTransformPoint(pos);

        int closest = -1;
        float minDist = float.MaxValue;
        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            float d = Vector2.Distance(mesh.vertices[i], local);
            if (d < minDist)
            {
                minDist = d;
                closest = i;
            }
        }

        if (closest < 0) return;

        Vector2 center = mesh.vertices[closest];

        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            float dist = Vector2.Distance(mesh.vertices[i], center);
            if (dist > range) continue;

            float t = dist / range;
            float falloff = Mathf.SmoothStep(1f, 0f, t);

            Vector2 dir = (mesh.vertices[i] - center).normalized;

            mesh.vertices[i] += dir * force * falloff;
        }

        mesh.Upload();
    }

    private void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        Debug.Log(1);
        Vector3 wp = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 local = (Vector2)transform.InverseTransformPoint(wp);

        if (mesh.Radius > 0 && local.magnitude > mesh.Radius * 1.5f) return;
        Debug.Log(2);
        Hit(local);
        Debug.Log(3);
    }
}