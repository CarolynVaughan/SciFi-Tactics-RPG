using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace SciFiTacticsRPG.Battle
{
    /// <summary>
    /// Primary controller for UI and gameplay during battle sequences
    /// </summary>
    public class BattleController : MonoBehaviour
    {
        [Tooltip("Database containing the information needed to play specific battles")] 
        [SerializeField] private BattleDatabase _battleDatabase;
        [Tooltip("Parent transform for the tilemaps used for a battle")]
        [SerializeField] private Transform _mapParent;
        [Tooltip("Cursor used to show the currently selected map tile")]
        [SerializeField] private GameObject _mapCursor;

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

        private Camera _mainCamera;
        private Tilemap _battleMap;
        private InputAction _pointerPressAction;
        private InputAction _pointerPositionAction;

        private void Awake()
        {
            _pointerPressAction = InputSystem.actions.FindAction("Gameplay/PointerPress");
            if (_pointerPressAction == null) Debug.LogError($"Unable to find the pointer press gameplay input action in {nameof(BattleController)}.{nameof(Awake)}!");
            _pointerPositionAction = InputSystem.actions.FindAction("Gameplay/PointerPosition");
            if (_pointerPositionAction == null) Debug.LogError($"Unable to find UI point action in the default default input actions in {nameof(BattleController)}.{nameof(Awake)}!");
        }

        private void Start()
        {
            _mainCamera = Camera.main;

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
            _battleMap = Instantiate(battle.Map, _mapParent);
            if (battle.DeploymentPositions != null && battle.DeploymentPositions.Length > 0)
            {
                Vector2Int firstDeploymentPosition = battle.DeploymentPositions[0];
                Vector3Int gridPosition = new Vector3Int(firstDeploymentPosition.x, firstDeploymentPosition.y, 0);
                SetMapCursorToGridPosition(gridPosition);
            }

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

        private void OnEnable()
        {
            if (_pointerPressAction != null)
            {
                _pointerPressAction.started += HandlePointerPressStarted;
            }
        }

        private void OnDisable()
        {
            if (_pointerPressAction != null)
            {
                _pointerPressAction.started -= HandlePointerPressStarted;
            }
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

        /// <summary>
        /// Handles detecting mouse clicks / touches on the tilemap
        /// </summary>
        private void HandlePointerPressStarted(InputAction.CallbackContext context)
        {
            // Ignore input if the menu is open
            if (_isMenuOpen) return;

            // Checks if we're over a clickable UI element and ignores the click / touch if we are
            if (EventSystem.current.IsPointerOverGameObject()) return;

            if (_pointerPositionAction != null)
            {
                Vector2 screenPosition = _pointerPositionAction.ReadValue<Vector2>();
                Vector2 worldPosition = _mainCamera.ScreenToWorldPoint(screenPosition);
                if (_battleMap != null)
                {
                    Vector3Int gridPosition = _battleMap.WorldToCell(worldPosition);
                    SetMapCursorToGridPosition(gridPosition);
                }
            }
        }

        /// <summary>
        /// Moves the map cursor so that it is highlighting the specified grid position on the tile map
        /// </summary>
        /// <param name="gridPosition"></param>
        private void SetMapCursorToGridPosition(Vector3Int gridPosition)
        {
            if (_mapCursor != null)
            {
                _mapCursor.transform.localPosition = new Vector3(gridPosition.x, gridPosition.y, gridPosition.z);
            }
        }
    }
}