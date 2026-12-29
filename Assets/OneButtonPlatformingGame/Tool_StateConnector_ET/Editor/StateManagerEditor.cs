// using System.Collections.Generic;
// using System.Linq;
// using NUnit.Framework;
// using Unity.GraphToolkit.Editor;
// using Unity.Plastic.Antlr3.Runtime.Misc;
// using UnityEditor;
// using UnityEngine;
// using UnityEngine.UIElements;
// using Graph = UnityEditor.Graphs.Graph;
//
// namespace OneButtonPlatformingGame.Tool_StateConnector_ET.Editor
//
// {
//     //[CustomEditor(typeof(StateManager))]
//     public class StateManagerEditor : UnityEditor.Editor
//     {
//         private Graph graph;
//         public override void OnInspectorGUI()
//         {
//             serializedObject.Update();
//
//             graph=(Graph)EditorGUILayout.ObjectField((Object)graph, typeof(StateGraphEditor),false);
//             
//             DrawField("allStates",true);
//             BakeGraph();
//             
//             serializedObject.ApplyModifiedProperties();
//             serializedObject.Update();
//         }
//         
//         private void DrawField(string name, bool isReadOnly = false)
//         {
//             if (isReadOnly) GUI.enabled = false;
//             EditorGUILayout.PropertyField(serializedObject.FindProperty(name));
//             GUI.enabled = true;
//         }
//         
//         private void BakeGraph()
//         {
//             if (GUILayout.Button("BakeGraph"))
//             {
//                 var dico = ((StateManager)serializedObject.targetObject).allStates;
//                 dico.Clear();
//
//                 var bob = ReadGraphValue(graph);
//             }
//         }
//
//         private KeyValuePair<CumulState, Transition>[] ReadGraphValue(StateGraphEditor sge)
//         {
//             var nodes=sge.GetNodes().ToArray();
//         
//             foreach (var node in nodes)
//             {
//                 if (node.GetType() == typeof(State))
//                 {
//                     var state = (State)node;
//                     List<IPort> list = new List<IPort>();
//                     state.GetOutputPort(0).GetConnectedPorts(list);
//                     
//                     KeyValuePair<CumulState, Transition> r = 
//                         new KeyValuePair<CumulState, Transition>(state._cumulState,
//                             new Transition(,))
//                 }
//             }
//         }
//     }
// }