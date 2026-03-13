using Assets.Scripts.Entities;
using Assets.Scripts.Services;
using System.Collections.Generic;
using UnityEngine;
using Logger = Assets.Scripts.Services.Logger;

namespace Assets.Scripts.Systems.Spawners
{
    [RequireComponent(typeof(Logger))]
    public class SpawnerManager : MonoBehaviour
    {
        [SerializeField, Header("Debugging")]
        private Logger _logger;

        [SerializeField]
        private List<MobSpawner> _mobSpawnerList = new();
        public List<MobSpawner> MobSpawnerList { get => _mobSpawnerList; private set => _mobSpawnerList = value; }

        [SerializeField]
        private List<CharacterBase> _waitlistMobs = new();
        public List<CharacterBase> WaitlistMobs { get => _waitlistMobs; private set => _waitlistMobs = value; }

        // Fast O(1) lookup set kept in sync with the serialized list
        private HashSet<CharacterBase> _waitlistSet = new();

        public static SpawnerManager Instance { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple SpawnerManager instances detected. Destroying duplicate.");
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _logger = GetComponent<Logger>();

            // Sync the HashSet with any editor-assigned entries
            _waitlistSet = new HashSet<CharacterBase>(_waitlistMobs);
        }

        public void InitializeSpawners()
        {
            foreach (var spawner in _mobSpawnerList)
            {
                spawner.Initialize();
            }
            _logger.Log("All spawners initialized.", this);
        }

        public bool IsInWaitlist(CharacterBase mob)
        {
            return _waitlistSet.Contains(mob);
        }

        public void AddToWaitlist(CharacterBase mob)
        {
            if (_waitlistSet.Add(mob))
            {
                UtilsClass.SetActiveEntityBase(mob, false);
                _waitlistMobs.Add(mob);
            }
        }

        public void RemoveFromWaitlist(CharacterBase mob)
        {
            if (_waitlistSet.Remove(mob))
            {
                UtilsClass.SetActiveEntityBase(mob, true);
                _waitlistMobs.Remove(mob);
            }
        }

        public void ClearWaitlist()
        {
            _waitlistMobs.Clear();
            _waitlistSet.Clear();
        }
    }
}
