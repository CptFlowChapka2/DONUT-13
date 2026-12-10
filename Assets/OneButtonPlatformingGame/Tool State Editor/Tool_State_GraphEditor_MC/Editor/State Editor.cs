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

    List<float> trajectorySlidersValues = new List<float>();
    List<float> xSpeedSlidersValues = new List<float>();
    List<float> realXSpeedValues = new List<float>();
    List<float> ySpeedSlidersValues = new List<float>();
    List<float> realYSpeedValues = new List<float>();

    SerializedObject so;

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
        so = new SerializedObject(currentEditableState);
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

        ApplyButton(so);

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

        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.BeginVertical(GUILayout.Width(300));
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("X Speed                                 ", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(so.FindProperty("xSpeedIsRelative"),
            new GUIContent("Relative To Starting Vector"));
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(230);
        Vector2Int graphOrigin2 = new Vector2Int(20, 445);
        int graphHeight2 = 100;
        int graphBaseSpacing2 = 20;
        DrawXSpeedGraph(so, graphOrigin2, graphHeight2, graphBaseSpacing2, nbOfFrames, new[] { dividerX });
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(GUILayout.Width(20));
        EditorGUILayout.Space(1);
        EditorGUILayout.EndVertical();

        EditorGUILayout.BeginVertical(GUILayout.Width(300));
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Y Speed                                 ", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(so.FindProperty("ySpeedIsRelative"),
            new GUIContent("Relative To Starting Vector"));
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.Space(230);
        Vector2Int graphOrigin3 = new Vector2Int(20 + graphBaseSpacing2 * nbOfFrames + 50, 445);
        int graphHeight3 = 100;
        int graphBaseSpacing3 = 20;
        DrawYSpeedGraph(so, graphOrigin3, graphHeight3, graphBaseSpacing3, nbOfFrames, new[] { dividerY });
        EditorGUILayout.EndVertical();

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();

        so.ApplyModifiedProperties();
    }

    private void NumberOfSlidersAdjustement(int nbOfFrames)
    {
        if (trajectorySlidersValues.Count != nbOfFrames + 1)
        {
            while (trajectorySlidersValues.Count != nbOfFrames + 1)
            {
                if (trajectorySlidersValues.Count < nbOfFrames + 1)
                {
                    trajectorySlidersValues.Add(0);
                }
                else
                {
                    trajectorySlidersValues.RemoveAt(nbOfFrames + 1);
                }
            }
        }

        if (xSpeedSlidersValues.Count != nbOfFrames)
        {
            while (xSpeedSlidersValues.Count != nbOfFrames)
            {
                if (xSpeedSlidersValues.Count < nbOfFrames)
                {
                    xSpeedSlidersValues.Add(0);
                }
                else
                {
                    xSpeedSlidersValues.RemoveAt(nbOfFrames);
                }
            }
        }

        if (ySpeedSlidersValues.Count != nbOfFrames)
        {
            while (ySpeedSlidersValues.Count != nbOfFrames)
            {
                if (ySpeedSlidersValues.Count < nbOfFrames)
                {
                    ySpeedSlidersValues.Add(0);
                }
                else
                {
                    ySpeedSlidersValues.RemoveAt(nbOfFrames);
                }
            }
        }

        if (realXSpeedValues.Count != nbOfFrames)
        {
            while (realXSpeedValues.Count != nbOfFrames)
            {
                if (realXSpeedValues.Count < nbOfFrames)
                {
                    realXSpeedValues.Add(0);
                }
                else
                {
                    realXSpeedValues.RemoveAt(nbOfFrames);
                }
            }
        }

        if (realYSpeedValues.Count != nbOfFrames)
        {
            while (realYSpeedValues.Count != nbOfFrames)
            {
                if (realYSpeedValues.Count < nbOfFrames)
                {
                    realYSpeedValues.Add(0);
                }
                else
                {
                    realYSpeedValues.RemoveAt(nbOfFrames);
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

            ySpeedSlidersValues[i - 1] = (trajectorySlidersValues[i] - trajectorySlidersValues[i - 1]) / 2f;
        }

        EditorGUILayout.EndHorizontal();

        #endregion
    }

    private void DrawXSpeedGraph(SerializedObject so, Vector2Int origin, int height, int baseSpacing, int nbOfFrames,
        float[] dividers = null)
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
        Handles.color = Color.yellow;
        for (int i = 0; i < nbOfFrames; i++)
        {
            Vector3 originPos = new Vector3(origin.x + baseSpacing * i + baseSpacing / 2f,
                origin.y - xSpeedSlidersValues[i]);
            Handles.DrawSolidDisc(originPos, Vector3.forward, 2);
        }

        Handles.EndGUI();

        #endregion

        #region Draw Sliders

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.Space(18);

        for (int i = 0; i < nbOfFrames; i++)
        {
            xSpeedSlidersValues[i] =
                GUI.VerticalSlider(
                    new Rect(origin.x - 5 + i * baseSpacing + baseSpacing / 2f, origin.y - height, 10, height * 2),
                    (int)xSpeedSlidersValues[i], 100.0f, -100.0f, GUIStyle.none, GUIStyle.none);
            realXSpeedValues[i] = xSpeedSlidersValues[i] / dividers[0];
            GUIStyle style = new GUIStyle(GUI.skin.textField);
            style.fontSize = 8;
            style.alignment = TextAnchor.MiddleCenter;
            EditorGUILayout.FloatField(realXSpeedValues[i], style, GUILayout.Width(17), GUILayout.Height(12));
        }

        EditorGUILayout.EndHorizontal();

        #endregion
    }

    private void DrawYSpeedGraph(SerializedObject so, Vector2Int origin, int height, int baseSpacing, int nbOfFrames,
        float[] dividers = null)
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
        Handles.color = Color.yellow;
        for (int i = 0; i < nbOfFrames; i++)
        {
            Vector3 originPos = new Vector3(origin.x + baseSpacing * i + baseSpacing / 2f,
                origin.y - ySpeedSlidersValues[i]);
            Handles.DrawSolidDisc(originPos, Vector3.forward, 2);
        }

        Handles.EndGUI();

        #endregion

        #region Draw Sliders

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.Space(10);

        for (int i = 0; i < nbOfFrames; i++)
        {
            ySpeedSlidersValues[i] =
                GUI.VerticalSlider(
                    new Rect(origin.x - 5 + i * baseSpacing + baseSpacing / 2f, origin.y - height, 10, height * 2),
                    (int)ySpeedSlidersValues[i], 100.0f, -100.0f, GUIStyle.none, GUIStyle.none);
            realYSpeedValues[i] = ySpeedSlidersValues[i] / dividers[0];
            GUIStyle style = new GUIStyle(GUI.skin.textField);
            style.fontSize = 8;
            style.alignment = TextAnchor.MiddleCenter;
            EditorGUILayout.FloatField(realYSpeedValues[i], style, GUILayout.Width(17), GUILayout.Height(12));

            trajectorySlidersValues[i + 1] = trajectorySlidersValues[i] + 2 * ySpeedSlidersValues[i];
        }

        EditorGUILayout.EndHorizontal();

        #endregion
    }

    private void ApplyButton(SerializedObject so)
    {
        if (GUILayout.Button("Apply Changes"))
        {
            currentEditableState.framesDatas.anticipation = so.FindProperty("framesDatas.anticipation").intValue;
            currentEditableState.framesDatas.execution = so.FindProperty("framesDatas.execution").intValue;
            currentEditableState.framesDatas.recovery = so.FindProperty("framesDatas.recovery").intValue;
            currentEditableState.maxHeightThreshold = so.FindProperty("maxHeightThreshold").floatValue;
            currentEditableState.maxXSpeedThreshold = so.FindProperty("maxXSpeedThreshold").floatValue;
            currentEditableState.maxYSpeedThreshold = so.FindProperty("maxYSpeedThreshold").floatValue;

            currentEditableState.xSpeedEachFrame = realXSpeedValues;
            currentEditableState.ySpeedEachFrame = realYSpeedValues;
            currentEditableState.xSpeedIsRelative = so.FindProperty("xSpeedIsRelative").boolValue;
            currentEditableState.ySpeedIsRelative = so.FindProperty("ySpeedIsRelative").boolValue;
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

                realXSpeedValues = new List<float>(((PlayerStateData)so.targetObject).xSpeedEachFrame);
                realYSpeedValues = new List<float>(((PlayerStateData)so.targetObject).ySpeedEachFrame);

                xSpeedSlidersValues = new List<float>(realXSpeedValues);
                ySpeedSlidersValues = new List<float>(realYSpeedValues);
                for (int j = 0; j < xSpeedSlidersValues.Count; j++)
                {
                    xSpeedSlidersValues[j] *= 100f / so.FindProperty("maxXSpeedThreshold").floatValue;
                    ySpeedSlidersValues[j] *= 100f / so.FindProperty("maxYSpeedThreshold").floatValue;
                }

                int nbOfFrames = so.FindProperty("framesDatas.anticipation").intValue +
                                 so.FindProperty("framesDatas.execution").intValue +
                                 so.FindProperty("framesDatas.recovery").intValue;

                while (trajectorySlidersValues.Count != nbOfFrames + 1)
                {
                    if (trajectorySlidersValues.Count > nbOfFrames + 1)
                    {
                        trajectorySlidersValues.RemoveAt(nbOfFrames + 1);
                    }
                    else
                    {
                        trajectorySlidersValues.Add(0);
                    }
                }

                for (int j = 0; j < trajectorySlidersValues.Count; j++)
                {
                    if (j == 0)
                    {
                        trajectorySlidersValues[j] = 0;
                        continue;
                    }

                    trajectorySlidersValues[j] = trajectorySlidersValues[j - 1] + ySpeedSlidersValues[j - 1] * 2;
                }

                //* 100f / so.FindProperty("maxXSpeedThreshold").floatValue
            }
        }

        EditorGUILayout.EndHorizontal();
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