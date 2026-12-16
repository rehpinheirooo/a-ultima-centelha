using ChronoSpark.Core;
using UnityEngine;

namespace ChronoSpark.Player
{
    /// <summary>Liga o HealthSystem ao controlador: knockback, morte, piscar e respawn.</summary>
    [RequireComponent(typeof(PlayerController), typeof(HealthSystem))]
    public class PlayerLife : MonoBehaviour
    {
        private const float BlinkInterval = 0.1f;

        [SerializeField] private SpriteRenderer spriteRenderer;
        [Tooltip("Desligar quando a tela de Game Over assumir a morte do jogador.")]
        [SerializeField] private bool respawnOnDeath = true;

        private PlayerController controller;
        private float respawnCounter;

        public HealthSystem Health { get; private set; }
        public Vector2 RespawnPosition { get; private set; }

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            Health = GetComponent<HealthSystem>();
            RespawnPosition = transform.position;
        }

        private void OnEnable()
        {
            Health.OnChanged += GameEvents.HealthChanged;
            Health.OnDamaged += GameEvents.PlayerDamaged;
        }

        private void OnDisable()
        {
            Health.OnChanged -= GameEvents.HealthChanged;
            Health.OnDamaged -= GameEvents.PlayerDamaged;
        }

        // Start, e não Awake: a UI já terá assinado o evento de vida.
        private void Start() => Health.Initialize(controller.Stats.maxHealth, controller.Stats.invulnerabilityDuration);

        public void SetRespawnPosition(Vector2 position) => RespawnPosition = position;

        /// <summary>Dano comum (espinhos, inimigos): perde vida e é empurrado para longe da origem.</summary>
        public void TakeDamage(int amount, Vector2 sourcePosition)
        {
            if (!Health.TryDamage(amount)) return;

            if (Health.IsDead)
            {
                BeginDeath();
                return;
            }

            float direction = transform.position.x >= sourcePosition.x ? 1f : -1f;
            Vector2 knockback = controller.Stats.knockbackVelocity;
            controller.TakeHit(new Vector2(knockback.x * direction, knockback.y));
        }

        /// <summary>Fosso ou ácido: perde vida e volta ao checkpoint, mesmo se estiver invulnerável.</summary>
        public void FallIntoPit(int amount)
        {
            if (Health.IsDead) return;

            Health.TryDamage(amount);
            if (Health.IsDead) BeginDeath();
            else controller.Respawn(RespawnPosition);
        }

        private void BeginDeath()
        {
            controller.Die();
            respawnCounter = controller.Stats.respawnDelay;
        }

        private void FixedUpdate()
        {
            if (!respawnOnDeath || !Health.IsDead) return;

            respawnCounter -= Time.fixedDeltaTime;
            if (respawnCounter > 0f) return;

            Health.Restore();
            controller.Respawn(RespawnPosition);
        }

        private void Update()
        {
            if (spriteRenderer == null) return;

            spriteRenderer.enabled = !Health.IsInvulnerable || Health.IsDead
                || Mathf.FloorToInt(Time.time / BlinkInterval) % 2 == 0;
        }
    }
}
