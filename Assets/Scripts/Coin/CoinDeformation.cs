using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CoinMesh), typeof(CoinCollider))]
public class CoinDeformation : MonoBehaviour
{
    private CoinMesh mesh;
    private CoinCollider collider;

    private float[] depth;

    [SerializeField] private float range = 0.3f;
    [SerializeField] private float force = 0.05f;

    [SerializeField]
    private List<Vector2> directions = new List<Vector2>()
    {
        Vector2.up,
        Vector2.down,
    };

    public float[] Depth => depth;

    void Start()
    {
        mesh = GetComponent<CoinMesh>();
        collider = GetComponent<CoinCollider>();
        Init();

        NormalizeDirections();
    }

    private void NormalizeDirections()
    {
        for (int i = 0; i < directions.Count; i++)
            directions[i] = directions[i].normalized;
    }

    private void Init()
    {
        depth = new float[mesh.vertices.Length];
        for (int i = 0; i < mesh.vertices.Length; i++) depth[i] = 1f;

        UpdateColors();
    }

    public void UpdateColors()
    {
        for (int i = 0; i < depth.Length; i++)
        {
            mesh.ChangeColor(i, Color.Lerp(
                new Color(0.3f, 0.15f, 0f, 0f),
                new Color(1f, 0.84f, 0f),
                depth[i]
            ));
        }

        mesh.Upload();
    }

    private Vector2 GetClosestDirection(Vector2 dir)
    {
        float bestDot = -Mathf.Infinity;
        Vector2 best = Vector2.zero;

        foreach (var d in directions)
        {
            float dot = Vector2.Dot(dir, d);
            if (dot > bestDot)
            {
                bestDot = dot;
                best = d;
            }
        }

        return best;
    }

    [SerializeField] private float directionThreshold = 0.7f;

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

            Vector2 originalDir = (mesh.vertices[i] - center).normalized;

            bool allowed = false;
            Vector2 chosenDir = Vector2.zero;

            foreach (var d in directions)
            {
                float dot = Vector2.Dot(originalDir, d.normalized);

                if (dot >= directionThreshold)
                {
                    allowed = true;
                    chosenDir = d.normalized;
                    break;
                }
            }

            if (!allowed) continue;

            mesh.MoveVertice(i,
                chosenDir * Mathf.Lerp(-(force * 1.4f), force * 2.4f, t) * falloff
            );

            float depthChange = (force * 0.5f) * Mathf.SmoothStep(1f, 0f, t);
            depth[i] = Mathf.Clamp01(depth[i] - depthChange);
        }

        collider.UpdateCollider();
        UpdateColors();
    }

    private void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        var wp = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var local = (Vector2)transform.InverseTransformPoint(wp);

        if (local.magnitude > mesh.Radius * 1.5f) return;

        Hit(wp);
    }
}