using Assets.Scripts.ScriptableObjects;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace Assets.Scripts.Editor
{
    [CustomEditor(typeof(MobSpawnDataListSO))]
    public class MobSpawnDataListSOEditor : UnityEditor.Editor
    {
        private SerializedProperty _mobSpawnDatas;
        private bool _showElements = true;

        private readonly GUIContent _tempContent = new();
        private readonly Dictionary<Object, SerializedObject> _soCache = new();

        void OnEnable()
        {
            _mobSpawnDatas = serializedObject.FindProperty("_mobSpawnDatas");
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

            EditorGUILayout.PropertyField(_mobSpawnDatas, TempLabel("Mob Spawn Datas"), false);

            _mobSpawnDatas.arraySize = EditorGUILayout.IntField("Size", _mobSpawnDatas.arraySize);

            _showElements = EditorGUILayout.Foldout(_showElements, "Mob List", true);

            if (_showElements)
            {
                EditorGUI.indentLevel++;

                for (int i = 0; i < _mobSpawnDatas.arraySize; i++)
                {
                    var element = _mobSpawnDatas.GetArrayElementAtIndex(i);

                    EditorGUILayout.BeginVertical("box");
                    EditorGUILayout.PropertyField(element, TempLabel($"Mob Spawn Data [{i}]"));

                    if (element.objectReferenceValue != null)
                    {
                        var so = GetCachedSO(element.objectReferenceValue);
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
