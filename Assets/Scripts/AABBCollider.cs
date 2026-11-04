using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class AABBCollider : MonoBehaviour
{
    [SerializeField] private float colliderWidth;
    [SerializeField] private float colliderLength;
    [SerializeField] private InputActionAsset inputAction;

    public Vector2 Max { get; private set; }
    public Vector2 Min { get; private set; }

    private InputAction moveAction;

    private void OnEnable()
    {
        if (transform.root.CompareTag("Player"))
            inputAction.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        if (transform.root.CompareTag("Player"))
            inputAction.FindActionMap("Player").Disable();
    }

    private void OnValidate()
    {
        if (transform.root.CompareTag("Player"))
        {
            if (inputAction == null)
                Debug.LogError("Player game object lacks assigned input action asset");
            if (GetComponent<Velocity2D>() == null)
                Debug.LogError("Player game object lacks Velocity2D component");
        }
    }

    private void Start()
    {
        if (CollisionManager.Instance != null)
        {
            CollisionManager.Instance.Register(this);
        }
    }

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }

    private void OnDestroy()
    {
        if (CollisionManager.Instance != null)
        {
            CollisionManager.Instance.Unregister(this);
        }
    }


    private void Update()
    {
        var posX = this.transform.position.x + colliderWidth * .5f;
        var posY = this.transform.position.y + colliderLength * .5f;

        var negX = this.transform.position.x - colliderWidth * .5f;
        var negY = this.transform.position.y - colliderLength * .5f;

        Max = new Vector2(posX, posY);
        Min = new Vector2(negX, negY);

        Debug.DrawLine(new Vector3(Min.x, Max.y), new Vector3(Max.x, Max.y), Color.blueViolet);
        Debug.DrawLine(new Vector3(Max.x, Max.y), new Vector3(Max.x, Min.y), Color.blueViolet);
        Debug.DrawLine(new Vector3(Max.x, Min.y), new Vector3(Min.x, Min.y), Color.blueViolet);
        Debug.DrawLine(new Vector3(Min.x, Min.y), new Vector3(Min.x, Max.y), Color.blueViolet);

        // TODO: set velocity based on A (move left), D (move right), and space (jump).
    }

    public void OnCollision(AABBCollider other)
    {
        Debug.Log($"Hit {other.name}");

        // https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/transform/root

        // Game fail logic from player's perspective.
        if (other.transform.root.CompareTag("Fail") && transform.root.CompareTag("Player"))
        {
            GameManager.Instance.FailGame();
            return;
        }

        GetComponent<Velocity2D>().Velocity.y = 0.0f;
    }
}
