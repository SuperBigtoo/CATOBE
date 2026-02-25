using UnityEngine;
using UnityEditor;
using Assets.Scripts.Systems.Spawners;

namespace Assets.Scripts.Editor
{
    [CustomEditor(typeof(MobSpawner))]
    public class MobSpawnerEditor : UnityEditor.Editor
    {
        private SerializedProperty _mobSpawningList;

        void OnEnable()
        {
            _mobSpawningList = serializedObject.FindProperty(MobSpawner.MobSpawningFieldName);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var spawnerNameProp = serializedObject.FindProperty("SpawnerName");
            var spawnerIdProp = serializedObject.FindProperty("SpawnerId");

            // Draw the array header with size control
            EditorGUILayout.PropertyField(spawnerNameProp, new GUIContent("Spawner Name"));
            EditorGUILayout.PropertyField(spawnerIdProp, new GUIContent("Spawner ID"));
            EditorGUILayout.PropertyField(_mobSpawningList, new GUIContent("Mob Spawning List"), false);

            if (_mobSpawningList.isExpanded)
            {
                EditorGUI.indentLevel++;

                // Array size field
                _mobSpawningList.arraySize = EditorGUILayout.IntField("Size", _mobSpawningList.arraySize);

                for (int i = 0; i < _mobSpawningList.arraySize; i++)
                {
                    var element = _mobSpawningList.GetArrayElementAtIndex(i);

                    EditorGUILayout.BeginVertical("box");

                    // Draw the object reference field for the mob data
                    EditorGUILayout.PropertyField(element, new GUIContent($"Mob [{i}]"));

                    // If a ScriptableObject is assigned, draw its properties inline
                    if (element.objectReferenceValue != null)
                    {
                        var so = new SerializedObject(element.objectReferenceValue);
                        so.Update();

                        EditorGUI.indentLevel++;

                        var iterator = so.GetIterator();
                        iterator.NextVisible(true); // Skip the script field

                        while (iterator.NextVisible(false))
                        {
                            EditorGUILayout.PropertyField(iterator, true);
                        }

                        EditorGUI.indentLevel--;

                        so.ApplyModifiedProperties();
                    }

                    EditorGUILayout.EndVertical();
                }

                EditorGUI.indentLevel--;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}