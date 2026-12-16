using ChronoSpark.Core;
using ChronoSpark.Player;
using UnityEngine;

namespace ChronoSpark.Enemies
{
    /// <summary>
    /// Drone que patrulha entre os pontos A e B (relativos à posição inicial). Se puder perseguir,
    /// nunca sai do segmento A-B, para o desafio da fase continuar previsível.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class DroneEnemy : MonoBehaviour
    {
        [Header("Patrulha")]
        [SerializeField] private Vector2 pointA = new Vector2(-2f, 0f);
        [SerializeField] private Vector2 pointB = new Vector2(2f, 0f);
        [SerializeField, Min(0f)] private float patrolSpeed = 2f;

        [Header("Perseguição e ataque")]
        [SerializeField] private bool canChase;
        [SerializeField] private Vector2 detectionSize = new Vector2(4f, 1.5f);
        [SerializeField, Min(0f)] private float chaseSpeed = 3f;
        [SerializeField, Min(0f)] private float attackRange = 1.5f;
        [SerializeField, Min(0f)] private float attackWindup = 0.35f;
        [SerializeField, Min(0f)] private float lungeSpeed = 6f;
        [SerializeField, Min(0f)] private float lungeDuration = 0.25f;
        [SerializeField, Min(0f)] private float attackCooldown = 0.7f;
        [SerializeField, Min(1)] private int damage = 1;

        [SerializeField] private SpriteRenderer spriteRenderer;

        private readonly StateMachine stateMachine = new StateMachine();
        private Rigidbody2D body;
        private Vector2 origin;
        private PlayerLife player;
        private Color baseColor;

        internal DronePatrolState PatrolState { get; private set; }
        internal DroneChaseState ChaseState { get; private set; }
        internal DroneAttackState AttackState { get; private set; }

        internal Vector2 Position => body.position;
        internal Vector2 WorldA => origin + pointA;
        internal Vector2 WorldB => origin + pointB;
        internal float PatrolSpeed => patrolSpeed;
        internal float ChaseSpeed => chaseSpeed;
        internal float LungeSpeed => lungeSpeed;
        internal float LungeDuration => lungeDuration;
        internal float AttackWindup => attackWindup;
        internal float AttackCooldown => attackCooldown;

        internal bool DetectsPlayer
        {
            get
            {
                if (!canChase || player == null || player.Health.IsDead) return false;

                Vector2 delta = (Vector2)player.transform.position - body.position;
                return Mathf.Abs(delta.x) <= detectionSize.x && Mathf.Abs(delta.y) <= detectionSize.y;
            }
        }

        internal bool PlayerInAttackRange =>
            DetectsPlayer && Vector2.Distance(player.transform.position, body.position) <= attackRange;

        /// <summary>Ponto do segmento de patrulha mais próximo do jogador.</summary>
        internal Vector2 PlayerOnPath
        {
            get
            {
                Vector2 path = WorldB - WorldA;
                if (player == null || path.sqrMagnitude < 0.0001f) return body.position;

                float t = Vector2.Dot((Vector2)player.transform.position - WorldA, path) / path.sqrMagnitude;
                return WorldA + path * Mathf.Clamp01(t);
            }
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            origin = body.position;
            if (spriteRenderer != null) baseColor = spriteRenderer.color;

            PatrolState = new DronePatrolState(this, stateMachine);
            ChaseState = new DroneChaseState(this, stateMachine);
            AttackState = new DroneAttackState(this, stateMachine);
        }

        private void Start()
        {
            player = FindAnyObjectByType<PlayerLife>();
            stateMachine.ChangeState(PatrolState);
        }

        private void FixedUpdate() => stateMachine.FixedTick(Time.fixedDeltaTime);

        private void OnTriggerEnter2D(Collider2D other) => Touch(other);

        private void OnTriggerStay2D(Collider2D other) => Touch(other);

        private void Touch(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerLife target)) target.TakeDamage(damage, transform.position);
        }

        /// <returns>Verdadeiro ao chegar no destino.</returns>
        internal bool MoveTowards(Vector2 destination, float speed, float deltaTime)
        {
            Vector2 next = Vector2.MoveTowards(body.position, destination, speed * deltaTime);
            float horizontal = next.x - body.position.x;
            if (spriteRenderer != null && Mathf.Abs(horizontal) > 0.001f) spriteRenderer.flipX = horizontal < 0f;

            body.MovePosition(next);
            return next == destination;
        }

        internal void SetWarning(bool warning)
        {
            if (spriteRenderer != null) spriteRenderer.color = warning ? Color.white : baseColor;
        }

        private void OnDrawGizmosSelected()
        {
            Vector2 start = Application.isPlaying ? origin : (Vector2)transform.position;
            Gizmos.color = Color.red;
            Gizmos.DrawLine(start + pointA, start + pointB);
            Gizmos.DrawWireSphere(start + pointA, 0.2f);
            Gizmos.DrawWireSphere(start + pointB, 0.2f);
            if (canChase) Gizmos.DrawWireCube(transform.position, detectionSize * 2f);
        }
    }
}
