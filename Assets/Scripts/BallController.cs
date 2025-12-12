using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    public float launchSpeed = 8f;
    public Transform paddle; // assign in Inspector
    public Vector2 paddleOffset = new Vector2(0f, 0.6f);

    private Rigidbody2D rb;
    private bool launched;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        ResetToPaddle();
    }

    private void Update()
    {
        if (GameManager.I != null && GameManager.I.IsGameOver()) return;

        if (!launched)
        {
            if (paddle != null)
            {
                transform.position = (Vector2)paddle.position + paddleOffset;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                Launch();
            }
        }
    }

    public void ResetToPaddle()
    {
        launched = false;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (paddle != null)
            transform.position = (Vector2)paddle.position + paddleOffset;
    }

    private void Launch()
    {
        launched = true;
        // Slight random x so it doesn’t go straight up every time
        Vector2 dir = new Vector2(Random.Range(-0.4f, 0.4f), 1f).normalized;
        rb.linearVelocity = dir * launchSpeed;
    }

    // Power-up support
    public void MultiplySpeed(float multiplier)
    {
        rb.linearVelocity *= multiplier;
    }
}
