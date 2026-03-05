using UnityEngine;
using UnityEditor;
using Assets.Scripts.Systems.Spawners;
using System.Collections.Generic;

namespace Assets.Scripts.Editor
{
    [CustomEditor(typeof(SpawnerManager))]
    public class SpawnerManagerEditor : UnityEditor.Editor
    {
        private SerializedProperty _logger;
        private SerializedProperty _mobSpawnerList;
        private SerializedProperty _waitlistMobs;
        private bool _showSpawnerElements = true;
        private bool _showMobDataElements = true;

        // Reusable GUIContent to avoid per-frame allocations
        private readonly GUIContent _tempContent = new();

        // Cached SerializedObjects keyed by their target to avoid re-creation
        private readonly Dictionary<Object, SerializedObject> _soCache = new();

        void OnEnable()
        {
            _logger = serializedObject.FindProperty("_logger");
            _mobSpawnerList = serializedObject.FindProperty("_mobSpawnerList");
            _waitlistMobs = serializedObject.FindProperty("_waitlistMobs");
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

            var manager = (SpawnerManager)target;

            EditorGUILayout.PropertyField(_logger, TempLabel("Logger"));
            EditorGUILayout.PropertyField(_mobSpawnerList, TempLabel("Mob Spawners"), false);

            if (_mobSpawnerList.isExpanded)
            {
                EditorGUI.indentLevel++;

                _showSpawnerElements = EditorGUILayout.Foldout(_showSpawnerElements, $"Size   {_mobSpawnerList.arraySize}", true);

                if (_showSpawnerElements)
                {
                    for (int i = 0; i < _mobSpawnerList.arraySize; i++)
                    {
                        var element = _mobSpawnerList.GetArrayElementAtIndex(i);

                        EditorGUILayout.BeginVertical("box");
                        EditorGUILayout.BeginHorizontal();

                        EditorGUILayout.PropertyField(element, TempLabel($"Spawner [{i}]"));

                        if (GUILayout.Button("X", GUILayout.Width(25)))
                        {
                            if (element.objectReferenceValue != null)
                            {
                                _soCache.Remove(element.objectReferenceValue);
                                Undo.DestroyObjectImmediate(element.objectReferenceValue);
                            }
                            _mobSpawnerList.DeleteArrayElementAtIndex(i);
                            serializedObject.ApplyModifiedProperties();
                            GUIUtility.ExitGUI();
                            return;
                        }
                        EditorGUILayout.EndHorizontal();

                        if (element.objectReferenceValue != null)
                        {
                            var spawnerSO = GetCachedSO(element.objectReferenceValue);
                            spawnerSO.Update();

                            var spawnerNameProp = spawnerSO.FindProperty("_spawnerName");
                            var spawnerIdProp = spawnerSO.FindProperty("_spawnerId");
                            var mobSpawningList = spawnerSO.FindProperty(MobSpawner.MobSpawningFieldName);

                            EditorGUI.indentLevel++;

                            EditorGUILayout.PropertyField(spawnerNameProp, TempLabel("Spawner Name"));
                            EditorGUILayout.PropertyField(spawnerIdProp, TempLabel("Spawner ID"));
                            EditorGUILayout.PropertyField(mobSpawningList, TempLabel("Mob Spawning List"));

                            if (mobSpawningList.objectReferenceValue != null)
                            {
                                var listSO = GetCachedSO(mobSpawningList.objectReferenceValue);
                                listSO.Update();

                                var mobSpawnDatas = listSO.FindProperty("_mobSpawnDatas");

                                if (mobSpawnDatas != null)
                                {
                                    mobSpawnDatas.arraySize = EditorGUILayout.IntField("Size", mobSpawnDatas.arraySize);

                                    _showMobDataElements = EditorGUILayout.Foldout(
                                        _showMobDataElements, "Mob List", true);

                                    if (_showMobDataElements)
                                    {
                                        EditorGUI.indentLevel++;

                                        for (int j = 0; j < mobSpawnDatas.arraySize; j++)
                                        {
                                            var mobElement = mobSpawnDatas.GetArrayElementAtIndex(j);

                                            EditorGUILayout.BeginVertical("box");
                                            EditorGUILayout.PropertyField(mobElement, TempLabel($"Mob [{j}]"));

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

                            EditorGUI.indentLevel--;
                            spawnerSO.ApplyModifiedProperties();
                        }

                        EditorGUILayout.EndVertical();
                    }
                }

                EditorGUILayout.Space(5);

                if (GUILayout.Button("+ Add Mob Spawner"))
                {
                    var newSpawner = Undo.AddComponent<MobSpawner>(manager.gameObject);

                    int newIndex = _mobSpawnerList.arraySize;
                    _mobSpawnerList.InsertArrayElementAtIndex(newIndex);
                    _mobSpawnerList.GetArrayElementAtIndex(newIndex).objectReferenceValue = newSpawner;

                    serializedObject.ApplyModifiedProperties();
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.PropertyField(_waitlistMobs, TempLabel("Waitlist Mobs"), true);

            serializedObject.ApplyModifiedProperties();
        }
    }
}