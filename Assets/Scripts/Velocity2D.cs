using UnityEngine;

public class Velocity2D : MonoBehaviour
{
    public Vector2 Acceleration = new Vector2(0.0f, 0.0f);
    public Vector2 Velocity = new Vector2(0.0f, 0.0f);

    private void FixedUpdate()
    {
        transform.position += Time.fixedDeltaTime * new Vector3(Velocity.x, Velocity.y, 0f);
        Velocity += Time.fixedDeltaTime * Acceleration;
    }
}
