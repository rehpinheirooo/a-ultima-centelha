using UnityEngine;

namespace ChronoSpark.Enemies
{
    /// <summary>Torreta fixa que dispara em intervalos regulares numa direção.</summary>
    public class Sentinel : MonoBehaviour
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Vector2 direction = Vector2.left;
        [SerializeField, Min(0.1f)] private float interval = 2f;
        [SerializeField, Min(0f)] private float firstShotDelay = 1f;
        [SerializeField, Min(0f)] private float projectileSpeed = 6f;
        [SerializeField, Min(0f)] private float muzzleDistance = 0.7f;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private float timer;

        private void Awake()
        {
            timer = firstShotDelay;
            if (spriteRenderer != null) spriteRenderer.flipX = direction.x < 0f;
        }

        private void FixedUpdate()
        {
            timer -= Time.fixedDeltaTime;
            if (timer > 0f) return;

            timer += interval;
            Vector2 aim = direction.normalized;
            Projectile shot = Instantiate(projectilePrefab,
                (Vector2)transform.position + aim * muzzleDistance, Quaternion.identity);
            shot.Launch(aim * projectileSpeed);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, (Vector3)direction.normalized * 3f);
        }
    }
}
