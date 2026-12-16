using ChronoSpark.Core;
using ChronoSpark.Player;
using UnityEngine;

namespace ChronoSpark.Interactables
{
    /// <summary>Terminal de salvamento. O pivô deve ficar no nível do chão.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer indicator;
        [SerializeField] private Color inactiveColor = new Color(0.55f, 0.2f, 0.2f);
        [SerializeField] private Color activeColor = new Color(0.25f, 1f, 0.45f);
        [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.75f);

        public bool IsActivated { get; private set; }

        private void Awake()
        {
            if (indicator != null) indicator.color = inactiveColor;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Só na primeira ativação, para voltar atrás não regredir o progresso.
            if (IsActivated || !other.TryGetComponent(out PlayerLife player) || player.Health.IsDead) return;

            IsActivated = true;
            player.SetRespawnPosition((Vector2)transform.position + spawnOffset);
            if (indicator != null) indicator.color = activeColor;
            GameEvents.CheckpointActivated();
        }
    }
}
