using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChronoSpark.Core
{
    public static class SceneLoader
    {
        public const string MainMenu = "MainMenu";
        public const string Prologue = "Prologue";
        public const string FirstLevel = "Level_01";

        public static void Load(string sceneName)
        {
            // Uma troca de cena nunca deve herdar o jogo pausado.
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public static void Reload() => Load(SceneManager.GetActiveScene().name);

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
