using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
[DefaultExecutionOrder(-1)] 
public abstract class MeshGenerator : MonoBehaviour
{
    [HideInInspector]
    public Vector2[] vertices;
    [HideInInspector]
    public Color[] colors;

    public Mesh mesh;

    protected virtual void Awake()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
    }

    abstract public Vector2[] GenerateVertices();
    abstract public List<int> GenerateTriangles();

    abstract public int GetIndex(float x, float y);
    abstract public float GetDistance(int from, int to);

    public void Upload()
    {
        mesh.Clear();

        mesh.vertices = Vector2To3(vertices);
        mesh.triangles = GenerateTriangles().ToArray();
        if(colors.Length>0) mesh.colors = colors;

        Recalculate();
    }

    public void Recalculate()
    {
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    public Vector3[] Vector2To3(Vector2[] v)
    {
        Vector3[] ve = new Vector3[v.Length];

        for (int i = 0; i < v.Length; i++)
        {
            ve[i] = new Vector3(
                v[i].x,
                v[i].y,
                0
                );
        }

        return ve;
    }
}
