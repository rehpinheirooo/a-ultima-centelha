using ChronoSpark.Core;
using UnityEngine;

namespace ChronoSpark.Audio
{
    /// <summary>Singleton persistente: uma fonte para a trilha e outra para os efeitos.</summary>
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip music;

        [Header("Efeitos")]
        [SerializeField] private AudioCueSO jump;
        [SerializeField] private AudioCueSO land;
        [SerializeField] private AudioCueSO fragment;
        [SerializeField] private AudioCueSO core;
        [SerializeField] private AudioCueSO repair;
        [SerializeField] private AudioCueSO damage;
        [SerializeField] private AudioCueSO checkpoint;
        [SerializeField] private AudioCueSO portal;

        public static AudioManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            if (Instance != this) return;

            GameEvents.OnPlayerJumped += PlayJump;
            GameEvents.OnPlayerLanded += PlayLand;
            GameEvents.OnItemCollected += PlayCollected;
            GameEvents.OnPlayerDamaged += PlayDamage;
            GameEvents.OnCheckpointActivated += PlayCheckpoint;
            GameEvents.OnPortalOpened += PlayPortal;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerJumped -= PlayJump;
            GameEvents.OnPlayerLanded -= PlayLand;
            GameEvents.OnItemCollected -= PlayCollected;
            GameEvents.OnPlayerDamaged -= PlayDamage;
            GameEvents.OnCheckpointActivated -= PlayCheckpoint;
            GameEvents.OnPortalOpened -= PlayPortal;
        }

        private void Start()
        {
            if (Instance == this) PlayMusic(music);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || (bgmSource.clip == clip && bgmSource.isPlaying)) return;

            bgmSource.clip = clip;
            bgmSource.loop = true;
            bgmSource.Play();
        }

        public void PlaySfx(AudioCueSO cue)
        {
            AudioClip clip = cue != null ? cue.GetClip() : null;
            if (clip == null) return;

            sfxSource.pitch = cue.GetPitch();
            sfxSource.PlayOneShot(clip, cue.Volume);
        }

        private void PlayJump() => PlaySfx(jump);
        private void PlayLand() => PlaySfx(land);
        private void PlayDamage() => PlaySfx(damage);
        private void PlayCheckpoint() => PlaySfx(checkpoint);
        private void PlayPortal() => PlaySfx(portal);

        private void PlayCollected(CollectibleType type)
        {
            switch (type)
            {
                case CollectibleType.Fragment: PlaySfx(fragment); break;
                case CollectibleType.Core: PlaySfx(core); break;
                case CollectibleType.RepairCell: PlaySfx(repair); break;
            }
        }
    }
}
