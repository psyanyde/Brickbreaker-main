using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager I;

    [Header("Brick Prefabs")]
    public GameObject basicBrickPrefab;
    public GameObject toughBrickPrefab;
    public GameObject armoredBrickPrefab;

    [Header("Power-up Prefabs")]
    public GameObject expandPowerUpPrefab;
    public GameObject slowPowerUpPrefab;
    public GameObject extraLifePowerUpPrefab;

    [Header("Parents")]
    public Transform bricksParent;
    public Transform powerUpsParent;

    [Header("Levels")]
    public Transform Level_1;
    public Transform Level_2;

    private int bricksRemaining;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }

    private void Start()
    {
        SpawnRandomLevel();
    }

    private void SpawnRandomLevel()
    {
        ClearChildren(bricksParent);
        ClearChildren(powerUpsParent);

        Transform chosenLevel = (Random.value < 0.5f) ? Level_1 : Level_2;

        if (chosenLevel == null)
        {
            Debug.LogError("Level_1 or Level_2 not assigned in LevelManager.");
            return;
        }

        bricksRemaining = 0;

        for (int i = 0; i < chosenLevel.childCount; i++)
        {
            Transform slot = chosenLevel.GetChild(i);

            GameObject brickPrefab = PickRandomBrickPrefab();
            Instantiate(brickPrefab, slot.position, Quaternion.identity, bricksParent);

            bricksRemaining++;
        }
    }

    private GameObject PickRandomBrickPrefab()
    {
        int r = Random.Range(0, 3);
        if (r == 0) return basicBrickPrefab;
        if (r == 1) return toughBrickPrefab;
        return armoredBrickPrefab;
    }

    public void SpawnRandomPowerUp(Vector2 position)
    {
        GameObject prefab = PickRandomPowerUpPrefab();
        if (prefab != null)
        {
            Instantiate(prefab, position, Quaternion.identity, powerUpsParent);
        }
    }

    private GameObject PickRandomPowerUpPrefab()
    {
        int r = Random.Range(0, 3);
        if (r == 0) return expandPowerUpPrefab;
        if (r == 1) return slowPowerUpPrefab;
        return extraLifePowerUpPrefab;
    }

    public void NotifyBrickDestroyed()
    {
        bricksRemaining--;

        if (bricksRemaining <= 0)
        {
            // Reload scene for a new random level
            SceneManager.LoadScene("Game");
        }
    }

    private void ClearChildren(Transform parent)
    {
        if (parent == null) return;

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }
}
