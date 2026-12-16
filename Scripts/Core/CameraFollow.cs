using UnityEngine;

namespace ChronoSpark.Core
{
    /// <summary>Segue o alvo com suavização, sem mostrar nada fora dos limites da fase.</summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Rect levelBounds = new Rect(0f, 0f, 50f, 20f);
        [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;

        private Camera view;
        private Vector3 velocity;

        private void Awake() => view = GetComponent<Camera>();

        private void Start()
        {
            if (target != null) transform.position = Desired();
        }

        private void LateUpdate()
        {
            if (target != null)
                transform.position = Vector3.SmoothDamp(transform.position, Desired(), ref velocity, smoothTime);
        }

        private Vector3 Desired()
        {
            float halfHeight = view.orthographicSize;
            float halfWidth = halfHeight * view.aspect;
            Vector2 point = (Vector2)target.position + offset;

            return new Vector3(
                ClampAxis(point.x, levelBounds.xMin + halfWidth, levelBounds.xMax - halfWidth),
                ClampAxis(point.y, levelBounds.yMin + halfHeight, levelBounds.yMax - halfHeight),
                transform.position.z);
        }

        // Se a fase for menor que a tela, centraliza.
        private static float ClampAxis(float value, float min, float max) =>
            min > max ? (min + max) * 0.5f : Mathf.Clamp(value, min, max);
    }
}
