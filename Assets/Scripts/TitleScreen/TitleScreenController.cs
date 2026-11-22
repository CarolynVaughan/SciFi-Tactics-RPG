using System;
using UnityEngine;
using UnityEngine.UI;

namespace SciFiTacticsRPG.TitleScreen
{
    /// <summary>
    /// Controls the Title screen
    /// </summary>
    public class TitleScreenController : MonoBehaviour
    {
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _loadSaveButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        private bool _isProcessingInput;

        private void Start()
        {
            if (_newGameButton)
            {
                _newGameButton.onClick.AddListener(HandleNewGameClicked);
                _newGameButton.interactable = true;
            }
            if (_loadSaveButton)
            {
                _loadSaveButton.interactable = false;
            }
            if (_settingsButton)
            {
                _settingsButton.interactable = false;
            }
            if (_quitButton)
            {
                _quitButton.onClick.AddListener(HandleQuitClicked);
                _quitButton.interactable = true;
            }
        }

        private void OnDestroy()
        {
            if (_newGameButton) _newGameButton.onClick.RemoveAllListeners();
            if (_quitButton) _quitButton.onClick.RemoveAllListeners();
        }

        /// <summary>
        /// Handles the New Game button being pressed
        /// </summary>
        private void HandleNewGameClicked()
        {
            if (_isProcessingInput) return;

            _isProcessingInput = true;

            if (GameController.Instance != null)
            {
                GameController.Instance.StartNewGame();
            }
            else
            {
                _isProcessingInput = false;
            }
        }

        /// <summary>
        /// Handles the Quit button being pressed
        /// </summary>
        private void HandleQuitClicked()
        {
            if (_isProcessingInput) return;

            _isProcessingInput = true;

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}