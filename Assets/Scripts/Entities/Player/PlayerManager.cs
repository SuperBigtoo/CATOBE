using Assets.Scripts.PropertyDrawers;
using Assets.Scripts.Systems;
using UnityEngine;
using UnityEngine.InputSystem;
using Logger = Assets.Scripts.Services.Logger;

namespace Assets.Scripts.Entities.Player
{
    [RequireComponent(typeof(Logger))]
    public class PlayerManager : MonoBehaviour
    {
        [SerializeField, Header("Debugging")]
        private Logger _logger;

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
        private Camera _mainCamera;
        public EntityBase SelectedTarget { get => _selectedEntity; private set => _selectedEntity = value; }

        public static PlayerManager Instance { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple instances of PlayerManager detected. Destroying the new one.");
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
            Instance = this;

            // Cache the Logger component
            _logger = GetComponent<Logger>();

            // Load the GameInputReaderSO asset
            LoadGameInputReader();

            // Cache the main camera reference
            if (_mainCamera == null)
                _mainCamera = Camera.main;
        }

        public void InitializePlayer()
        {
            // Check if the player character already exists in the scene
            if (_playerCharacter != null)
            {
                _logger.Log("Player character already exists. Moving to spawn point.", this);
                _playerCharacter.EntityRigidbody.MovePosition(_playerSpawnPoint);
                return;
            }

            // Spawn the player character at the specified spawn point
            _playerCharacter = Instantiate(_playerPrefab, _playerSpawnPoint, Quaternion.identity);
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
            _inputReader = _inputReader != null ? _inputReader : Resources.Load<GameInputReaderSO>("AssetsSO/InputReaderSO");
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
                        _logger.Log($"Selected target: {entity.EntityName}", this);
                        return true;
                    }
                }
            }

            // Clicked on empty space — deselect
            _selectedEntity = null;
            _logger.Log("Target deselected.", this);
            return false;
        }
    }
}
