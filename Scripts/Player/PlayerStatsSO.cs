using UnityEngine;

namespace ChronoSpark.Player
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "Chrono Spark/Player Stats")]
    public class PlayerStatsSO : ScriptableObject
    {
        [Header("Movimento horizontal")]
        [Min(0f)] public float runSpeed = 6f;
        [Min(0f)] public float sprintSpeed = 9.5f;
        [Min(0f)] public float groundAcceleration = 60f;
        [Min(0f)] public float groundDeceleration = 70f;
        [Min(0f)] public float airAcceleration = 40f;
        [Min(0f)] public float airDeceleration = 30f;

        [Header("Pulo e gravidade")]
        [Min(0f)] public float jumpVelocity = 14f;
        [Tooltip("Fração da velocidade vertical mantida ao soltar o botão durante a subida.")]
        [Range(0f, 1f)] public float jumpCutMultiplier = 0.5f;
        [Min(0f)] public float gravityScale = 3.5f;
        [Min(1f)] public float fallGravityMultiplier = 1.4f;
        [Min(0f)] public float maxFallSpeed = 18f;
        [Min(0f)] public float coyoteTime = 0.12f;
        [Min(0f)] public float jumpBufferTime = 0.12f;

        [Header("Escalada")]
        [Min(0f)] public float climbSpeed = 4f;
        [Tooltip("Velocidade com que o personagem é centralizado no eixo X da escada.")]
        [Min(0f)] public float ladderSnapSpeed = 10f;
        [Tooltip("Tempo sem poder agarrar a escada de novo depois de pular dela.")]
        [Min(0f)] public float ladderRegrabDelay = 0.2f;

        [Header("Dano")]
        [Min(0f)] public float hurtDuration = 0.25f;
        [Min(1)] public int maxHealth = 3;
        [Min(0f)] public float invulnerabilityDuration = 1f;
        [Tooltip("X é aplicado para longe da origem do dano.")]
        public Vector2 knockbackVelocity = new Vector2(6f, 8f);
        [Min(0f)] public float respawnDelay = 1f;
    }
}
