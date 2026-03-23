using UnityEngine;
using UnityEngine.InputSystem;

using System.Collections.Generic;

[DefaultExecutionOrder(-1)]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CoinMesh : MonoBehaviour
{
    [SerializeField] private int rings = 6;
    [SerializeField] private int segments = 24;
    [SerializeField] private float radius = 1f;

    public int Rings { get { return rings; } set { } }
    public int Segments { get { return segments; } set { } }
    public float Radius { get { return radius; } set { } }

    public Vector2[] vertices { get; private set; }

    private int[] tris;
    private Mesh mesh;

    private Color[] colors;

    void Start()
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

        var t = new List<int>();
        for (int s = 0; s < segments; s++)
        {
            t.Add(0);
            t.Add(1 + s);
            t.Add(1 + (s + 1) % segments);
        }
        for (int r = 0; r < rings - 1; r++)
        {
            int inn = 1 + r * segments, outt = 1 + (r + 1) * segments;
            for (int s = 0; s < segments; s++)
            {
                int i0 = inn + s, i1 = inn + (s + 1) % segments;
                int o0 = outt + s, o1 = outt + (s + 1) % segments;
                t.AddRange(new[] { i0, o0, i1, i1, o0, o1 });
            }
        }
        tris = t.ToArray();

        mesh = new Mesh { name = "Coin" };

        colors = new Color[vertices.Length];

        GetComponent<MeshFilter>().mesh = mesh;
        Upload();
    }

    public void Upload()
    {
        var verts = new Vector3[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
            verts[i] = new Vector3(vertices[i].x, vertices[i].y, 0f);

        mesh.Clear();
        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.colors = colors;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    public void MoveVertice(int i, Vector2 v)
    {
        Vector2 ve = vertices[i];
        vertices[i] = new Vector2((ve.x + v.x), (ve. y+ v.y));
    }

    public void MoveVertice(int i, float x, float y)
    {
        vertices[i].x = x;
        vertices[i].y = y;
    }

    public void ChangeColor(int i, Color color)
    {
        colors[i] = color;
    }
}
