using ChronoSpark.Player;
using UnityEngine;

namespace ChronoSpark.Interactables
{
    public enum HazardMode
    {
        /// <summary>Espinhos: dano com knockback.</summary>
        Damage,
        /// <summary>Ácido ou fosso: dano e volta ao checkpoint.</summary>
        DamageAndRespawn
    }

    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        [SerializeField] private HazardMode mode;
        [SerializeField, Min(1)] private int damage = 1;

        private void OnTriggerEnter2D(Collider2D other) => Affect(other);

        // Stay: ficar em cima dos espinhos volta a ferir quando a invulnerabilidade acaba.
        private void OnTriggerStay2D(Collider2D other)
        {
            if (mode == HazardMode.Damage) Affect(other);
        }

        private void Affect(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerLife player)) return;

            if (mode == HazardMode.Damage) player.TakeDamage(damage, transform.position);
            else player.FallIntoPit(damage);
        }
    }
}
