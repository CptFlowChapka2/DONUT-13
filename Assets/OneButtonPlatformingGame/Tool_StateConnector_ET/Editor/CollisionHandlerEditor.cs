using System;
using System.Collections.Generic;
using FMOD;
using OneButtonPlatformingGame.Tool_StateConnector_ET.ScriptableOBject;
using UnityEditor;
using UnityEditor.Searcher;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;
using Debug = UnityEngine.Debug;


//https://github.com/halak/unity-editor-icons

[CustomEditor(typeof(CollisionHandler))]
public class CollisionHandlerEditor : Editor
{
    private CollisionHandlerData data;
    private string newAssetName;
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        
        //groupe en collonne , la synthaxe de la chaine égal est un merci LLM
        
        var group = new VisualElement();
        group.style.flexDirection = FlexDirection.Row;
        group.style.paddingLeft = group.style.paddingRight = group.style.paddingTop = group.style.paddingBottom = 8;

        //le field
        ObjectField so = new ObjectField();
        so.objectType = typeof(CollisionHandlerData);
        so.label = "select a save";
        so.RegisterValueChangedCallback(evt =>
        {
            data = evt.newValue as CollisionHandlerData;
        });//fonctionne par event donc faut s'y conecté
        group.Add(so);
        //
        //el buton tm
        var Load = new Button(LoadSO) { text = "Load" };
        group.Add(Load);
        var Save = new Button(SaveSO) { text = "Save" };
        group.Add(Save);
        var SaveNew = new Button(SaveNewSO) { text = "Save as new" };
        group.Add(SaveNew);
        var textField = new TextField();
        textField.label = "new asset name";
        textField.RegisterValueChangedCallback(evt =>
        {
            var newValue = evt.newValue as string;
            string folderPath = "Assets/OneButtonPlatformingGame/Tool_StateConnector_ET/ScriptableOBject"; 
            string fullPath = $"{folderPath}/{newValue}.asset";

            if (string.IsNullOrWhiteSpace(newValue))
            {
                Debug.LogWarning("Le nom ne peut pas être vide.");
            }
            else if (AssetDatabase.LoadAssetAtPath<CollisionHandlerData>(fullPath) == null)
            {
                newAssetName = newValue;
            }
            else
            {
                Debug.LogWarning("There is already an asset of that name pls change");
            }

        });
        group.Add(textField);
        //
        
        //on ajoute le groupe complet
        root.Add(group);
        
        //on remplit le reste de l'inspecteur comme normal
        InspectorElement.FillDefaultInspector(root, serializedObject, this);
        //ligne donné par l'inteligence artificel  , simplement add la base ne fonctionent pas.
        //prombt : les element de base.CreateInspectorUi n'apparaise pas pouquoi ?
        
        return root;
    }

    private void LoadSO()
    {
        
        serializedObject.Update();

        
        SerializedProperty groupsProp = serializedObject.FindProperty("groups");
        if (groupsProp != null && data.groups != null)
        {
            groupsProp.arraySize = data.groups.Length;
            for (int i = 0; i < data.groups.Length; i++)
            {
                groupsProp.GetArrayElementAtIndex(i).boxedValue = data.groups[i];
            }
        }

        
        serializedObject.FindProperty("defaultValideForGround").intValue = data.defaultValideForGround;
        serializedObject.FindProperty("defaultValideForWall").intValue = data.defaultValideForWall;
        serializedObject.FindProperty("distToCheck").floatValue = data.distToCheck;

        
        SerializedProperty dictProp = serializedObject.FindProperty("_validNbrsOverride");
        if (dictProp != null && data._validNbrsOverride != null)
        {
            dictProp.arraySize = data._validNbrsOverride.Count;
            int i = 0;
            foreach (var kvp in data._validNbrsOverride)
            {
                SerializedProperty entry = dictProp.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("key").boxedValue = kvp.Key;
                entry.FindPropertyRelative("value").boxedValue = kvp.Value;
                i++;
            }
        }

        
        serializedObject.ApplyModifiedProperties();
    }

    private void SaveSO()
    {
        SavetoSO(data);
    }
    
    private void SavetoSO(CollisionHandlerData data)
    {
        serializedObject.Update();
        
        data.defaultValideForGround = serializedObject.FindProperty("defaultValideForGround").intValue;
        data.defaultValideForWall = serializedObject.FindProperty("defaultValideForWall").intValue;
        data.distToCheck=serializedObject.FindProperty("distToCheck").floatValue;
        
        SerializedProperty dictProp = serializedObject.FindProperty("_validNbrsOverride");
        var newDict = new Dictionary<ActionState, CollisionHandler.ValidNbr>();

        if (dictProp != null)
        {
            for (int i = 0; i < dictProp.arraySize; i++)
            {
                SerializedProperty entry = dictProp.GetArrayElementAtIndex(i);
        
                // Récupère la clé (ActionState) et la valeur (ValidNbr)
                ActionState key = (ActionState)entry.FindPropertyRelative("key").boxedValue;
                CollisionHandler.ValidNbr val = (CollisionHandler.ValidNbr)entry.FindPropertyRelative("value").boxedValue;

                // TryAdd évite un crash si l'inspecteur contient temporairement une clé dupliquée
                //merci gemmini pour cte tricks
                newDict.TryAdd(key, val);
            }
        }

        data._validNbrsOverride = newDict;
        
        SerializedProperty groupsProp = serializedObject.FindProperty("groups");
        var newArray = new CollisionHandler.CategorGroupePair[groupsProp.arraySize];

        for (int i = 0; i < groupsProp.arraySize; i++)
        {
            newArray[i] = (CollisionHandler.CategorGroupePair)groupsProp.GetArrayElementAtIndex(i).boxedValue;
        }

        data.groups = newArray;

    }
    private void SaveNewSO()
    {
        var newSo =CreateInstance<CollisionHandlerData>();
        SavetoSO(newSo);
        newSo.name = newAssetName;
        
        string folderPath = "Assets/OneButtonPlatformingGame/Tool_StateConnector_ET/ScriptableOBject"; 
        string fullPath = $"{folderPath}/{newAssetName}.asset";
        
        AssetDatabase.CreateAsset(newSo, fullPath);
    }
    
}