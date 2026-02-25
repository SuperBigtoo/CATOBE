using Assets.Scripts.Entities;
using System.Collections.Generic;
using UnityEngine;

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
        }

        public bool IsInWaitlist(CharacterBase mob)
        {
            return _waitlistMobs.Contains(mob);
        }

        public void AddToWaitlist(CharacterBase mob)
        {
            if (!IsInWaitlist(mob))
                _waitlistMobs.Add(mob);
        }

        public void RemoveFromWaitlist(CharacterBase mob)
        {
            if (IsInWaitlist(mob))
                _waitlistMobs.Remove(mob);
        }

        public void ClearWaitlist()
        {
            _waitlistMobs.Clear();
        }

        public void DisableMob(CharacterBase mob)
        {
            mob.gameObject.SetActive(false);
        }
    }
}
