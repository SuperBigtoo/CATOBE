using Assets.Scripts.Entities;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.ScriptableObjects
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Systems/Spawner/Mob Spawn Data List")]
    public class MobSpawnDataListSO : ScriptableObject
    {
        public int Count => _mobSpawnDatas.Count;

        [SerializeField]
        private List<MobSpawnDataSO> _mobSpawnDatas;
        public List<MobSpawnDataSO> MobSpawnDatas { get => _mobSpawnDatas; private set => _mobSpawnDatas = value; }

        public MobSpawnDataSO GetMobSpawnData(int index)
        {
            if (index < 0 || index >= _mobSpawnDatas.Count)
            {
                Debug.LogError($"Index {index} is out of range for MobSpawnDataListSO.");
                return null;
            }
            return _mobSpawnDatas[index];
        }
    }
}
