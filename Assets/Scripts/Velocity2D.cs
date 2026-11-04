using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.InputSystem;

public class Velocity2D : MonoBehaviour
{
    public Vector2 Acceleration = new Vector2(0.0f, 0.0f);
    public Vector2 Velocity = new Vector2(0.0f, 0.0f);

    private void FixedUpdate()
    {
        transform.position += Time.deltaTime * new Vector3(Velocity.x, Velocity.y, 0f);
        Velocity += Time.deltaTime * Acceleration;
    }
}
