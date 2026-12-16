using ChronoSpark.Core;
using ChronoSpark.Player;
using UnityEngine;

namespace ChronoSpark.Interactables
{
    [RequireComponent(typeof(Collider2D))]
    public class Collectible : MonoBehaviour
    {
        [SerializeField] private CollectibleType type;
        [SerializeField] private ParticleSystem burstPrefab;

        private bool collected;

        public CollectibleType Type => type;

        private void OnTriggerEnter2D(Collider2D other) => TryCollect(other);

        // Stay: uma célula ignorada com vida cheia é coletada se o dano vier em cima dela.
        private void OnTriggerStay2D(Collider2D other) => TryCollect(other);

        private void TryCollect(Collider2D other)
        {
            if (collected || !other.TryGetComponent(out PlayerLife player) || player.Health.IsDead) return;
            if (type == CollectibleType.RepairCell && !player.Health.TryHeal(1)) return;

            collected = true;
            if (burstPrefab != null) Instantiate(burstPrefab, transform.position, Quaternion.identity);
            GameEvents.ItemCollected(type);
            Destroy(gameObject);
        }
    }
}
