using UnityEngine;

namespace ChronoSpark.Audio
{
    /// <summary>Dados de um efeito sonoro. Será consumido pelo AudioManager (Fase 2).</summary>
    [CreateAssetMenu(fileName = "AudioCue", menuName = "Chrono Spark/Audio Cue")]
    public class AudioCueSO : ScriptableObject
    {
        [SerializeField] private AudioClip[] clips;
        [SerializeField, Range(0f, 1f)] private float volume = 1f;
        [SerializeField] private Vector2 pitchRange = Vector2.one;

        public float Volume => volume;
        public float GetPitch() => Random.Range(pitchRange.x, pitchRange.y);

        public AudioClip GetClip() =>
            clips == null || clips.Length == 0 ? null : clips[Random.Range(0, clips.Length)];
    }
}
