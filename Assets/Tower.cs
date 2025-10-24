using UnityEngine;

public class Tower : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float fireRate = 1f;
    public float range = 5f;
    public int damage = 1; // added damage
    private float fireTimer;
    private Enemy currentTarget;

    void Update()
    {
        fireTimer += Time.deltaTime;

        if (currentTarget == null || Vector2.Distance(transform.position, currentTarget.transform.position) > range)
        {
            currentTarget = FindClosestEnemy();
        }

        if (currentTarget != null && fireTimer >= 1f / fireRate)
        {
            FireProjectile(currentTarget);
            fireTimer = 0f;
        }
    }

    Enemy FindClosestEnemy()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        Enemy nearest = null;
        float shortestDistance = Mathf.Infinity;

        foreach (Enemy e in enemies)
        {
            float distance = Vector2.Distance(transform.position, e.transform.position);
            if (distance < shortestDistance && distance <= range)
            {
                shortestDistance = distance;
                nearest = e;
            }
        }

        return nearest;
    }

    void FireProjectile(Enemy target)
    {
        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Projectile p = proj.GetComponent<Projectile>();
        p.SetTarget(target);
        p.damage = damage; // assign tower’s damage to projectile
    }
}
