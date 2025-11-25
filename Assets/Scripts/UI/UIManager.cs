using UnityEngine;
using UnityEngine.UI;
using TurboDrift.Core;

namespace TurboDrift.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject resultsPanel;

        [Header("HUD Elements")]
        [SerializeField] private Text speedText;
        [SerializeField] private Text lapTimeText;

        private void Update()
        {
            if (GameManager.Instance == null) return;

            // State-based UI updates
            switch (GameManager.Instance.CurrentState)
            {
                case GameState.Menu:
                    ShowPanel(menuPanel);
                    break;
                case GameState.Racing:
                    ShowPanel(hudPanel);
                    UpdateHUD();
                    break;
                case GameState.Finished:
                    ShowPanel(resultsPanel);
                    break;
            }

            // Pause Toggle
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        private void UpdateHUD()
        {
            // Find player car to get speed (In a real game, GameManager would hold a reference)
            // For prototype, we'll just look for the tag "Player"
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Rigidbody rb = player.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    float speed = rb.velocity.magnitude * 3.6f; // m/s to km/h
                    if (speedText != null) speedText.text = $"{Mathf.Round(speed)} KM/H";
                }
            }
        }

        public void TogglePause()
        {
            bool isPaused = Time.timeScale == 0;
            if (isPaused)
            {
                Time.timeScale = 1;
                if (pausePanel != null) pausePanel.SetActive(false);
            }
            else
            {
                Time.timeScale = 0;
                if (pausePanel != null) pausePanel.SetActive(true);
            }
        }

        private void ShowPanel(GameObject panelToShow)
        {
            if (menuPanel != null) menuPanel.SetActive(menuPanel == panelToShow);
            if (hudPanel != null) hudPanel.SetActive(hudPanel == panelToShow);
            if (pausePanel != null) pausePanel.SetActive(pausePanel == panelToShow);
            if (resultsPanel != null) resultsPanel.SetActive(resultsPanel == panelToShow);
        }

        // Button Callbacks
        public void OnPlayButton()
        {
            GameManager.Instance.StartRace();
        }

        public void OnRestartButton()
        {
            GameManager.Instance.RestartRace();
        }
    }
}
