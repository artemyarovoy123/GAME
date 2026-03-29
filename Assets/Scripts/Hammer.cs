using UnityEngine;

[DefaultExecutionOrder(-1)]
public class Hammer : MonoBehaviour
{
    public bool isVisible = true;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnMouseDown()
    {
        isVisible = !isVisible;

        sr.enabled = isVisible;
    }
}
