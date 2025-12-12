using System.Collections;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float fallSpeed = 2.5f;

    [Header("Effects")]
    public float expandWidth = 1.7f;     // paddle scale x
    public float expandDuration = 8f;
    public float slowMultiplier = 0.75f;
    public float slowDuration = 6f;

    private void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PaddleController paddle = other.GetComponent<PaddleController>();
        if (paddle == null) return;

        Apply(paddle);
        Destroy(gameObject);
    }

    private void Apply(PaddleController paddle)
    {
        BallController ball = FindFirstObjectByType<BallController>();

        switch (type)
        {
            case PowerUpType.ExpandPaddle:
                StartCoroutine(ExpandRoutine(paddle));
                break;

            case PowerUpType.SlowBall:
                if (ball != null) StartCoroutine(SlowRoutine(ball));
                break;

            case PowerUpType.ExtraLife:
                if (GameManager.I != null) GameManager.I.AddLife(1);
                break;
        }
    }

    private IEnumerator ExpandRoutine(PaddleController paddle)
    {
        float original = paddle.GetWidth();
        paddle.SetWidth(expandWidth);
        yield return new WaitForSeconds(expandDuration);
        paddle.SetWidth(original);
    }

    private IEnumerator SlowRoutine(BallController ball)
    {
        ball.MultiplySpeed(slowMultiplier);
        yield return new WaitForSeconds(slowDuration);
        ball.MultiplySpeed(1f / slowMultiplier);
    }
}
