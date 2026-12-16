using System;
using ChronoSpark.Core;
using ChronoSpark.Interactables;
using UnityEngine;

namespace ChronoSpark.Player
{
    /// <summary>
    /// Contexto da FSM do jogador: sensores, temporizadores e operações de física.
    /// As regras de transição ficam nos estados.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        private const float GroundCheckDistance = 0.05f;
        private const float GroundNormalMinY = 0.7f;
        private const float JumpGroundIgnoreTime = 0.1f;
        private const float LadderReach = 0.1f;
        private const float LadderEndTolerance = 0.05f;
        private const float InputThreshold = 0.1f;
        private const float ClimbInputThreshold = 0.5f;

        [SerializeField] private PlayerStatsSO stats;
        [SerializeField] private InputReader input;
        [SerializeField] private LayerMask groundLayers;
        [SerializeField] private LayerMask climbableLayers;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private readonly StateMachine stateMachine = new StateMachine();
        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[4];
        private readonly Collider2D[] ladderHits = new Collider2D[4];

        private Rigidbody2D body;
        private CapsuleCollider2D bodyCollider;
        private float coyoteCounter;
        private float jumpBufferCounter;
        private float groundIgnoreCounter;
        private float ladderRegrabCounter;
        private Transform originalParent;
        private MovingPlatform groundPlatform;
        private Vector2 platformVelocity;

        public event Action<PlayerStateId> OnStateChanged;
        public event Action OnJumped;
        public event Action OnLanded;
        public event Action OnPlayerDied;

        public PlayerStateId CurrentStateId => (stateMachine.Current as PlayerState)?.Id ?? PlayerStateId.Idle;
        public bool IsGrounded { get; private set; }
        public Vector2 Velocity => body.linearVelocity;

        internal PlayerStatsSO Stats => stats;
        internal Vector2 MoveInput => input.Move;
        internal bool JumpHeld => input.JumpHeld;
        internal bool SprintHeld => input.SprintHeld;
        internal Ladder CurrentLadder { get; private set; }
        internal Vector2 PendingKnockback { get; private set; }
        internal float FeetY => bodyCollider.bounds.min.y;

        internal bool HasMoveInput => Mathf.Abs(MoveInput.x) > InputThreshold;
        internal bool HasBufferedJump => jumpBufferCounter > 0f;
        internal bool CanJump => HasBufferedJump && coyoteCounter > 0f;

        internal PlayerIdleState IdleState { get; private set; }
        internal PlayerRunState RunState { get; private set; }
        internal PlayerSprintState SprintState { get; private set; }
        internal PlayerJumpState JumpState { get; private set; }
        internal PlayerFallState FallState { get; private set; }
        internal PlayerClimbState ClimbState { get; private set; }
        internal PlayerHurtState HurtState { get; private set; }
        internal PlayerDeadState DeadState { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<CapsuleCollider2D>();
            body.freezeRotation = true;
            body.gravityScale = stats.gravityScale;
            originalParent = transform.parent;

            IdleState = new PlayerIdleState(this, stateMachine);
            RunState = new PlayerRunState(this, stateMachine);
            SprintState = new PlayerSprintState(this, stateMachine);
            JumpState = new PlayerJumpState(this, stateMachine);
            FallState = new PlayerFallState(this, stateMachine);
            ClimbState = new PlayerClimbState(this, stateMachine);
            HurtState = new PlayerHurtState(this, stateMachine);
            DeadState = new PlayerDeadState(this, stateMachine);

            stateMachine.OnStateChanged += HandleStateChanged;
            stateMachine.ChangeState(IdleState);
        }

        private void OnEnable()
        {
            input.Enable();
            input.JumpPressed += BufferJump;
        }

        private void OnDisable()
        {
            input.JumpPressed -= BufferJump;
            input.Disable();
        }

        private void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;

            // Os estados enxergam a velocidade relativa à plataforma.
            if (platformVelocity != Vector2.zero)
            {
                body.linearVelocity -= platformVelocity;
                platformVelocity = Vector2.zero;
            }

            UpdateSensors(deltaTime);
            stateMachine.FixedTick(deltaTime);
            RidePlatform();
            UpdateFacing();

            jumpBufferCounter = Mathf.Max(0f, jumpBufferCounter - deltaTime);
        }

        /// <summary>Aplica dano físico (knockback). A vida e a invulnerabilidade são do HealthSystem.</summary>
        public void TakeHit(Vector2 knockbackVelocity)
        {
            if (stateMachine.Current == DeadState) return;

            PendingKnockback = knockbackVelocity;
            LeavePlatform();
            // Um segundo golpe durante Hurt reaplica o knockback.
            if (stateMachine.Current == HurtState) HurtState.Enter();
            else stateMachine.ChangeState(HurtState);
        }

        public void Die()
        {
            if (stateMachine.Current == DeadState) return;

            LeavePlatform();
            stateMachine.ChangeState(DeadState);
            OnPlayerDied?.Invoke();
        }

        /// <summary>Recoloca o jogador (ex.: no último checkpoint).</summary>
        public void Respawn(Vector2 position)
        {
            LeavePlatform();
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            stateMachine.ChangeState(IdleState);
        }

        internal void Jump()
        {
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            groundIgnoreCounter = JumpGroundIgnoreTime;
            IsGrounded = false;
            SetVelocity(new Vector2(body.linearVelocity.x, stats.jumpVelocity));
            OnJumped?.Invoke();
        }

        internal void Land() => OnLanded?.Invoke();

        internal void SetVelocity(Vector2 velocity) => body.linearVelocity = velocity;

        internal void SetGravityScale(float scale) => body.gravityScale = scale;

        /// <summary>Acelera/desacelera suavemente até a velocidade pedida pelo input.</summary>
        internal void MoveHorizontal(float deltaTime)
        {
            float maxSpeed = SprintHeld ? stats.sprintSpeed : stats.runSpeed;
            float target = HasMoveInput ? Mathf.Clamp(MoveInput.x, -1f, 1f) * maxSpeed : 0f;

            bool accelerating = HasMoveInput;
            float rate = IsGrounded
                ? (accelerating ? stats.groundAcceleration : stats.groundDeceleration)
                : (accelerating ? stats.airAcceleration : stats.airDeceleration);

            Vector2 velocity = body.linearVelocity;
            velocity.x = Mathf.MoveTowards(velocity.x, target, rate * deltaTime);
            body.linearVelocity = velocity;
        }

        internal void ClampFallSpeed()
        {
            Vector2 velocity = body.linearVelocity;
            if (velocity.y >= -stats.maxFallSpeed) return;

            velocity.y = -stats.maxFallSpeed;
            body.linearVelocity = velocity;
        }

        /// <summary>Verdadeiro se há uma escada ao alcance e o input vertical leva a algum lugar.</summary>
        internal bool WantsToClimb()
        {
            if (CurrentLadder == null || ladderRegrabCounter > 0f) return false;

            float vertical = MoveInput.y;
            if (vertical > ClimbInputThreshold) return FeetY < CurrentLadder.TopY - LadderEndTolerance;
            if (vertical < -ClimbInputThreshold) return FeetY > CurrentLadder.BottomY + LadderEndTolerance;
            return false;
        }

        /// <summary>Durante a escalada o personagem atravessa o piso para chegar ao andar de cima ou de baixo.</summary>
        internal void SetPassThroughGround(bool passThrough) =>
            bodyCollider.excludeLayers = passThrough ? groundLayers : (LayerMask)0;

        internal void StartLadderRegrabDelay() => ladderRegrabCounter = stats.ladderRegrabDelay;

        internal void MoveFeetTo(float feetY)
        {
            Vector2 position = body.position;
            position.y += feetY - FeetY;
            body.position = position;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            Physics2D.SyncTransforms();
        }

        private void BufferJump()
        {
            // Apertar o botão com o jogo pausado não deve pular ao voltar.
            if (Time.timeScale > 0f) jumpBufferCounter = stats.jumpBufferTime;
        }

        private void UpdateSensors(float deltaTime)
        {
            groundIgnoreCounter -= deltaTime;
            ladderRegrabCounter -= deltaTime;

            groundPlatform = null;
            IsGrounded = groundIgnoreCounter <= 0f && CheckGround();
            coyoteCounter = IsGrounded ? stats.coyoteTime : coyoteCounter - deltaTime;
            CurrentLadder = FindLadder();
        }

        private bool CheckGround()
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(groundLayers);

            int count = bodyCollider.Cast(Vector2.down, filter, groundHits, GroundCheckDistance);
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].normal.y < GroundNormalMinY) continue;

                groundHits[i].collider.TryGetComponent(out groundPlatform);
                return true;
            }

            return false;
        }

        /// <summary>Vira filho da plataforma e soma a velocidade dela enquanto está em cima.</summary>
        private void RidePlatform()
        {
            bool riding = groundPlatform != null && IsGrounded && stateMachine.Current is PlayerGroundedState;
            Transform parent = riding ? groundPlatform.transform : originalParent;
            if (transform.parent != parent) transform.SetParent(parent, true);
            if (!riding) return;

            platformVelocity = groundPlatform.Velocity;
            body.linearVelocity += platformVelocity;
        }

        private void LeavePlatform()
        {
            groundPlatform = null;
            platformVelocity = Vector2.zero;
            if (transform.parent != originalParent) transform.SetParent(originalParent, true);
        }

        private Ladder FindLadder()
        {
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(climbableLayers);

            // A área se estende um pouco abaixo dos pés para permitir descer a partir do topo.
            Bounds bounds = bodyCollider.bounds;
            Vector2 min = new Vector2(bounds.center.x - 0.1f, bounds.min.y - LadderReach);
            Vector2 max = new Vector2(bounds.center.x + 0.1f, bounds.max.y);

            int count = Physics2D.OverlapArea(min, max, filter, ladderHits);
            for (int i = 0; i < count; i++)
            {
                if (ladderHits[i].TryGetComponent(out Ladder ladder)) return ladder;
            }

            return null;
        }

        private void UpdateFacing()
        {
            if (spriteRenderer == null || !HasMoveInput) return;
            if (stateMachine.Current == HurtState || stateMachine.Current == DeadState
                || stateMachine.Current == ClimbState) return;

            spriteRenderer.flipX = MoveInput.x < 0f;
        }

        private void HandleStateChanged(IState previous, IState next) =>
            OnStateChanged?.Invoke(((PlayerState)next).Id);
    }
}
