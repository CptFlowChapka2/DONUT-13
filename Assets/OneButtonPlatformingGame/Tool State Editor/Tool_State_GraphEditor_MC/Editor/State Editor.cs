using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

public class StateEditorWindow : EditorWindow
{
    private PlayerStateData[] stateDatas;
    private PlayerStateData currentEditableState;
    private bool[] buttonsStates;
    
    List<float> slidersValues = new List<float>();

    [MenuItem("Tools/State Editor")]
    private static void ShowWindow()
    {
        var window = GetWindow<StateEditorWindow>("State Editor");
        window.minSize = new Vector2(900, 600);
    }

    private void OnEnable()
    {
        LoadAllAssetsOfType<PlayerStateData>(out stateDatas);
        List<PlayerStateData> bufferList = new List<PlayerStateData>();
        for (int i = 0; i < stateDatas.Length; i++)
        {
            if (stateDatas[i].framesDatas.execution >= 0)
            {
                bufferList.Add(stateDatas[i]);
            }
        }
        
        stateDatas = bufferList.ToArray();
        currentEditableState = stateDatas[0];
        buttonsStates = new bool[stateDatas.Length];
    }
    
    #region Refresh

    private void OnSelectionChange() { Repaint(); }

    private void OnHierarchyChange() { Repaint(); }

    private void OnInspectorUpdate() { Repaint(); }

    #endregion

    private void OnGUI()
    {
        if (stateDatas.Length == 0)
        {
            EditorGUILayout.HelpBox("There are no states to edit.", MessageType.Info);
            return;
        }

        StatesBarRefresh();
        
        SerializedObject so = new SerializedObject(currentEditableState);
        so.Update();
        
        EditorGUILayout.BeginHorizontal();
        
        EditorGUILayout.BeginVertical(GUILayout.Width(300));
        
        EditorGUILayout.Space(20);
        
        GUILayout.Label("Frames", EditorStyles.boldLabel);
        
        EditorGUILayout.Space(20);
        
        EditorGUILayout.PropertyField(so.FindProperty("framesDatas.anticipation"), new GUIContent("Anticipation"));
        EditorGUILayout.PropertyField(so.FindProperty("framesDatas.execution"), new GUIContent("Execution"));
        EditorGUILayout.PropertyField(so.FindProperty("framesDatas.recovery"), new GUIContent("Recovery"));
        
        EditorGUILayout.Space(20);

        ApplyButton(so);
        
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.BeginVertical(GUILayout.Width(300));
        
        EditorGUILayout.Space(20);
        
        GUILayout.Label("Trajectory", EditorStyles.boldLabel);
        
        EditorGUILayout.Space(20);
        
        RefreshSliders(so);

        EditorGUILayout.EndVertical();
        
        EditorGUILayout.EndHorizontal();

        so.ApplyModifiedProperties();
    }

    private void RefreshSliders(SerializedObject so)
    {
        int nbOfFrames = so.FindProperty("framesDatas.anticipation").intValue +
                         so.FindProperty("framesDatas.execution").intValue +
                         so.FindProperty("framesDatas.recovery").intValue;
        
        if (slidersValues.Count != nbOfFrames)
        {
            while (slidersValues.Count != nbOfFrames)
            {
                if (slidersValues.Count < nbOfFrames)
                {
                    slidersValues.Add(0);
                }
                else
                {
                    slidersValues.RemoveAt(nbOfFrames);
                }
            }
        }

        List <float> bufferSlidersValues = slidersValues;
        for (int i = 0; i < nbOfFrames; i++)
        {
            slidersValues[i] = GUI.VerticalSlider(new Rect(325 + i*20, 85, 10, 200), slidersValues[i], 100.0f, -100.0f);
            if (slidersValues != bufferSlidersValues)
            {
                Debug.Log("on change slider values");
                //changer les valeurs de vitesse
            }
        }
        
        Handles.BeginGUI();
        Handles.color = Color.red;
        Handles.DrawLine(new Vector3(315, 185, 0), new Vector3(325 + 20 * nbOfFrames, 185, 0));
        Handles.EndGUI();
    }

    private void ApplyButton(SerializedObject so)
    {
        if (GUILayout.Button("Apply Changes"))
        {
            currentEditableState.framesDatas.anticipation = so.FindProperty("framesDatas.anticipation").intValue;
            currentEditableState.framesDatas.execution = so.FindProperty("framesDatas.execution").intValue;
            currentEditableState.framesDatas.recovery = so.FindProperty("framesDatas.recovery").intValue;
        }
    }

    private void StatesBarRefresh()
    {
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < stateDatas.Length; i++)
        {
            GUIStyle style = new GUIStyle(GUI.skin.button);
            if (stateDatas[i] == currentEditableState)
            {
                style.fontStyle = FontStyle.Bold;
                style.fontSize = 12;
            }
            else
            {
                style.fontSize = 10;
            }
            
            if (GUILayout.Button(stateDatas[i].name, style,GUILayout.Height(20), GUILayout.Width(100)))
            {
                currentEditableState = stateDatas[i];
            }
        }
        EditorGUILayout.EndHorizontal();
    }

    private void LoadAllAssetsOfType<T>(out T[] assets) where T : Object
    {
        string[] guids = AssetDatabase.FindAssets("t:"+typeof(T).Name);
        assets = new T[guids.Length];

        for (int i = 0; i < guids.Length; i++)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
            assets[i] = AssetDatabase.LoadAssetAtPath<T>(assetPath);
        }
    }
    
    public static Component GetSerializedPropertyRootComponent(SerializedProperty property)
    {
        return (Component)property.serializedObject.targetObject;
    }
}
