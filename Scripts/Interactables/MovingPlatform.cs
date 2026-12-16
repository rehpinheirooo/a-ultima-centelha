using UnityEngine;

namespace ChronoSpark.Interactables
{
    /// <summary>
    /// Percorre os waypoints (relativos à posição inicial) em ciclo. A raiz deve ter escala 1,
    /// porque o jogador vira filho dela enquanto está em cima.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [DefaultExecutionOrder(-50)] // Antes do jogador, que lê a velocidade deste passo.
    public class MovingPlatform : MonoBehaviour
    {
        [SerializeField] private Vector2[] waypoints = { Vector2.zero, new Vector2(4f, 0f) };
        [SerializeField, Min(0f)] private float speed = 2f;
        [SerializeField, Min(0f)] private float waitTime = 0.5f;

        private Rigidbody2D body;
        private Vector2 origin;
        private int target;
        private float waitCounter;

        public Vector2 Velocity { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            origin = body.position;
        }

        private void FixedUpdate()
        {
            Velocity = Vector2.zero;
            if (waypoints.Length == 0) return;

            if (waitCounter > 0f)
            {
                waitCounter -= Time.fixedDeltaTime;
                body.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 destination = origin + waypoints[target];
            Vector2 next = Vector2.MoveTowards(body.position, destination, speed * Time.fixedDeltaTime);
            Velocity = (next - body.position) / Time.fixedDeltaTime;
            body.linearVelocity = Velocity;

            if (next != destination) return;

            target = (target + 1) % waypoints.Length;
            waitCounter = waitTime;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 start = Application.isPlaying ? (Vector3)origin : transform.position;
            Gizmos.color = Color.yellow;
            for (int i = 0; i < waypoints.Length; i++)
            {
                Vector3 from = start + (Vector3)waypoints[i];
                Gizmos.DrawWireSphere(from, 0.2f);
                Gizmos.DrawLine(from, start + (Vector3)waypoints[(i + 1) % waypoints.Length]);
            }
        }
    }
}
