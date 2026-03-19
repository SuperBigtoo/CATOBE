using Assets.Scripts.Entities;
using Assets.Scripts.Services;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Assets.Scripts.Systems.Spawners
{
    public class SpawnerManager : MonoBehaviour
    {
        [SerializeField]
        private List<MobSpawner> _mobSpawnerList = new();
        public List<MobSpawner> MobSpawnerList { get => _mobSpawnerList; private set => _mobSpawnerList = value; }

        [SerializeField]
        private List<CharacterBase> _waitlistMobs = new();
        public List<CharacterBase> WaitlistMobs { get => _waitlistMobs; private set => _waitlistMobs = value; }

        // Fast O(1) lookup set kept in sync with the serialized list
        private HashSet<CharacterBase> _waitlistSet = new();

        // DI logger reference
        private ILoggerService _logger;

        void Awake()
        {
            // Sync the HashSet with any editor-assigned entries
            _waitlistSet = new HashSet<CharacterBase>(_waitlistMobs);
        }

        [Inject]
        public void Construct(ILoggerService logger, IObjectResolver resolver)
        {
            _logger = logger;

            // Ensure all mob spawners get their dependencies injected 
            // since they weren't explicitly registered in the scope.
            foreach (var spawner in _mobSpawnerList)
            {
                if (spawner != null)
                {
                    resolver.Inject(spawner);
                }
            }
        }

        public void InitializeSpawners()
        {
            foreach (var spawner in _mobSpawnerList)
            {
                spawner.Initialize();
            }
            _logger.Log(LoggerType.System, "All spawners initialized.", context: this);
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
