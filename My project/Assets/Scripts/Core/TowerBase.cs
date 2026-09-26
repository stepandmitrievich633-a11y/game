using UnityEngine;
using System.Collections.Generic;

public enum TowerType { Arrow, Cannon, Ice, Lightning }

[System.Serializable]
public class TowerData
{
    public TowerType type;
    public string    displayName;
    public int       cost;
    public int       upgradeCost;
    public float     range         = 8f;
    public float     fireRate      = 1f;     // выстрелов/сек
    public int       damage        = 10;
    public Color     towerColor    = Color.gray;
    public string    description;
}

/// <summary>
/// Базовая башня: ищет врагов в радиусе, стреляет.
/// Наследуй для специальных башен.
/// </summary>
public class TowerBase : MonoBehaviour
{
    [Header("Tower Config")]
    public TowerData data;
    public int       level = 1;

    [Header("References")]
    public Transform turretHead;          // часть башни которая поворачивается
    public Transform firePoint;           // точка выстрела
    public GameObject projectilePrefab;   // снаряд

    [Header("Range Indicator")]
    public TowerRangeIndicator rangeIndicator;

    private float      fireCooldown;
    private EnemyBase  currentTarget;
    private bool       isPlaced = false;

    private void Update()
    {
        if (!isPlaced) return;
        FindTarget();
        RotateToTarget();
        TryFire();
    }

    public void Place()
    {
        isPlaced = true;
        rangeIndicator?.HideRange();
    }

    public bool TryUpgrade()
    {
        if (!GoldManager.Instance.CanAfford(data.upgradeCost)) return false;
        GoldManager.Instance.SpendGold(data.upgradeCost);
        level++;
        data.damage   = Mathf.RoundToInt(data.damage   * 1.4f);
        data.range    = data.range    * 1.1f;
        data.fireRate = data.fireRate * 1.2f;
        data.upgradeCost = Mathf.RoundToInt(data.upgradeCost * 1.5f);
        return true;
    }

    private void FindTarget()
    {
        // Если текущая цель ещё в радиусе — оставляем
        if (currentTarget != null
            && Vector3.Distance(transform.position, currentTarget.transform.position) <= data.range)
            return;

        // Ищем ближайшего к базе врага (наименьшее расстояние до конца пути)
        EnemyBase best   = null;
        float     bestDist = float.MaxValue;

        var enemies = FindObjectsOfType<EnemyBase>();
        foreach (var e in enemies)
        {
            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist > data.range) continue;
            float pathDist = e.DistanceToEnd();
            if (pathDist < bestDist) { bestDist = pathDist; best = e; }
        }
        currentTarget = best;
    }

    private void RotateToTarget()
    {
        if (currentTarget == null || turretHead == null) return;
        Vector3 dir = (currentTarget.transform.position - turretHead.position).normalized;
        if (dir == Vector3.zero) return;
        turretHead.rotation = Quaternion.Slerp(
            turretHead.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 8f);
    }

    private void TryFire()
    {
        fireCooldown -= Time.deltaTime;
        if (fireCooldown > 0f || currentTarget == null) return;
        Fire();
        fireCooldown = 1f / data.fireRate;
    }

    protected virtual void Fire()
    {
        if (projectilePrefab == null || firePoint == null) return;
        var go   = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        var proj = go.GetComponent<ProjectileBase>();
        if (proj != null)
        {
            proj.target = currentTarget;
            proj.damage = data.damage;
        }
    }

    public void ShowRange()  => rangeIndicator?.ShowRange(data.range);
    public void HideRange()  => rangeIndicator?.HideRange();

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, data?.range ?? 8f);
    }
}
