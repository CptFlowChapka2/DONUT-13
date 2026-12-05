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
    
    [MenuItem("Tools/State Editor")]
    private static void ShowWindow() { var window = GetWindow<StateEditorWindow>("State Editor"); }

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
}
