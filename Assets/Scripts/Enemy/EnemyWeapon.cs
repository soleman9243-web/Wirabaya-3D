using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{
    [Header("Combat Tuning")]
    [Tooltip("Damage per ayunan/serangan musuh ke player (dibuat ringan agar tidak terlalu sakit).")]
    public float damage = 6f;
    [Tooltip("Jeda minimal antar hit dari musuh yang sama (detik).")]
    public float hitCooldown = 0.85f;

    private float lastHitTime = -10f;
    private EnemyAI ownerAI;

    private void Awake()
    {
        ownerAI = GetComponentInParent<EnemyAI>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!enabled) return;
        if (Time.time - lastHitTime < hitCooldown) return;
        if (ownerAI != null && (ownerAI.isDead || ownerAI.isBeingTakenDown)) return;

        if (other.CompareTag("Player"))
        {
            var parry = other.GetComponent<PlayerParry>();
            if (parry != null && parry.isParrying) return;

            PlayerStatus health = other.GetComponent<PlayerStatus>();
            if (health != null)
            {
                lastHitTime = Time.time;
                health.TakeDamage(damage);
            }
        }
    }
}
