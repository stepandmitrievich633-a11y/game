using UnityEngine;

/// <summary>
/// Летящий снаряд — движется к цели (homing), при попадании наносит урон.
/// </summary>
public class ProjectileBase : MonoBehaviour
{
    [Header("Settings")]
    public float speed    = 12f;
    public float lifetime = 4f;

    [HideInInspector] public EnemyBase target;
    [HideInInspector] public int       damage;

    [Header("Effects")]
    public GameObject hitEffectPrefab;

    private void Start() => Destroy(gameObject, lifetime);

    private void Update()
    {
        if (target == null) { Destroy(gameObject); return; }

        Vector3 dir = (target.transform.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;
        if (dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);

        if (Vector3.Distance(transform.position, target.transform.position) < 0.3f)
            Hit();
    }

    protected virtual void Hit()
    {
        target?.TakeDamage(damage);

        if (hitEffectPrefab != null)
        {
            var fx = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 1.5f);
        }

        Destroy(gameObject);
    }
}
