using ChronoSpark.Core;
using ChronoSpark.Interactables;
using UnityEngine;

namespace ChronoSpark.Managers
{
    /// <summary>Contagem de fragmentos e núcleos da fase, para o HUD e o portal.</summary>
    public class LevelCollection : MonoBehaviour
    {
        public int Fragments { get; private set; }
        public int TotalFragments { get; private set; }
        public int Cores { get; private set; }
        public int TotalCores { get; private set; }
        public bool HasAllCores => Cores >= TotalCores;

        private void Awake()
        {
            foreach (Collectible item in FindObjectsByType<Collectible>(FindObjectsInactive.Include))
            {
                if (item.Type == CollectibleType.Fragment) TotalFragments++;
                else if (item.Type == CollectibleType.Core) TotalCores++;
            }
        }

        private void OnEnable() => GameEvents.OnItemCollected += HandleCollected;

        private void OnDisable() => GameEvents.OnItemCollected -= HandleCollected;

        private void HandleCollected(CollectibleType type)
        {
            if (type == CollectibleType.Fragment) Fragments++;
            else if (type == CollectibleType.Core) Cores++;
            else return;

            GameEvents.CollectionChanged();
        }
    }
}
