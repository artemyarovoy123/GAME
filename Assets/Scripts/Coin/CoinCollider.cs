using UnityEngine;

[RequireComponent(typeof(CoinMesh), typeof(PolygonCollider2D))]
public class CoinCollider : MonoBehaviour
{
    private CoinMesh coinMesh;
    private PolygonCollider2D polyCollider;

    void Start()
    {
        coinMesh = GetComponent<CoinMesh>();
        polyCollider = GetComponent<PolygonCollider2D>();

        polyCollider.pathCount = 1;

        UpdateCollider();
    }

    public void UpdateCollider()
    {
        int segments = coinMesh.Segments;
        int rings = coinMesh.Rings;

        Vector2[] outerRing = new Vector2[segments];
        int startIndex = 1 + (rings - 1) * segments;
        for (int i = 0; i < segments; i++)
            outerRing[i] = coinMesh.vertices[startIndex + i];

        polyCollider.SetPath(0, outerRing);
    }
}