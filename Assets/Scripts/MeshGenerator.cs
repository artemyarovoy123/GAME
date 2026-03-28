using System.Collections.Generic;
using LibTessDotNet;
using UnityEngine;
using static UnityEngine.Rendering.HableCurve;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
public class MeshGenerator : MonoBehaviour
{
    public Mesh mesh;

    /*
    private void Start()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;


        int segments = 50;
        Vector2[] v = new Vector2[segments];

        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;

            float x = Mathf.Cos(angle);
            float y = Mathf.Sin(angle);

            v[i] = new Vector2(x, y);
        }


        Tess t = Generate(new List<Vector2[]> { v });


        Color[] c = new Color[t.Vertices.Length];

        for (int i = 0; i < c.Length; i++)
        {
            c[i] = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
        }


        Upload(t, c);
    }
    */

    public ContourVertex[] Vector2ToContourVertex(Vector2[] vertices)
    {
        ContourVertex[] v = new ContourVertex[vertices.Length];

        for (int i = 0; i < v.Length; i++)
        {
            Vector2 ve = vertices[i];

            v[i].Position = new Vec3(ve.x, ve.y, 0);
        }

        return v;
    }

    public Vector3[] ContourVertexToVector3(ContourVertex[] vertices)
    {
        Vector3[] v = new Vector3[vertices.Length];

        for(int i = 0;i < v.Length; i++)
        {
            v[i] = new Vector3(
                vertices[i].Position.X,
                vertices[i].Position.Y, 
                0
                );
        }

        return v;
    }

    public Tess Generate(List<Vector2[]> vertices)
    {
        List<ContourVertex[]> c = new List<ContourVertex[]>();

        for (int i = 0; i < vertices.Count; i++)
        {
            c.Add(Vector2ToContourVertex(vertices[i]));
        }

        Tess tess = new Tess();

        c.ForEach(v =>
        {
            tess.AddContour(v, ContourOrientation.Original);
        });

        tess.Tessellate(WindingRule.EvenOdd, ElementType.Polygons, 3);

        return tess;
    }

    public void Upload(Tess t, Color[]? colors)
    {
        mesh.Clear();

        mesh.vertices = ContourVertexToVector3(t.Vertices);
        mesh.triangles = t.Elements;

        if(colors != null) mesh.colors = colors;

        Recalculate();
    }

    public void Recalculate()
    {
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
