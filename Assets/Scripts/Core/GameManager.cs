using UnityEngine;
using UnityEngine.SceneManagement;

namespace TurboDrift.Core
{
    public enum GameState
    {
        Menu,
        Countdown,
        Racing,
        Finished
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // For prototype, start in Menu or Racing depending on scene
            if (SceneManager.GetActiveScene().name == "GameScene")
            {
                StartRace();
            }
            else
            {
                CurrentState = GameState.Menu;
            }
        }

        public void StartRace()
        {
            CurrentState = GameState.Countdown;
            Debug.Log("Race Starting! Countdown...");
            // Trigger countdown UI here
            Invoke(nameof(BeginRacing), 3f);
        }

        private void BeginRacing()
        {
            CurrentState = GameState.Racing;
            Debug.Log("GO!");
        }

        public void FinishRace()
        {
            CurrentState = GameState.Finished;
            Debug.Log("Race Finished!");
            // Show results UI
        }

        public void RestartRace()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            StartRace();
        }
    }
}
