using System.Collections.Generic;

using UnityEngine;

[RequireComponent (typeof(CoinMesh))]
public class CoinDeformation : MonoBehaviour
{
    private CoinMesh mesh;

    public readonly Dictionary<Vector2, float> depth = new Dictionary<Vector2, float>();

    void Start()
    {
        mesh = GetComponent<CoinMesh>();

        Init();
    }

    private void Init()
    {
        // initializing depth dict
        for (int i = 0; i < mesh.vertices.Length; i++) depth.Add(mesh.vertices[i], 1f);

        UpdateColors();
    }

    public void UpdateColors()
    {
        for (int i = 0; i < depth.Count; i++)
        {
            Vector2 v = mesh.vertices[i];

            mesh.ChangeColor(i, Color.Lerp(
                new Color(0.3f, 0.15f, 0f, 0f), // depth = 0
                new Color(1f, 0.84f, 0f), // depth = 1
                depth[v]
                ));

            mesh.Upload();
        }
    }

    public void Hit(Vector2 pos)
    {
        // todo
    }
}
