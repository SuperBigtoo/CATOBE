using UnityEngine;
using UnityEditor;
using Assets.Scripts.Systems.Spawners;
using System.Collections.Generic;

namespace Assets.Scripts.Editor
{
    [CustomEditor(typeof(MobSpawner))]
    public class MobSpawnerEditor : UnityEditor.Editor
    {
        private SerializedProperty _mobSpawnDataList;
        private SerializedProperty _spawnerNameProp;
        private SerializedProperty _spawnerIdProp;
        private bool _showElements = true;

        private readonly GUIContent _tempContent = new();
        private readonly Dictionary<Object, SerializedObject> _soCache = new();

        void OnEnable()
        {
            _mobSpawnDataList = serializedObject.FindProperty(MobSpawner.MobSpawningFieldName);
            _spawnerNameProp = serializedObject.FindProperty("_spawnerName");
            _spawnerIdProp = serializedObject.FindProperty("_spawnerId");
            _soCache.Clear();
        }

        void OnDisable()
        {
            foreach (var so in _soCache.Values)
                so.Dispose();
            _soCache.Clear();
        }

        private SerializedObject GetCachedSO(Object obj)
        {
            if (obj == null) return null;
            if (!_soCache.TryGetValue(obj, out var so) || so == null || so.targetObject == null)
            {
                so = new SerializedObject(obj);
                _soCache[obj] = so;
            }
            return so;
        }

        private GUIContent TempLabel(string text)
        {
            _tempContent.text = text;
            _tempContent.tooltip = null;
            _tempContent.image = null;
            return _tempContent;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(_spawnerNameProp, TempLabel("Spawner Name"));
            EditorGUILayout.PropertyField(_spawnerIdProp, TempLabel("Spawner ID"));
            EditorGUILayout.PropertyField(_mobSpawnDataList, TempLabel("Mob Spawn Data List"));

            if (_mobSpawnDataList.objectReferenceValue != null)
            {
                var listSO = GetCachedSO(_mobSpawnDataList.objectReferenceValue);
                listSO.Update();

                var mobSpawnDatas = listSO.FindProperty("_mobSpawnDatas");

                if (mobSpawnDatas != null)
                {
                    mobSpawnDatas.arraySize = EditorGUILayout.IntField("Size", mobSpawnDatas.arraySize);

                    _showElements = EditorGUILayout.Foldout(_showElements, "Mob List", true);

                    if (_showElements)
                    {
                        EditorGUI.indentLevel++;

                        for (int i = 0; i < mobSpawnDatas.arraySize; i++)
                        {
                            var mobElement = mobSpawnDatas.GetArrayElementAtIndex(i);

                            EditorGUILayout.BeginVertical("box");
                            EditorGUILayout.PropertyField(mobElement, TempLabel($"Mob Spawn Data [{i}]"));

                            if (mobElement.objectReferenceValue != null)
                            {
                                var mobDataSO = GetCachedSO(mobElement.objectReferenceValue);
                                mobDataSO.Update();

                                EditorGUI.indentLevel++;

                                var iterator = mobDataSO.GetIterator();
                                iterator.NextVisible(true); // Skip the script field

                                while (iterator.NextVisible(false))
                                {
                                    EditorGUILayout.PropertyField(iterator, true);
                                }

                                EditorGUI.indentLevel--;

                                mobDataSO.ApplyModifiedProperties();
                            }

                            EditorGUILayout.EndVertical();
                        }

                        EditorGUI.indentLevel--;
                    }
                }

                listSO.ApplyModifiedProperties();
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}