using ChronoSpark.Player;
using UnityEngine;

namespace ChronoSpark.Interactables
{
    /// <summary>Treme quando o jogador pisa, cai e se regenera. Só o filho visual se mexe.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class CrumblingPlatform : MonoBehaviour
    {
        private enum Phase { Idle, Shaking, Fallen }

        private const float TopTolerance = 0.1f;
        private const float FallVisualTime = 0.5f;

        [SerializeField] private Transform visual;
        [SerializeField, Min(0f)] private float fallDelay = 1.5f;
        [SerializeField, Min(0f)] private float respawnDelay = 3f;
        [SerializeField, Min(0f)] private float shakeAmplitude = 0.06f;
        [SerializeField, Min(0f)] private float fallAcceleration = 20f;
        [SerializeField] private LayerMask blockingLayers;

        private BoxCollider2D box;
        private SpriteRenderer visualRenderer;
        private Vector3 restPosition;
        private Vector2 areaCenter;
        private Vector2 areaSize;
        private Phase phase;
        private float timer;

        public bool IsSolid => box.enabled;

        private void Awake()
        {
            box = GetComponent<BoxCollider2D>();
            visualRenderer = visual.GetComponent<SpriteRenderer>();
            restPosition = visual.localPosition;
            // Guardado agora porque um collider desligado não tem bounds.
            areaCenter = box.bounds.center;
            areaSize = box.bounds.size * 0.95f;
        }

        private void OnCollisionEnter2D(Collision2D collision) => TryTrigger(collision.collider);

        private void OnCollisionStay2D(Collision2D collision) => TryTrigger(collision.collider);

        private void TryTrigger(Collider2D other)
        {
            if (phase != Phase.Idle || !other.TryGetComponent(out PlayerController _)) return;
            if (other.bounds.min.y < box.bounds.max.y - TopTolerance) return;

            phase = Phase.Shaking;
            timer = 0f;
        }

        private void FixedUpdate()
        {
            if (phase == Phase.Idle) return;

            timer += Time.fixedDeltaTime;

            if (phase == Phase.Shaking)
            {
                visual.localPosition = restPosition + Vector3.right * (Random.Range(-1f, 1f) * shakeAmplitude);
                if (timer < fallDelay) return;

                phase = Phase.Fallen;
                timer = 0f;
                box.enabled = false;
                return;
            }

            visual.localPosition = restPosition + Vector3.down * (0.5f * fallAcceleration * timer * timer);
            if (visualRenderer != null) visualRenderer.enabled = timer < FallVisualTime;

            // Não reaparece em cima do jogador.
            if (timer < respawnDelay || Physics2D.OverlapBox(areaCenter, areaSize, 0f, blockingLayers) != null) return;

            phase = Phase.Idle;
            box.enabled = true;
            visual.localPosition = restPosition;
            if (visualRenderer != null) visualRenderer.enabled = true;
        }
    }
}
