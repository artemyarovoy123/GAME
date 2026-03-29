using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CoinMesh), typeof(CoinDeformation))]
[DefaultExecutionOrder(0)]
public class Coin : MonoBehaviour
{
    private CoinMesh mesh;
    private CoinDeformation def;

    [SerializeField] private bool isDragging = false;
    private Vector3 dragOffset;


    public TMP_Text output;

    void Start()
    {
        mesh = GetComponent<CoinMesh>();
        def = GetComponent<CoinDeformation>();
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector3 wp = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
        wp.z = transform.position.z;

        Vector2 local = (Vector2)transform.InverseTransformPoint(wp);

        if (mouse.rightButton.wasPressedThisFrame && local.magnitude <= mesh.Radius)
        {
            isDragging = true;
            dragOffset = transform.position - wp;
        }

        if (mouse.rightButton.isPressed && isDragging)
        {
            transform.position = wp + dragOffset;
        }

        if (mouse.rightButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if(mouse.leftButton.wasPressedThisFrame)
        {
            Depth();
        }
    }

    public void Depth()
    {
        float count = 0;

        if (def == null) return; 

        foreach (float d in def.Depth)
        {
            count += d;
        }

        count = count / def.Depth.Length;

        if(output!=null) output.text = $"Average depth: {count.ToString()}";
    }
}
