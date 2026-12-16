using System;
using UnityEngine;

namespace ChronoSpark.Core
{
    public enum CollectibleType { Fragment, Core, RepairCell }

    /// <summary>
    /// Canal Observer entre o gameplay e quem só reage a ele (UI e áudio).
    /// Quem assina em OnEnable deve cancelar em OnDisable.
    /// </summary>
    public static class GameEvents
    {
        public static event Action<int, int> OnHealthChanged;
        public static event Action<CollectibleType> OnItemCollected;
        public static event Action OnCollectionChanged;
        public static event Action OnPlayerJumped;
        public static event Action OnPlayerLanded;
        public static event Action OnPlayerDamaged;
        public static event Action OnPlayerDied;
        public static event Action OnCheckpointActivated;
        public static event Action OnPortalOpened;

        public static void HealthChanged(int current, int max) => OnHealthChanged?.Invoke(current, max);
        public static void ItemCollected(CollectibleType type) => OnItemCollected?.Invoke(type);
        public static void CollectionChanged() => OnCollectionChanged?.Invoke();
        public static void PlayerJumped() => OnPlayerJumped?.Invoke();
        public static void PlayerLanded() => OnPlayerLanded?.Invoke();
        public static void PlayerDamaged() => OnPlayerDamaged?.Invoke();
        public static void PlayerDied() => OnPlayerDied?.Invoke();
        public static void CheckpointActivated() => OnCheckpointActivated?.Invoke();
        public static void PortalOpened() => OnPortalOpened?.Invoke();

        // Limpa assinantes antigos quando o Domain Reload está desligado no editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSubscribers()
        {
            OnHealthChanged = null;
            OnItemCollected = null;
            OnCollectionChanged = null;
            OnPlayerJumped = null;
            OnPlayerLanded = null;
            OnPlayerDamaged = null;
            OnPlayerDied = null;
            OnCheckpointActivated = null;
            OnPortalOpened = null;
        }
    }
}
