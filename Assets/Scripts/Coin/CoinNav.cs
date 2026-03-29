using UnityEngine;

[RequireComponent (typeof(CoinDeformation))]
public class CoinNav : MonoBehaviour
{
    CoinDeformation def;
    CoinMesh mesh;
    public GameObject nav;

    private void Start()
    {
        def = GetComponent<CoinDeformation> ();
        mesh = GetComponent<CoinMesh> ();

        nav.SetActive (false);
    }

    float Average()
    {
        float count = 0;

        foreach (var d in def.Depth)
        {
            count += d;
        }

        count /= def.Depth.Length;

        return count;
    }

    public void Move()
    {
        float avg = Average();

        if (avg == 1f)
        {
            nav.SetActive(false);
        }
        else
        {
            nav.SetActive(true);

            float h = 0f;
            int idx = -1;

            for (int i = 0; i < def.Depth.Length; i++)
            {
                if (h < def.Depth[i])
                {
                    h = def.Depth[i];
                    idx = i;
                }
            }

            if (idx != -1)
            {
                Vector2 v = mesh.vertices[idx];

                Vector3 worldPos = transform.TransformPoint(new Vector3(v.x, v.y, nav.transform.position.z));

                nav.transform.position = worldPos;
            }
        }
    }

    private void Update()
    {
        Move();
    }
}
