using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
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
        
        EditorGUILayout.BeginVertical(GUILayout.Width(15));
        EditorGUILayout.Space(1);
        EditorGUILayout.EndVertical();
        
        EditorGUILayout.BeginVertical(GUILayout.Width(300));
        
        EditorGUILayout.Space(20);
        
        GUILayout.Label("   Trajectory", EditorStyles.boldLabel);
        
        EditorGUILayout.Space(230);
        
        Vector2Int graphOrigin = new Vector2Int(345, 185);
        int graphHeight = 100;
        int graphBaseSpacing = 20;
        RefreshSliders(so, graphOrigin, graphHeight, graphBaseSpacing);

        EditorGUILayout.EndVertical();
        
        EditorGUILayout.EndHorizontal();

        so.ApplyModifiedProperties();
    }

    private void RefreshSliders(SerializedObject so, Vector2Int origin, int height, int baseSpacing)
    {
        int nbOfFrames = so.FindProperty("framesDatas.anticipation").intValue +
                         so.FindProperty("framesDatas.execution").intValue +
                         so.FindProperty("framesDatas.recovery").intValue;

        #region Number Of Sliders Adjustement

        if (slidersValues.Count != nbOfFrames + 1)
        {
            while (slidersValues.Count != nbOfFrames + 1)
            {
                if (slidersValues.Count < nbOfFrames + 1)
                {
                    slidersValues.Add(0);
                }
                else
                {
                    slidersValues.RemoveAt(nbOfFrames + 1);
                }
            }
        }

        #endregion
        
        #region Draw Graph

        Handles.BeginGUI();
        
        //fond noir
        Handles.DrawSolidRectangleWithOutline(new Rect(origin.x - 15, origin.y - height, baseSpacing * (nbOfFrames + 1) + 10, height * 2), Color.black, Color.beige);
        
        Handles.color = Color.red;
        //abscisses
        Handles.DrawLine(new Vector3(origin.x - 15, origin.y, 0), new Vector3(origin.x - 5 + baseSpacing * (nbOfFrames + 1), origin.y, 0));
        //ordonnées
        Handles.DrawLine(new Vector3(origin.x, origin.y - height, 0), new Vector3(origin.x, origin.y + height, 0));
        //fin anticipation
        Handles.color = Color.blue;
        float xCoord = origin.x + baseSpacing * so.FindProperty("framesDatas.anticipation").intValue;
        Handles.DrawLine(new Vector3(xCoord, origin.y - height, 0), new Vector3(xCoord, origin.y + height, 0));
        //fin execution
        xCoord += so.FindProperty("framesDatas.execution").intValue * baseSpacing;
        Handles.DrawLine(new Vector3(xCoord, origin.y - height, 0), new Vector3(xCoord, origin.y + height, 0));
        //fin recovery
        Handles.color = Color.red;
        xCoord += so.FindProperty("framesDatas.recovery").intValue * baseSpacing;
        Handles.DrawLine(new Vector3(xCoord, origin.y - height, 0), new Vector3(xCoord, origin.y + height, 0));
        
        //liens entre les points
        Handles.color = Color.green;
        for (int i = 0; i < nbOfFrames; i++)
        {
            Handles.DrawLine(new Vector3(origin.x + baseSpacing * i, origin.y - slidersValues[i]), new Vector3(origin.x + baseSpacing * (i + 1), origin.y - slidersValues[i + 1]));
        }
        Handles.EndGUI();

        #endregion
        
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.Space(18);
        List <float> bufferSlidersValues = slidersValues;
        for (int i = 0; i < nbOfFrames + 1; i++)
        {
            slidersValues[i] = GUI.VerticalSlider(new Rect(origin.x - 5 + i * baseSpacing, origin.y - height, 10, height * 2), (int)slidersValues[i], 100.0f, -100.0f, GUIStyle.none, GUI.skin.verticalSliderThumb);
            GUIStyle style = new GUIStyle(GUI.skin.textField);
            style.fontSize = 8;
            style.alignment = TextAnchor.MiddleCenter;
            EditorGUILayout.FloatField(slidersValues[i], style, GUILayout.Width(17), GUILayout.Height(12));
            if (slidersValues != bufferSlidersValues)
            {
                //changer les valeurs de vitesse
            }
        }
        EditorGUILayout.EndHorizontal();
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
