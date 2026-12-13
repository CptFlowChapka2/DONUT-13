using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using AmplifyShaderEditor;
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
    
    List<bool> selectablePoints = new List<bool>();

    [MenuItem("Tools/State Editor")]
    private static void ShowWindow()
    {
        var window = GetWindow<StateEditor1Window>("State Editor");
        window.minSize = new Vector2(900, 620);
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
        //Vérifie si on a bien des states à éditer
        if (stateDatas.Length == 0)
        {
            EditorGUILayout.HelpBox("There are no states to edit.", MessageType.Info);
            return;
        }

        //Met à jour les boutons en haut de la fenêtre, pour changer de state à éditer
        StatesBarRefresh();
        
        //Dessine le visuel du graph (son positionnement est hard codé, mais il n'a pas vocation à bouger de toute façon)
        DrawGraph();

        //Tout le layout avec les fields à compléter
        EditorGUILayout.BeginVertical();
        EditorGUILayout.Space(10);

        #region Timers fields & ApplyButton

        EditorGUILayout.BeginHorizontal();
        
        #region Fields des frames

        GUILayout.Label("Frames     ///", EditorStyles.boldLabel);
        
        GUIStyle style = GUI.skin.textField;
        style.alignment = TextAnchor.MiddleCenter;
        
        EditorGUILayout.LabelField("Anticipation", GUILayout.Width(70));
        stateTimer.anticipation = EditorGUILayout.IntField(stateTimer.anticipation, style, GUILayout.Width(40));
        EditorGUILayout.Space(0.1f);
        EditorGUILayout.LabelField("Execution", GUILayout.Width(58));
        stateTimer.execution = EditorGUILayout.IntField(stateTimer.execution, style, GUILayout.Width(40));
        EditorGUILayout.Space(0.1f);
        EditorGUILayout.LabelField("Recovery", GUILayout.Width(55));
        stateTimer.recovery = EditorGUILayout.IntField(stateTimer.recovery, style, GUILayout.Width(40));

        AdjustLists();
        
        EditorGUILayout.Space(5);
        
        GUILayout.Label("///", EditorStyles.boldLabel);

        #endregion
        
        ApplyButton();
        
        EditorGUILayout.EndHorizontal();

        #endregion
        
        EditorGUILayout.Space(20);
        
        //Crée un buffer pour checker plus précisément les changements de valeur, et avoir plus de contrôle dessus
        List<float> trajectoryBuffer = new List<float>(trajectorySlidersValues);
        
        #region Height & Sliders

        EditorGUILayout.BeginHorizontal();

        #region Draw Sliders

        for (int i = 0; i <= stateTimer.TotalTime(); i++)
        { 
            trajectorySlidersValues[i] =
                GUI.VerticalSlider(new Rect(156 + i * 600f/(float)stateTimer.TotalTime(), 80, 8, 450),
                    (int)trajectorySlidersValues[i], 1000.0f, -1000.0f, GUIStyle.none, GUIStyle.none);
            
            trajectorySlidersValues[i] = Mathf.Clamp(trajectorySlidersValues[i], -1000.0f, 1000.0f);
            
            if (i == 0)
            {
                trajectorySlidersValues[i] = 0;
            }
            
            else if ((int)trajectoryBuffer[i] != (int)trajectorySlidersValues[i])
            {
                float speed = (trajectorySlidersValues[i] - trajectorySlidersValues[i - 1]) * maxHeight / 1000.0f;
                
                //On va dire qu'on accepte jusqu'à 2 chiffres après la virgule
                speed = (int)(100 * speed) / 100f;
                
                ySpeeds[i - 1] = speed;

                if (i < stateTimer.TotalTime())
                {
                    speed = (trajectorySlidersValues[i + 1] - trajectorySlidersValues[i]) * maxHeight / 1000.0f;
                    
                    //On va dire qu'on accepte jusqu'à 2 chiffres après la virgule
                    speed = (int)(100 * speed) / 100f;
                    
                    ySpeeds[i] = speed;
                }
            }
        }

        #endregion
        
        #region Height Field

        float heightBuffer = maxHeight;
        EditorGUILayout.LabelField("Max Height", GUILayout.Width(70));
        maxHeight = EditorGUILayout.FloatField(maxHeight, style, GUILayout.Width(40));
        if ((int)heightBuffer != (int)maxHeight)
        {
            for (int i = 0; i < ySpeeds.Count; i++)
            {
                ySpeeds[i] = ySpeeds[i] * maxHeight / heightBuffer;
            }
        }

        #endregion
        
        EditorGUILayout.EndHorizontal();

        #endregion

        EditorGUILayout.LabelField("Tous les paramètres");
        EditorGUILayout.LabelField("sont pas forcément là.");
        EditorGUILayout.LabelField("Allez voir le component");
        
        EditorGUILayout.Space(140);
        
        //Suite des buffers
        List<float> xSpeedBuffer = new List<float>(xSpeeds);
        List<float> ySpeedBuffer = new List<float>(ySpeeds);

        #region Offset Buttons

        EditorGUILayout.BeginHorizontal();
        OffsetButtons();
        EditorGUILayout.EndHorizontal();

        #endregion
        
        EditorGUILayout.Space(218);

        #region Selection Buttons

        EditorGUILayout.BeginHorizontal();

        #region Surprise

        EditorGUILayout.BeginVertical(GUILayout.Width(145));
        if (GUILayout.Button("", GUIStyle.none))
        {
            Debug.Log("Bravo! Vous avez trouvé le bouton caché!");
        }
        EditorGUILayout.EndVertical();

        #endregion

        #region Individual Buttons

        for (int i = 0; i < stateTimer.TotalTime() + 1; i++)
        {
            //gère approximativement le décalage dû à l'editorGUI de CON
            int approxCorrection = i % 3;
            if (approxCorrection == 0) approxCorrection = 2;
            else approxCorrection = 3;
            
            EditorGUILayout.BeginVertical(GUILayout.Width((600f/(float)stateTimer.TotalTime()) - approxCorrection));

            string text = "X";
            if (selectablePoints[i]) text = "O";
            if (GUILayout.Button(text, GUILayout.Width((600f / (float)stateTimer.TotalTime()) - approxCorrection)))
            {
                selectablePoints[i] = !selectablePoints[i];
            }
            
            EditorGUILayout.EndVertical();
        }

        #endregion

        #region SelectAll Button

        if (GUILayout.Button("Select All", GUI.skin.button))
        {
            for (int i = 0; i < stateTimer.TotalTime() + 1; i++)
            {
                selectablePoints[i] = true;
            }
        }

        #endregion
        
        EditorGUILayout.EndHorizontal();

        #endregion
        
        EditorGUILayout.Space(5);

        #region Speeds

        EditorGUILayout.BeginHorizontal();

        #region Before Graph

        EditorGUILayout.BeginVertical(GUILayout.Width(150));
        EditorGUILayout.BeginHorizontal();
        
        #region Relativity Buttons

        EditorGUILayout.BeginVertical();
        
        RelativeButton(ref xRelative);
        RelativeButton(ref yRelative);
        
        EditorGUILayout.EndVertical();

        #endregion

        #region Labels

        EditorGUILayout.BeginVertical();
        
        EditorGUILayout.LabelField("X Speeds", GUILayout.Width(70));
        EditorGUILayout.LabelField("Y Speeds", GUILayout.Width(70));
        
        EditorGUILayout.EndVertical();

        #endregion
        
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        #endregion

        #region Values

        EditorGUILayout.BeginVertical(GUILayout.Width(600));
        EditorGUILayout.BeginHorizontal();
        
        GUIStyle style2 = new GUIStyle(style);
        style2.fontSize = 8;

        for (int i = 0; i < stateTimer.TotalTime(); i++)
        {
            //gère approximativement le décalage dû à l'editorGUI de CON
            int approxCorrection = i % 3;
            if (approxCorrection == 0) approxCorrection = 2;
            else approxCorrection = 3;
            
            EditorGUILayout.BeginVertical(GUILayout.Width((600f/(float)stateTimer.TotalTime()) - approxCorrection));
            
            xSpeeds[i] = EditorGUILayout.FloatField(xSpeeds[i], style2, GUILayout.Width((600f/(float)stateTimer.TotalTime()) - approxCorrection));
            ySpeeds[i] = EditorGUILayout.FloatField(ySpeeds[i], style2, GUILayout.Width((600f/(float)stateTimer.TotalTime()) - approxCorrection));

            if ((int)ySpeeds[i] != (int)ySpeedBuffer[i])
            {
                for (int j = i; j < stateTimer.TotalTime(); j++)
                {
                    trajectorySlidersValues[j + 1] = trajectorySlidersValues[j] + (int)(ySpeeds[j] * 1000.0f / maxHeight);
                }
            }
            
            EditorGUILayout.EndVertical();
        }
        
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        #endregion
        
        EditorGUILayout.Space(5);

        #region After Graph

        EditorGUILayout.BeginVertical(GUILayout.Width(100));
        
        SetAllToZeroButton(xSpeeds);
        SetAllToZeroButton(ySpeeds);
        
        EditorGUILayout.EndVertical();

        #endregion
        
        EditorGUILayout.EndHorizontal();

        #endregion
        
        EditorGUILayout.EndVertical();
    }

    private void InitializeValues()
    {
        stateTimer = currentEditableState.framesDatas;
        maxHeight = currentEditableState.maxHeightThreshold;
        xSpeeds = new List<float>(currentEditableState.xSpeedEachFrame);
        ySpeeds = new List<float>(currentEditableState.ySpeedEachFrame);
        xRelative = currentEditableState.xSpeedIsRelative;
        yRelative = currentEditableState.ySpeedIsRelative;

        AdjustLists();

        for (int i = 0; i <= stateTimer.TotalTime(); i++)
        {
            if (i < stateTimer.TotalTime())
            {
                xSpeeds[i] = currentEditableState.xSpeedEachFrame[i];
                ySpeeds[i] = currentEditableState.ySpeedEachFrame[i];
            }
            
            if (i == 0)
            {
                trajectorySlidersValues[i] = 0;
                trajectorySlidersOffsets[i] = 0;
                continue;
            }

            trajectorySlidersValues[i] = trajectorySlidersValues[i - 1] + ySpeeds[i - 1] * 1000.0f / maxHeight;
            //trajectorySlidersOffsets[i] = 20 + xSpeeds[i - 1] * autreMult;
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
                InitializeValues();
            }
        }

        EditorGUILayout.EndHorizontal();
    }
    
    private void DrawGraph()
    {
        Handles.BeginGUI();

        //fond noir
        Handles.color = Color.white;
        Handles.DrawSolidRectangleWithOutline(
            new Rect(125, 80, 670, 450), Color.black,
            Color.beige);

        Handles.color = Color.red;
        //abscisses
        Handles.DrawLine(new Vector3(125, 80 + 225, 0),
            new Vector3(125 + 670, 80 + 225, 0));
        //ordonnées début + fin
        Handles.DrawLine(new Vector3(160, 80, 0), new Vector3(160, 80 + 450, 0));
        Handles.DrawLine(new Vector3(160 + 600, 80, 0), new Vector3(160 + 600, 80 + 450, 0));
        //fin anticipation
        Handles.color = Color.blue;
        float xCoord = 160 + stateTimer.anticipation * (600f / (float)stateTimer.TotalTime());
        Handles.DrawLine(new Vector3(xCoord, 80, 0), new Vector3(xCoord, 80 + 450, 0));
        //fin execution
        xCoord += stateTimer.execution * (600f / (float)stateTimer.TotalTime());
        Handles.DrawLine(new Vector3(xCoord, 80, 0), new Vector3(xCoord, 80 + 450, 0));
        
        //liens entre les points
        Handles.color = Color.green;
        for (int i = 0; i < stateTimer.TotalTime(); i++)
        {
            Vector3 originPos = new Vector3(160 + i * (600f / (float)stateTimer.TotalTime()), 80 + 225 - (float)trajectorySlidersValues[i] * 0.225f);
            Vector3 destinationPos =
                new Vector3(160 + (i + 1) * (600f / (float)stateTimer.TotalTime()), 80 + 225 - (float)trajectorySlidersValues[i + 1] * 0.225f);
            Handles.DrawLine(originPos, destinationPos);
            
            //Rapetisse les points et change la couleur quand non sélectionnés
            int augmWhenSelected = AugmValueDependingOnSelectStatus(i);
            Handles.DrawSolidDisc(originPos, Vector3.forward, 2 + augmWhenSelected);
            augmWhenSelected = AugmValueDependingOnSelectStatus(i + 1);
            Handles.DrawSolidDisc(destinationPos, Vector3.forward, 2 + augmWhenSelected);
            
            Handles.color = Color.green;
        }

        Handles.EndGUI();
    }

    private int AugmValueDependingOnSelectStatus(int i)
    {
        if (selectablePoints[i])
        {
            Handles.color = Color.green;
            return 1;
        }
        else
        {
            Handles.color = Color.grey;
            return 0;
        }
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
    
    private void AdjustLists()
    {
        AdjustListSize(trajectorySlidersValues, stateTimer.TotalTime() + 1);
        AdjustListSize(trajectorySlidersOffsets, stateTimer.TotalTime() + 1);
        AdjustListSize(xSpeeds, stateTimer.TotalTime());
        AdjustListSize(ySpeeds, stateTimer.TotalTime());
        
        //Ajusteur spécial pour la liste de bools
        if (selectablePoints.Count != stateTimer.TotalTime() + 1)
        {
            while (selectablePoints.Count != stateTimer.TotalTime() + 1)
            {
                if (selectablePoints.Count < stateTimer.TotalTime() + 1)
                {
                    selectablePoints.Add(true);
                }
                else
                {
                    selectablePoints.RemoveAt(stateTimer.TotalTime() + 1);
                }
            }
        }
    }

    private void ApplyButton()
    {
        if (GUILayout.Button("Apply Changes", GUILayout.Width(200)))
        {
            EditorUtility.SetDirty(currentEditableState);
            
            currentEditableState.framesDatas = stateTimer;
            currentEditableState.maxHeightThreshold = maxHeight;

            currentEditableState.xSpeedEachFrame = new List<float>(xSpeeds);
            currentEditableState.ySpeedEachFrame = new List<float>(ySpeeds);
            currentEditableState.xSpeedIsRelative = xRelative;
            currentEditableState.ySpeedIsRelative = yRelative;
            
            Undo.RecordObject(currentEditableState, "Apply Changes");
            Debug.Log("Travail terminé.");
        }
    }

    private void RelativeButton(ref bool b)
    {
        string buttonText;
        if (b) buttonText = "Relative";
        else buttonText = "Absolute";

        if (GUILayout.Button(buttonText, GUILayout.Width(80)))
        {
            b = !b;
        }
    }

    private void SetAllToZeroButton(List<float> values)
    {
        if (GUILayout.Button("Set All To Zero", GUILayout.Width(100)))
        {
            for (int i = 0; i < values.Count; i++)
            {
                values[i] = 0;
                if (values == ySpeeds)
                {
                    trajectorySlidersValues[i + 1] = 0;
                }
            }
        }
    }
    
    private void OffsetButtons()
    {
        EditorGUILayout.BeginVertical(GUILayout.Width(800));
        if (GUILayout.Button("Left Offset", GUILayout.Width(100)))
        {
            for (int i = 0; i < ySpeeds.Count; i++)
            {
                if (i == ySpeeds.Count - 1)
                {
                    ySpeeds[i] = 0;
                }
                else
                {
                    ySpeeds[i] = ySpeeds[i + 1];
                }
            }
        }
        EditorGUILayout.EndVertical();
        
        if (GUILayout.Button("Right Offset", GUILayout.Width(100)))
        {
            for (int i = ySpeeds.Count - 1; i >= 0; i--)
            {
                if (i == 0)
                {
                    ySpeeds[i] = 0;
                }
                else
                {
                    ySpeeds[i] = ySpeeds[i - 1];
                }
            }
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