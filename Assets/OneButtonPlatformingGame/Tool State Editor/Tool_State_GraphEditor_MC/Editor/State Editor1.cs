using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using Unity.VisualScripting;
using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;

public class StateEditor1Window : EditorWindow
{
    private PlayerStateData[] stateDatas;
    private bool[] buttonsStates;
    
    private PlayerStateData currentEditableState;
    //variables extraites de currentEditableState
    private StateTimers stateTimer;
    private float maxHeight;
    List<float> xSpeeds = new List<float>();
    List<float> ySpeeds = new List<float>();
    private bool xRelative;
    private bool yRelative;

    List<float> trajectorySlidersValues = new List<float>();
    List<float> trajectorySlidersOffsets = new List<float>();

    SerializedObject so;

    [MenuItem("Tools/State Editor 1")]
    private static void ShowWindow()
    {
        var window = GetWindow<StateEditor1Window>("State Editor");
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
        //buttonsStates = new bool[stateDatas.Length];
        so = new SerializedObject(currentEditableState);
        InitializeValues();
    }

    #region Refresh

    private void OnSelectionChange()
    {
        Repaint();
    }

    private void OnHierarchyChange()
    {
        Repaint();
    }

    private void OnInspectorUpdate()
    {
        Repaint();
    }

    #endregion

    private void OnGUI()
    {
        if (stateDatas.Length == 0)
        {
            EditorGUILayout.HelpBox("There are no states to edit.", MessageType.Info);
            return;
        }

        //Met à jour les boutons en haut de la fenêtre, pour changer de state à éditer
        StatesBarRefresh();

        so.Update();

        EditorGUILayout.BeginVertical();
        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.BeginVertical(GUILayout.Width(325));

        EditorGUILayout.Space(10);

        #region Fields des frames

        GUILayout.Label("Frames", EditorStyles.boldLabel);

        EditorGUILayout.Space(20);

        EditorGUILayout.PropertyField(so.FindProperty("framesDatas.anticipation"), new GUIContent("Anticipation"));
        EditorGUILayout.PropertyField(so.FindProperty("framesDatas.execution"), new GUIContent("Execution"));
        EditorGUILayout.PropertyField(so.FindProperty("framesDatas.recovery"), new GUIContent("Recovery"));
        int nbOfFrames = so.FindProperty("framesDatas.anticipation").intValue +
                         so.FindProperty("framesDatas.execution").intValue +
                         so.FindProperty("framesDatas.recovery").intValue;

        NumberOfSlidersAdjustement(nbOfFrames);

        #endregion

        EditorGUILayout.Space(20);

        #region Autres fields et initialisation des dividers

        GUILayout.Label("Other Parameters", EditorStyles.boldLabel);

        EditorGUILayout.Space(20);

        EditorGUILayout.PropertyField(so.FindProperty("maxHeightThreshold"), new GUIContent("Max Height"));

        float dividerHeight = 100f / so.FindProperty("maxHeightThreshold").floatValue;
        float dividerX = 100f / so.FindProperty("maxXSpeedThreshold").floatValue;
        float dividerY = 100f / so.FindProperty("maxYSpeedThreshold").floatValue;

        #endregion

        EditorGUILayout.Space(20);

        ApplyButton();

        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(GUILayout.Width(15));
        EditorGUILayout.Space(1);
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(GUILayout.Width(300));

        EditorGUILayout.Space(10);

        GUILayout.Label("   Trajectory", EditorStyles.boldLabel);

        EditorGUILayout.Space(230);

        Vector2Int graphOrigin = new Vector2Int(370, 165);
        int graphHeight = 100;
        int graphBaseSpacing = 20;
        DrawTrajectoryGraph(so, graphOrigin, graphHeight, graphBaseSpacing, nbOfFrames, new[] { dividerHeight });

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        EditorGUILayout.EndVertical();

        so.ApplyModifiedProperties();
    }

    private void NumberOfSlidersAdjustement(int nbOfFrames)
    {
        AdjustListSize(trajectorySlidersValues, nbOfFrames + 1);
        AdjustListSize(xSpeeds, nbOfFrames);
        AdjustListSize(ySpeeds, nbOfFrames);
    }

    private void AdjustListSize(List<float> list, int newLength)
    {
        if (list.Count != newLength)
        {
            while (list.Count != newLength)
            {
                if (list.Count < newLength)
                {
                    list.Add(0);
                }
                else
                {
                    list.RemoveAt(newLength);
                }
            }
        }
    }

    private void DrawTrajectoryGraph(SerializedObject so, Vector2Int origin, int height, int baseSpacing,
        int nbOfFrames, float[] dividers = null)
    {
        #region Draw Visual Graph

        Handles.BeginGUI();

        //fond noir
        Handles.color = Color.white;
        Handles.DrawSolidRectangleWithOutline(
            new Rect(origin.x - 15, origin.y - height, baseSpacing * (nbOfFrames + 1) + 10, height * 2), Color.black,
            Color.beige);

        Handles.color = Color.red;
        //abscisses
        Handles.DrawLine(new Vector3(origin.x - 15, origin.y, 0),
            new Vector3(origin.x - 5 + baseSpacing * (nbOfFrames + 1), origin.y, 0));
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
            Vector3 originPos = new Vector3(origin.x + baseSpacing * i, origin.y - trajectorySlidersValues[i]);
            Vector3 destinationPos =
                new Vector3(origin.x + baseSpacing * (i + 1), origin.y - trajectorySlidersValues[i + 1]);
            Handles.DrawSolidDisc(originPos, Vector3.forward, 2);
            Handles.DrawSolidDisc(destinationPos, Vector3.forward, 2);
            Handles.DrawLine(originPos, destinationPos);
        }

        Handles.EndGUI();

        #endregion

        #region Draw Sliders

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.Space(18);

        for (int i = 0; i < nbOfFrames + 1; i++)
        { 
            trajectorySlidersValues[i] =
                GUI.VerticalSlider(new Rect(origin.x - 5 + i * baseSpacing, origin.y - height, 10, height * 2),
                    (int)trajectorySlidersValues[i], 100.0f, -100.0f, GUIStyle.none, GUIStyle.none);
           
            
            float realHeightValue = trajectorySlidersValues[i] / dividers[0];
            GUIStyle style = new GUIStyle(GUI.skin.textField);
            style.fontSize = 8;
            style.alignment = TextAnchor.MiddleCenter;
            EditorGUILayout.FloatField(realHeightValue, style, GUILayout.Width(17), GUILayout.Height(12));

            if (i <= 0) continue;

            //ySpeeds[i - 1] = (trajectorySlidersValues[i] - trajectorySlidersValues[i - 1]) / 2f;
        }

        EditorGUILayout.EndHorizontal();

        #endregion
    }

    private void ApplyButton()
    {
        if (GUILayout.Button("Apply Changes"))
        {
            currentEditableState.framesDatas.anticipation = stateTimer.anticipation;
            currentEditableState.framesDatas.execution = stateTimer.execution;
            currentEditableState.framesDatas.recovery = stateTimer.recovery;
            currentEditableState.maxHeightThreshold = maxHeight;

            currentEditableState.xSpeedEachFrame = xSpeeds;
            currentEditableState.ySpeedEachFrame = ySpeeds;
            currentEditableState.xSpeedIsRelative = xRelative;
            currentEditableState.ySpeedIsRelative = yRelative;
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

            if (GUILayout.Button(stateDatas[i].name, style, GUILayout.Height(20), GUILayout.Width(100)))
            {
                currentEditableState = stateDatas[i];
                so = new SerializedObject(currentEditableState);

                InitializeValues();
            }
        }

        EditorGUILayout.EndHorizontal();
    }

    private void InitializeValues()
    {
        stateTimer = currentEditableState.framesDatas;
        maxHeight = currentEditableState.maxHeightThreshold;
        xSpeeds = new List<float>(currentEditableState.xSpeedEachFrame);
        ySpeeds = new List<float>(currentEditableState.ySpeedEachFrame);
        xRelative = currentEditableState.xSpeedIsRelative;
        yRelative = currentEditableState.ySpeedIsRelative;
        
        AdjustListSize(trajectorySlidersValues, stateTimer.TotalTime() + 1);
        AdjustListSize(trajectorySlidersOffsets, stateTimer.TotalTime() + 1);

        for (int i = 0; i <= stateTimer.TotalTime(); i++)
        {
            if (i == 0)
            {
                trajectorySlidersValues[i] = 0;
                trajectorySlidersOffsets[i] = 0;
                continue;
            }

            //trajectorySlidersValues[i] = trajectorySlidersValues[i - 1] + ySpeeds[i - 1] * mult;
            //trajectorySlidersOffsets[i] = 20 + xSpeeds[i - 1] * autreMult;
        }
    }

    private void LoadAllAssetsOfType<T>(out T[] assets) where T : Object
    {
        string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);
        assets = new T[guids.Length];

        for (int i = 0; i < guids.Length; i++)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
            assets[i] = AssetDatabase.LoadAssetAtPath<T>(assetPath);
        }
    }
}