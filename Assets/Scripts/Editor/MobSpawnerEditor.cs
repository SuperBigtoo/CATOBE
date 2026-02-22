using UnityEngine;
using UnityEditor;
using Assets.Scripts.Systems.Spawners;

namespace Assets.Scripts.Editor
{
    [CustomEditor(typeof(MobSpawner))]
    public class MobSpawnerEditor : UnityEditor.Editor
    {
        private SerializedProperty _mobSpawningTable;

        void OnEnable()
        {
            _mobSpawningTable = serializedObject.FindProperty("_mobSpawningTable");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // Draw the array header with size control
            EditorGUILayout.PropertyField(_mobSpawningTable, new GUIContent("Mob Spawning Table"), false);

            if (_mobSpawningTable.isExpanded)
            {
                EditorGUI.indentLevel++;

                // Array size field
                _mobSpawningTable.arraySize = EditorGUILayout.IntField("Size", _mobSpawningTable.arraySize);

                for (int i = 0; i < _mobSpawningTable.arraySize; i++)
                {
                    var element = _mobSpawningTable.GetArrayElementAtIndex(i);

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