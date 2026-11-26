using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ballmovement : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private Vector2 launchForce = new Vector2(175f, 360f);
    [SerializeField] private float targetSpeed = 8.5f;

    private bool isBallLaunched = false;
    private GameManager gameManager;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {
        if (isBallLaunched) return;

        bool launchPressed = false;
        try
        {
            if (Input.GetButtonDown("Launch") || Input.GetKeyDown(KeyCode.Space))
                launchPressed = true;
        }
        catch { }

#if ENABLE_INPUT_SYSTEM
        try
        {
            var kb = Keyboard.current;
            if (kb != null && kb.spaceKey.wasPressedThisFrame)
                launchPressed = true;
        }
        catch { }
#endif

        if (launchPressed)
        {
            isBallLaunched = true;
            transform.parent = null;

            Vector2 dir = launchForce.sqrMagnitude > 0.01f ? launchForce.normalized : new Vector2(0.45f, 1f).normalized;
            rb.linearVelocity = dir * targetSpeed;

            if (gameManager != null)
            {
                gameManager.OnBallLaunched();
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isBallLaunched || rb == null) return;

        Vector2 vel = rb.linearVelocity;
        if (vel.sqrMagnitude > 0.01f)
        {
            // Prevent horizontal infinite bounce loops
            if (Mathf.Abs(vel.y) < 1.8f)
            {
                float signY = (Mathf.Abs(vel.y) < 0.05f) ? 1f : Mathf.Sign(vel.y);
                vel.y = signY * 1.8f;
            }
            rb.linearVelocity = vel.normalized * targetSpeed;
        }
    }

    public void SetTargetSpeed(float speed)
    {
        targetSpeed = speed;
    }
}
