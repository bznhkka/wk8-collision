using System.Collections.Generic;
using UnityEngine;

// Runs after Velocity2D (default order 0) inside every physics step: first everything moves,
// then overlaps are detected and resolved, so objects are never rendered inside obstacles.
[DefaultExecutionOrder(100)]
public class CollisionManager : MonoBehaviour
{
    public static CollisionManager Instance => instance;
    private static CollisionManager instance;

    private List<AABBCollider> colliders = new();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }

    public void Register(AABBCollider collider)
    {
        if (colliders.Contains(collider)) return;
        colliders.Add(collider);
    }

    public void Unregister(AABBCollider collider)
    {
        if (!colliders.Contains(collider)) return;
        colliders.Remove(collider);
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < colliders.Count; i++)
            colliders[i].BeginCollisionStep();

        // j starts at i + 1 so every pair is tested exactly once per step
        // (testing both (A,B) and (B,A) would resolve the same hit twice).
        for (int i = 0; i < colliders.Count; i++)
        {
            var colliderA = colliders[i];
            for (int j = i + 1; j < colliders.Count; j++)
            {
                var colliderB = colliders[j];
                if (Overlaps(colliderA, colliderB))
                {
                    colliderA.OnCollision(colliderB);
                    colliderB.OnCollision(colliderA);
                }
            }
        }
    }

    bool Overlaps(AABBCollider a, AABBCollider b)
    {
        return a.Min.x <= b.Max.x && b.Min.x <= a.Max.x &&
               a.Min.y <= b.Max.y && b.Min.y <= a.Max.y;
    }

}
