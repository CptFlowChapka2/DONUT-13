using UnityEditor;
using UnityEditor.Graphs;
using UnityEngine;
using UnityEngine.UIElements;

namespace OneButtonPlatformingGame.Tool_StateConnector_ET.Editor

{
    [CustomEditor(typeof(StateManager))]
    public class StateManagerEditor : UnityEditor.Editor
    {
        private Graph graph;
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            graph=(Graph)EditorGUILayout.ObjectField((Object)graph, typeof(StateGraphEditor),false);
            
            DrawField("allStates",true);
            
            
            serializedObject.ApplyModifiedProperties();
        }
        
        private void DrawField(string name, bool isReadOnly = false)
        {
            if (isReadOnly) GUI.enabled = false;
            EditorGUILayout.PropertyField(serializedObject.FindProperty(name));
            GUI.enabled = true;
        }
    }
}