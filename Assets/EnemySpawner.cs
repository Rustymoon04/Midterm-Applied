using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject regularEnemyPrefab;
    public GameObject runnerEnemyPrefab;
    public GameObject tankEnemyPrefab;

    [Header("Waypoints in order")]
    public Transform startPoint;
    public Transform midPoint1;
    public Transform midPoint2;
    public Transform endPoint;

    [Header("Spawn Settings")]
    public float spawnInterval = 2f;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnRandomEnemy();
            timer = 0f;
        }
    }

    void SpawnRandomEnemy()
    {
        int randomIndex = Random.Range(0, 3);
        GameObject chosenPrefab = null;

        switch (randomIndex)
        {
            case 0:
                chosenPrefab = regularEnemyPrefab;
                break;
            case 1:
                chosenPrefab = runnerEnemyPrefab;
                break;
            case 2:
                chosenPrefab = tankEnemyPrefab;
                break;
        }

        GameObject enemyObj = Instantiate(chosenPrefab, startPoint.position, Quaternion.identity);
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.pathPoints = new Transform[] { startPoint, midPoint1, midPoint2, endPoint };
    }

    void OnDrawGizmos()
    {
        if (startPoint == null || midPoint1 == null || midPoint2 == null || endPoint == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(startPoint.position, midPoint1.position);
        Gizmos.DrawLine(midPoint1.position, midPoint2.position);
        Gizmos.DrawLine(midPoint2.position, endPoint.position);
    }
}
