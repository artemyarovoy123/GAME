using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.HableCurve;

[RequireComponent (typeof(CoinMesh))]
public class CoinDeformation : MonoBehaviour
{
    private CoinMesh mesh;

    private float[] depth;

    [SerializeField] private float range = 0.3f;
    [SerializeField] private float force = 0.05f;

    public float[] Depth
    {
        get
        {
            return depth;
        }

        set { }
    }

    void Start()
    {
        mesh = GetComponent<CoinMesh>();

        Init();
    }

    private void Init()
    {
        // initializing depth array
        depth = new float[mesh.vertices.Length];
        for (int i = 0; i < mesh.vertices.Length; i++) depth[i] = 1f;

        UpdateColors();
    }

    public void UpdateColors()
    {
        for (int i = 0; i < depth.Length; i++)
        {
            mesh.ChangeColor(i, Color.Lerp(
                new Color(0.3f, 0.15f, 0f, 0f), // depth = 0
                new Color(1f, 0.84f, 0f), // depth = 1
                depth[i]
                ));

            mesh.Upload();
        }
    }

    public void Hit(Vector2 pos)
    {
        var local = (Vector2)transform.InverseTransformPoint(pos);

        int closest = 0;
        float minDist = float.MaxValue;
        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            float d = Vector2.Distance(mesh.vertices[i], local);
            if (d < minDist) { minDist = d; closest = i; }
        }

        Vector2 center = mesh.vertices[closest];

        for (int i = 0; i < mesh.vertices.Length; i++)
        {
            float dist = Vector2.Distance(mesh.vertices[i], center);
            if (dist > range) continue;

            float t = dist / range;

            float falloff = Mathf.SmoothStep(1f, 0f, t);

            Vector2 dir = (mesh.vertices[i] - center).normalized;

            mesh.MoveVertice(i, dir * Mathf.Lerp(-(force*0.7f), force*1.2f, dist / range) * falloff);

            float depthChange = force * Mathf.SmoothStep(1f, 0f, t);

            depth[i] = Mathf.Clamp01(depth[i] - depthChange);
        }

        UpdateColors();
    }

    private void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        var wp = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var local = (Vector2)transform.InverseTransformPoint(wp);

        if (local.magnitude > mesh.Radius*1.5f) return;

        Hit(wp);
    }
}
