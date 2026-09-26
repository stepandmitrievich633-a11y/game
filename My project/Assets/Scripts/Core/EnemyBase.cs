using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Враг — движется по пути (waypoints), имеет HP, при смерти даёт золото.
/// </summary>
public class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    public int   maxHP      = 30;
    public float moveSpeed  = 2f;
    public int   goldReward = 15;
    public int   baseDamage = 1;    // урон базе при достижении

    [Header("Waypoints")]
    public List<Transform> waypoints = new List<Transform>();

    [Header("Effects")]
    public GameObject deathParticlePrefab;
    public GameObject hitParticlePrefab;

    private int   currentHP;
    private int   waypointIndex = 0;
    private bool  isDead        = false;

    // ── Health bar (простой UI над врагом) ──────────────────────────────────
    public HealthBar healthBar;

    public void Init()
    {
        currentHP = maxHP;

        // Берём вейпоинты из PathManager
        if (PathManager.Instance != null)
            waypoints = PathManager.Instance.waypoints;

        healthBar?.SetMaxHP(maxHP);
    }

    private void Update()
    {
        if (isDead) return;
        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        if (waypoints == null || waypointIndex >= waypoints.Count) return;

        Transform target = waypoints[waypointIndex];
        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        // Поворот в сторону движения
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 10f);

        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            waypointIndex++;
            if (waypointIndex >= waypoints.Count)
                ReachBase();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHP -= damage;
        healthBar?.SetHP(currentHP);

        if (hitParticlePrefab != null)
        {
            var fx = Instantiate(hitParticlePrefab, transform.position, Quaternion.identity);
            Destroy(fx, 1f);
        }

        if (currentHP <= 0) Die();
    }

    private void Die()
    {
        isDead = true;
        GoldManager.Instance?.AddGold(goldReward);
        WaveManager.Instance?.OnEnemyRemoved();

        if (deathParticlePrefab != null)
        {
            var fx = Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        Destroy(gameObject);
    }

    private void ReachBase()
    {
        isDead = true;
        GameManager.Instance?.DamageBase(baseDamage);
        WaveManager.Instance?.OnEnemyRemoved();
        Destroy(gameObject);
    }

    /// <summary>Расстояние до конца пути — для приоритизации башен.</summary>
    public float DistanceToEnd()
    {
        if (waypoints == null || waypointIndex >= waypoints.Count) return 0f;
        float dist = Vector3.Distance(transform.position, waypoints[waypointIndex].position);
        for (int i = waypointIndex; i < waypoints.Count - 1; i++)
            dist += Vector3.Distance(waypoints[i].position, waypoints[i + 1].position);
        return dist;
    }
}
