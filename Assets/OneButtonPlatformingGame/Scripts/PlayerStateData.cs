using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStateData", menuName = "State/PlayerStateData")]
public class PlayerStateData : ScriptableObject
{
    public string displayNameInEditor;
    public StateTimers framesDatas;

    public float maxHeightThreshold;
    public float maxXSpeedThreshold;
    public float maxYSpeedThreshold;
    
    public List<float> xSpeedEachFrame = new List<float>();
    public bool xSpeedIsRelative = true;
    public List<float> ySpeedEachFrame = new List<float>();
    public bool ySpeedIsRelative = true;
    
    //possibilité d'ajouter les anims, les sons, etc.

    public Color debugColor;
    public Mesh debugAnticipationMesh;
    public Mesh debugExecutionMesh;
    public Mesh debugRelachementMesh;

    public DebugSprite debugSprite;
    [Serializable] public struct DebugSprite
    {
        public Sprite sprite;
        public Material material;
    }
}

[Serializable]
public struct StateTimers
{
    public int anticipation;
    public int execution;
    public int recovery;

    public int TotalTime()
    {
        return anticipation + execution + recovery;
    }
}