using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(MeshGenerator))]
[DefaultExecutionOrder(0)]
public abstract class MeshDeformation : MonoBehaviour
{
    private MeshGenerator mesh;

    [Range(0.0f, 1f)] public float force = 0.1f;
    public float radius = 2f;
    public float step = 0.5f;

    [SerializeField]
    public List<Vector2> directions = new List<Vector2>();

    private void Start()
    {
        mesh = GetComponent<MeshGenerator>();
    }

    abstract public void Hit(Vector2 center);
}