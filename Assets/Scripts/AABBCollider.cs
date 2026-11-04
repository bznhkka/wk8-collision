using UnityEngine;
using UnityEngine.InputSystem;

public class AABBCollider : MonoBehaviour
{
    [SerializeField] private float colliderWidth;
    [SerializeField] private float colliderLength;
    [SerializeField] private InputActionAsset inputAction;

    [Header("Player movement (only used when the root is tagged Player)")]
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float jumpSpeed = 10.0f;

    // Bounds are derived from the transform on demand, so they are always current -- even right
    // after Velocity2D moved us or after we were pushed out of an obstacle in the same physics step.
    public Vector2 Max => (Vector2)transform.position + new Vector2(colliderWidth, colliderLength) * 0.5f;
    public Vector2 Min => (Vector2)transform.position - new Vector2(colliderWidth, colliderLength) * 0.5f;

    // True if, during the latest physics step, we were resting on top of another collider.
    public bool IsGrounded { get; private set; }

    // When pushing out of a collider we deliberately leave this tiny overlap behind. The contact
    // then stays "alive" every physics step, so IsGrounded doesn't flicker from float rounding.
    private const float Skin = 0.001f;

    private InputAction moveAction;
    private InputAction jumpAction;
    private Velocity2D velocity;   // null on static colliders (obstacles, fail areas)
    private bool isPlayer;

    private void OnEnable()
    {
        if (isPlayer && inputAction != null)
            inputAction.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        if (isPlayer && inputAction != null)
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

    private void Awake()
    {
        isPlayer = transform.root.CompareTag("Player");
        velocity = GetComponent<Velocity2D>();

        // Only the player reads input. (Looking this up on every collider would break obstacles.)
        if (isPlayer)
        {
            var actions = inputAction != null ? inputAction : InputSystem.actions;
            moveAction = actions.FindAction("Move", true);
            jumpAction = actions.FindAction("Jump", true);
        }
    }

    private void Start()
    {
        if (CollisionManager.Instance != null)
        {
            CollisionManager.Instance.Register(this);
        }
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
        Debug.DrawLine(new Vector3(Min.x, Max.y), new Vector3(Max.x, Max.y), Color.blueViolet);
        Debug.DrawLine(new Vector3(Max.x, Max.y), new Vector3(Max.x, Min.y), Color.blueViolet);
        Debug.DrawLine(new Vector3(Max.x, Min.y), new Vector3(Min.x, Min.y), Color.blueViolet);
        Debug.DrawLine(new Vector3(Min.x, Min.y), new Vector3(Min.x, Max.y), Color.blueViolet);

        if (!isPlayer || velocity == null) return;

        // A / D (also arrow keys and gamepad stick) -> Move.x. Setting the velocity directly
        // gives instant, snappy platformer control.
        velocity.Velocity.x = moveAction.ReadValue<Vector2>().x * moveSpeed;

        // Single jump: only possible while standing on something. Clearing IsGrounded right away
        // means a second press in mid-air (or in another Update before the next physics step) is ignored.
        if (IsGrounded && jumpAction.WasPressedThisFrame())
        {
            velocity.Velocity.y = jumpSpeed;
            IsGrounded = false;
        }
    }

    // Called by CollisionManager at the start of every physics step, before collisions are tested.
    public void BeginCollisionStep()
    {
        IsGrounded = false;
    }

    public void OnCollision(AABBCollider other)
    {
        // https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/transform/root

        // Game fail logic from player's perspective.
        if (isPlayer && other.transform.CompareTag("Fail"))
        {
            GameManager.Instance.FailGame();
            return;
        }

        // Static colliders never move, so there is nothing for them to resolve.
        if (velocity == null) return;

        // How deeply the two boxes overlap on each axis.
        float overlapX = Mathf.Min(Max.x, other.Max.x) - Mathf.Max(Min.x, other.Min.x);
        float overlapY = Mathf.Min(Max.y, other.Max.y) - Mathf.Max(Min.y, other.Min.y);

        Vector2 center = (Min + Max) * 0.5f;
        Vector2 otherCenter = (other.Min + other.Max) * 0.5f;

        // Resolve along the axis of least penetration: that is the side we actually came in from.
        if (overlapX < overlapY)
        {
            // Side hit (wall / obstacle to our left or right).
            float dir = Mathf.Sign(center.x - otherCenter.x);   // +1: obstacle is on our left, -1: on our right
            transform.position += new Vector3(dir * Mathf.Max(overlapX - Skin, 0.0f), 0.0f, 0.0f);

            // Stop only if we were moving into the obstacle.
            if (velocity.Velocity.x * dir < 0.0f)
                velocity.Velocity.x = 0.0f;
        }
        else
        {
            // Floor / ceiling hit.
            float dir = Mathf.Sign(center.y - otherCenter.y);   // +1: we are on top, -1: we hit our head
            transform.position += new Vector3(0.0f, dir * Mathf.Max(overlapY - Skin, 0.0f), 0.0f);

            if (dir > 0.0f)
                IsGrounded = true;

            // Landing kills downward speed, bonking a ceiling kills upward speed. Moving away
            // from the surface (e.g. the first step of a jump) is left alone.
            if (velocity.Velocity.y * dir < 0.0f)
                velocity.Velocity.y = 0.0f;
        }
    }
}
