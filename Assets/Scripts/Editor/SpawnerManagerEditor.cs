using UnityEngine;
using UnityEditor;
using Assets.Scripts.Systems.Spawners;

namespace Assets.Scripts.Editor
{
    [CustomEditor(typeof(SpawnerManager))]
    public class SpawnerManagerEditor : UnityEditor.Editor
    {
        private SerializedProperty _mobSpawnerList;
        private SerializedProperty _waitlistMobs;
        private bool _showSpawnerElements = true;

        void OnEnable()
        {
            _mobSpawnerList = serializedObject.FindProperty("_mobSpawnerList");
            _waitlistMobs = serializedObject.FindProperty("_waitlistMobs");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var manager = (SpawnerManager)target;

            // Draw the list of mob spawners
            EditorGUILayout.PropertyField(_mobSpawnerList, new GUIContent("Mob Spawners"), false);

            if (_mobSpawnerList.isExpanded)
            {
                EditorGUI.indentLevel++;

                // Foldout toggle in front of Size
                EditorGUILayout.BeginHorizontal();
                _showSpawnerElements = EditorGUILayout.Foldout(_showSpawnerElements, $"Size   {_mobSpawnerList.arraySize}", true);
                EditorGUILayout.EndHorizontal();

                if (_showSpawnerElements)
                {
                    for (int i = 0; i < _mobSpawnerList.arraySize; i++)
                    {
                        var element = _mobSpawnerList.GetArrayElementAtIndex(i);

                        EditorGUILayout.BeginVertical("box");

                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.PropertyField(element, new GUIContent($"Spawner [{i}]"));

                        // Delete button for each element
                        if (GUILayout.Button("X", GUILayout.Width(25)))
                        {
                            // Destroy the MobSpawner component if it exists
                            if (element.objectReferenceValue != null)
                            {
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
                            var spawnerSO = new SerializedObject(element.objectReferenceValue);
                            spawnerSO.Update();

                            // Find the variables inside this MobSpawner
                            var spawnerNameProp = spawnerSO.FindProperty("SpawnerName");
                            var spawnerIdProp = spawnerSO.FindProperty("SpawnerId");
                            var mobSpawningList = spawnerSO.FindProperty(MobSpawner.MobSpawningFieldName);

                            if (mobSpawningList != null)
                            {
                                EditorGUI.indentLevel++;

                                EditorGUILayout.PropertyField(spawnerNameProp, new GUIContent("Spawner Name"));
                                EditorGUILayout.PropertyField(spawnerIdProp, new GUIContent("Spawner ID"));
                                EditorGUILayout.PropertyField(mobSpawningList, new GUIContent("Mob Spawning List"), false);

                                if (mobSpawningList.isExpanded)
                                {
                                    EditorGUI.indentLevel++;

                                    mobSpawningList.arraySize = EditorGUILayout.IntField("Size", mobSpawningList.arraySize);

                                    for (int j = 0; j < mobSpawningList.arraySize; j++)
                                    {
                                        var mobElement = mobSpawningList.GetArrayElementAtIndex(j);

                                        EditorGUILayout.BeginVertical("box");

                                        // Draw the ScriptableObject reference field
                                        EditorGUILayout.PropertyField(mobElement, new GUIContent($"Mob [{j}]"));

                                        // If a MobSpawningSO is assigned, draw its fields inline
                                        if (mobElement.objectReferenceValue != null)
                                        {
                                            var mobDataSO = new SerializedObject(mobElement.objectReferenceValue);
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

                                EditorGUI.indentLevel--;
                            }

                            spawnerSO.ApplyModifiedProperties();
                        }

                        EditorGUILayout.EndVertical();
                    }
                }

                EditorGUILayout.Space(5);

                // Add button to create a new MobSpawner component and add it to the list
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

            // Draw waitlistMob
            EditorGUILayout.PropertyField(_waitlistMobs, new GUIContent("Waitlist Mobs"), true);

            serializedObject.ApplyModifiedProperties();
        }
    }
}