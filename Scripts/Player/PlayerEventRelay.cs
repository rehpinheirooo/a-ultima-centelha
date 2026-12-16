using ChronoSpark.Core;
using UnityEngine;

namespace ChronoSpark.Player
{
    /// <summary>Publica os eventos do controlador no canal global.</summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerEventRelay : MonoBehaviour
    {
        private PlayerController controller;

        private void Awake() => controller = GetComponent<PlayerController>();

        private void OnEnable()
        {
            controller.OnJumped += GameEvents.PlayerJumped;
            controller.OnLanded += GameEvents.PlayerLanded;
            controller.OnPlayerDied += GameEvents.PlayerDied;
        }

        private void OnDisable()
        {
            controller.OnJumped -= GameEvents.PlayerJumped;
            controller.OnLanded -= GameEvents.PlayerLanded;
            controller.OnPlayerDied -= GameEvents.PlayerDied;
        }
    }
}
