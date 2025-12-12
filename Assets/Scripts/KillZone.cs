using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        BallController ball = other.GetComponent<BallController>();
        if (ball != null)
        {
            if (GameManager.I != null) GameManager.I.LoseLife();
            ball.ResetToPaddle();
        }
    }
}
