using Assets.Scripts.PropertyDrawers;
using Assets.Scripts.Services;
using Assets.Scripts.Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using VContainer.Unity;

namespace Assets.Scripts.Entities.Player
{
    public class PlayerManager : MonoBehaviour
    {
        [SerializeField, ReadOnly, Header("Player Object")]
        private PlayerCharacter _playerCharacter;
        [SerializeField]
        private PlayerCharacter _playerPrefab;
        [SerializeField]
        private Vector3 _playerSpawnPoint;

        public PlayerCharacter PlayerCharacter
        {
            get
            {
                if (_playerCharacter == null)
                    _playerCharacter = FindFirstObjectByType<PlayerCharacter>();

                return _playerCharacter;
            }
        }

        [SerializeField, ReadOnly, Header("Input Object")]
        private GameInputReaderSO _inputReader;

        public GameInputReaderSO InputReader
        {
            get
            {
                if (_inputReader == null)
                    LoadGameInputReader();
                return _inputReader;
            }
        }

        [Header("Entity Target Selector")]
        [SerializeField]
        private LayerMask _selectableLayerMask;
        [SerializeField, ReadOnly]
        private EntityBase _selectedEntity;
        public EntityBase SelectedTarget { get => _selectedEntity; private set => _selectedEntity = value; }

        // DI injected reference
        private IObjectResolver _objectResolver;
        private ILoggerService _logger;
        private Camera _mainCamera;

        void Awake()
        {
            // Load the GameInputReaderSO asset
            LoadGameInputReader();
        }

        void OnDisable()
        {
            DisableGameInputReader();
        }

        [Inject]
        public void Construct(IObjectResolver objectResolver, ILoggerService logger, Camera mainCamera)
        {
            _objectResolver = objectResolver;
            _logger = logger;
            _mainCamera = mainCamera;
        }

        public void InitializePlayer()
        {
            // Check if the player character already exists in the scene
            if (_playerCharacter != null)
            {
                _logger.Log(LoggerType.System, "Player character already exists. Moving to spawn point.", this);
                _playerCharacter.EntityRigidbody.MovePosition(_playerSpawnPoint);
                return;
            }

            // Spawn the player character at the specified spawn point
            _playerCharacter = _objectResolver.Instantiate(_playerPrefab, _playerSpawnPoint, Quaternion.identity);
        }

        public void RegisterPlayer(PlayerCharacter playerCharacter)
        {
            _playerCharacter = playerCharacter;
        }

        public void UnregisterPlayer(PlayerCharacter playerCharacter)
        {
            if (_playerCharacter == playerCharacter)
                _playerCharacter = null;
        }

        #region Input Reader Methods
        private void LoadGameInputReader()
        {
            _inputReader = _inputReader != null ? _inputReader : UtilsClass.LoadResource<GameInputReaderSO>("AssetsSO/InputReaderSO");
        }

        public void EnableGameInputReader()
        {
            _inputReader.EnableInput();
        }

        public void DisableGameInputReader()
        {
            _inputReader.DisableInput();
        }
        #endregion

        public bool TrySelectTargetEntity()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            // Convert mouse screen position to world position
            Vector2 worldPoint = _mainCamera.ScreenToWorldPoint(mousePosition);

            // Get all colliders at the click point, filtered by layer
            Collider2D[] hits = Physics2D.OverlapPointAll(worldPoint, _selectableLayerMask);

            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<EntityBase>(out var entity))
                {
                    // Only select if we clicked on the entity's HitBoxCollider
                    if (hit == entity.HitBoxCollider)
                    {
                        _selectedEntity = entity;
                        _logger.Log(LoggerType.System, $"Selected target: {entity.EntityName}", this);
                        return true;
                    }
                }
            }

            // Clicked on empty space — deselect
            _selectedEntity = null;
            _logger.Log(LoggerType.System, "Target deselected.", this);
            return false;
        }
    }
}
