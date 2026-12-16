using ChronoSpark.Player;
using UnityEngine;

namespace ChronoSpark.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float lifetime = 4f;
        [SerializeField, Min(1)] private int damage = 1;
        [SerializeField] private LayerMask blockingLayers;

        public void Launch(Vector2 velocity)
        {
            var body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true; // Para detectar o Tilemap, que é estático.
            body.linearVelocity = velocity;
            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerLife player))
            {
                player.TakeDamage(damage, transform.position);
                Destroy(gameObject);
            }
            else if (!other.isTrigger && (blockingLayers & (1 << other.gameObject.layer)) != 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
