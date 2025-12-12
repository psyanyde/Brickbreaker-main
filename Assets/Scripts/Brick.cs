using UnityEngine;

public class Brick : MonoBehaviour
{
    [Header("Brick Settings")]
    public int maxHealth = 1;
    public int scoreValue = 10;

    [Header("Power-Up Drop")]
    [Range(0f, 1f)]
    public float dropChance = 0.25f;

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only react to the ball
        if (collision.gameObject.GetComponent<BallController>() == null)
            return;

        TakeHit();
    }

    private void TakeHit()
    {
        currentHealth--;

        if (currentHealth <= 0)
        {
            // Add score
            if (GameManager.I != null)
                GameManager.I.AddScore(scoreValue);

            // Random power-up drop
            if (Random.value <= dropChance && LevelManager.I != null)
                LevelManager.I.SpawnRandomPowerUp(transform.position);

            // Notify level manager
            if (LevelManager.I != null)
                LevelManager.I.NotifyBrickDestroyed();

            Destroy(gameObject);
        }
    }
}
