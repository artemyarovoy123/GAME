using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CoinMesh), typeof(CoinDeformation))]
public class Coin : MonoBehaviour
{
    private CoinMesh mesh;
    private CoinDeformation def;

    [SerializeField] private bool isDragging = false;
    private Vector3 dragOffset;

    [SerializeField] private Hammer hammer;

    void Start()
    {
        mesh = GetComponent<CoinMesh>();
        def = GetComponent<CoinDeformation>();
    }

    void Update()
    {
        if (!hammer.isVisible) return;

        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector3 wp = Camera.main.ScreenToWorldPoint(mouse.position.ReadValue());
        wp.z = transform.position.z;

        Vector2 local = (Vector2)transform.InverseTransformPoint(wp);

        if (mouse.leftButton.wasPressedThisFrame && local.magnitude <= mesh.Radius)
        {
            isDragging = true;
            dragOffset = transform.position - wp;
        }

        if (mouse.leftButton.isPressed && isDragging)
        {
            transform.position = wp + dragOffset;
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }
    }
}
