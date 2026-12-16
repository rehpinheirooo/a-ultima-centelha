using ChronoSpark.Core;
using ChronoSpark.Managers;
using ChronoSpark.Player;
using UnityEngine;

namespace ChronoSpark.Interactables
{
    /// <summary>Saída da fase: abre quando todos os Núcleos de Energia foram coletados.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class LevelPortal : MonoBehaviour
    {
        [SerializeField] private string nextScene;
        [SerializeField] private SpriteRenderer indicator;
        [SerializeField] private Color lockedColor = new Color(0.3f, 0.3f, 0.36f);
        [SerializeField] private Color openColor = new Color(0.3f, 0.95f, 1f);

        private LevelCollection collection;
        private bool used;

        public bool IsOpen { get; private set; }
        public string NextScene => nextScene;

        private void OnEnable() => GameEvents.OnCollectionChanged += Refresh;

        private void OnDisable() => GameEvents.OnCollectionChanged -= Refresh;

        private void Start()
        {
            collection = FindAnyObjectByType<LevelCollection>();
            if (indicator != null) indicator.color = lockedColor;
            Refresh();
        }

        private void Refresh()
        {
            if (IsOpen || collection == null || !collection.HasAllCores) return;

            IsOpen = true;
            if (indicator != null) indicator.color = openColor;
            // Uma fase sem núcleos já começa aberta, sem som.
            if (collection.TotalCores > 0) GameEvents.PortalOpened();
        }

        private void OnTriggerEnter2D(Collider2D other) => TryExit(other);

        private void OnTriggerStay2D(Collider2D other) => TryExit(other);

        private void TryExit(Collider2D other)
        {
            if (!IsOpen || used || !other.TryGetComponent(out PlayerLife player) || player.Health.IsDead) return;

            used = true;
            SceneLoader.Load(nextScene);
        }
    }
}
