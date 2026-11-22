using UnityEngine;
using UnityEngine.UI;

namespace SciFiTacticsRPG.Battle
{
    /// <summary>
    /// 
    /// </summary>
    public class BattleController : MonoBehaviour
    {
        [Tooltip("Parent transform for the tilemaps used for a battle")]
        [SerializeField] private Transform _mapParent;

        [Tooltip("Database containing the information needed to play specific battles")] 
        [SerializeField] private BattleDatabase _battleDatabase;

        [Header("Menu")]
        [Tooltip("Button that opens or closes the menu")]
        [SerializeField] private Button _menuButton;
        [Tooltip("Parent game object for the menu")]
        [SerializeField] private GameObject _menuParent;
        [Tooltip("Button for opening the game's settings")]
        [SerializeField] private Button _settingsButton;
        [Tooltip("Button for leaving the battle screen and returning to the Title screen")]
        [SerializeField] private Button _exitButton;

        private bool _isMenuOpen;
        private bool _isExiting;

        private void Start()
        {
            GameController gameController = GameController.Instance;
            if (gameController == null)
            {
                Debug.LogError($"Game controller is null in {nameof(BattleController)}.{nameof(Start)}!");
                return;
            }

            if (_battleDatabase == null || _battleDatabase.BattlesById.Count < 1)
            {
                Debug.LogError($"Battle database is null or empty in {nameof(BattleController)}.{nameof(Start)}! Aborting battle!");
                gameController.ReturnToTitle();
                return;
            }

            if (!_battleDatabase.BattlesById.ContainsKey(gameController.CurrentContentId))
            {
                Debug.LogError($"Battle database doesn't have battle with ID of {gameController.CurrentContentId} in {nameof(BattleController)}.{nameof(Start)}! Aborting battle!");
                gameController.ReturnToTitle();
                return;
            }

            BattleEntry battle = _battleDatabase.BattlesById[gameController.CurrentContentId];
            Instantiate(battle.Map, _mapParent);

            if (_menuButton)
            {
                _menuButton.onClick.AddListener(HandleToggleMenuClicked);
                _menuButton.interactable = true;
            }
            if (_settingsButton)
            {
                _settingsButton.interactable = false;
            }
            if (_exitButton)
            {
                _exitButton.onClick.AddListener(HandleExitClicked);
                _exitButton.interactable = true;
            }

            if (_menuParent) _menuParent.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_menuButton) _menuButton.onClick.RemoveAllListeners();
            if (_exitButton) _exitButton.onClick.RemoveAllListeners();
        }

        /// <summary>
        /// Handles the button to open or close the menu being pressed
        /// </summary>
        private void HandleToggleMenuClicked()
        {
            if (_isExiting) return;

            if (_isMenuOpen)
            {
                if (_menuParent) _menuParent.SetActive(false);
                _isMenuOpen = false;
            }
            else
            {
                if (_menuParent) _menuParent.SetActive(true);
                _isMenuOpen = true;
            }
        }

        /// <summary>
        /// Handles the Return to Title button in the menu being pressed 
        /// </summary>
        private void HandleExitClicked()
        {
            if (_isExiting) return;

            _isExiting = true;
            
            GameController gameController = GameController.Instance;
            if (gameController == null)
            {
                Debug.LogError($"Game controller is null in {nameof(BattleController)}.{nameof(HandleExitClicked)}!");
                _isExiting = false;
                return;
            }

            gameController.ReturnToTitle();
        }
    }
}