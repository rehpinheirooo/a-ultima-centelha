using System;
using UnityEngine;

namespace ChronoSpark.Core
{
    /// <summary>Pontos de vida e invulnerabilidade temporária. Não sabe quem é o dono.</summary>
    public class HealthSystem : MonoBehaviour
    {
        private float invulnerabilityDuration;
        private float invulnerabilityLeft;

        public int Max { get; private set; }
        public int Current { get; private set; }
        public bool IsDead => Current <= 0;
        public bool IsInvulnerable => invulnerabilityLeft > 0f;

        public event Action<int, int> OnChanged;
        public event Action OnDamaged;
        public event Action OnDied;

        public void Initialize(int max, float invulnerabilitySeconds)
        {
            Max = Mathf.Max(1, max);
            invulnerabilityDuration = invulnerabilitySeconds;
            Restore();
        }

        public bool TryDamage(int amount)
        {
            if (amount <= 0 || IsDead || IsInvulnerable) return false;

            Current = Mathf.Max(0, Current - amount);
            invulnerabilityLeft = invulnerabilityDuration;
            OnChanged?.Invoke(Current, Max);
            OnDamaged?.Invoke();
            if (IsDead) OnDied?.Invoke();
            return true;
        }

        /// <returns>Falso se não havia o que curar.</returns>
        public bool TryHeal(int amount)
        {
            if (amount <= 0 || IsDead || Current >= Max) return false;

            Current = Mathf.Min(Max, Current + amount);
            OnChanged?.Invoke(Current, Max);
            return true;
        }

        public void Restore()
        {
            Current = Max;
            invulnerabilityLeft = 0f;
            OnChanged?.Invoke(Current, Max);
        }

        private void FixedUpdate()
        {
            if (invulnerabilityLeft > 0f) invulnerabilityLeft -= Time.fixedDeltaTime;
        }
    }
}
