using System.Collections.Generic;
using UnityEngine;

public class RectMesh : MeshGenerator
{
    [Header("Size")]
    public int width = 5;
    public int height = 5;

    [Header("Density (triangles per unit)")]
    public float density = 5f;

    int xSegments;
    int ySegments;

    public override Vector2[] GenerateVertices()
    {
        xSegments = Mathf.Max(1, Mathf.RoundToInt(width * density));
        ySegments = Mathf.Max(1, Mathf.RoundToInt(height * density));

        vertices = new Vector2[(xSegments + 1) * (ySegments + 1)];

        int i = 0;

        for (int y = 0; y <= ySegments; y++)
        {
            for (int x = 0; x <= xSegments; x++)
            {
                float xPos = (float)x / xSegments * width;
                float yPos = (float)y / ySegments * height;

                vertices[i++] = new Vector2(xPos, yPos);
            }
        }

        return vertices;
    }

    public override List<int> GenerateTriangles()
    {
        List<int> triangles = new List<int>(xSegments * ySegments * 6);

        for (int y = 0; y < ySegments; y++)
        {
            for (int x = 0; x < xSegments; x++)
            {
                int a = GetIndex(x, y);
                int b = GetIndex(x + 1, y);
                int c = GetIndex(x, y + 1);
                int d = GetIndex(x + 1, y + 1);

                triangles.Add(a);
                triangles.Add(c);
                triangles.Add(b);

                triangles.Add(b);
                triangles.Add(c);
                triangles.Add(d);
            }
        }

        return triangles;
    }

    public override int GetIndex(float x, float y)
    {
        return (int)(y * (xSegments + 1) + x);
    }

    public override float GetDistance(int from, int to)
    {
        return Vector2.Distance(vertices[from], vertices[to]);
    }

    private void Start()
    {
        GenerateVertices();
        Upload();
    }
}
