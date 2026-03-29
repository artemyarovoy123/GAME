using System.Collections.Generic;
using UnityEngine;

public class CircleMesh : MeshGenerator
{
    [SerializeField] private int rings = 6;
    [SerializeField] private int segments = 24;
    [SerializeField] private float radius = 1f;

    public int Rings { get { return rings; } set { rings = value; } }
    public int Segments { get { return segments; } set { segments = value; } }
    public float Radius { get { return radius; } set { radius = value; } }

    private int[] tris;

    private void Start()
    {
        GenerateVertices();
        Upload();
    }

    public override Vector2[] GenerateVertices()
    {
        int n = 1 + rings * segments;
        vertices = new Vector2[n];
        vertices[0] = Vector2.zero;

        for (int r = 0; r < rings; r++)
        {
            float ringR = radius * (float)(r + 1) / rings;
            for (int s = 0; s < segments; s++)
            {
                float a = s * Mathf.PI * 2f / segments;
                vertices[1 + r * segments + s] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * ringR;
            }
        }

        return vertices;
    }

    public override List<int> GenerateTriangles()
    {
        List<int> t = new List<int>();

        for (int s = 0; s < segments; s++)
        {
            t.Add(0);
            t.Add(1 + s);
            t.Add(1 + (s + 1) % segments);
        }

        for (int r = 0; r < rings - 1; r++)
        {
            int inn = 1 + r * segments;
            int outt = 1 + (r + 1) * segments;

            for (int s = 0; s < segments; s++)
            {
                int i0 = inn + s;
                int i1 = inn + (s + 1) % segments;
                int o0 = outt + s;
                int o1 = outt + (s + 1) % segments;

                t.AddRange(new[] { i0, o0, i1, i1, o0, o1 });
            }
        }

        tris = t.ToArray();
        return t;
    }

    public override int GetIndex(float x, float y)
    {
        int closest = -1;
        float minDist = float.MaxValue;
        Vector2 p = new Vector2(x, y);

        for (int i = 0; i < vertices.Length; i++)
        {
            float d = Vector2.Distance(vertices[i], p);
            if (d < minDist)
            {
                minDist = d;
                closest = i;
            }
        }

        return closest;
    }

    public override float GetDistance(int from, int to)
    {
        if (from < 0 || from >= vertices.Length || to < 0 || to >= vertices.Length)
            return float.MaxValue;
        return Vector2.Distance(vertices[from], vertices[to]);
    }
}
