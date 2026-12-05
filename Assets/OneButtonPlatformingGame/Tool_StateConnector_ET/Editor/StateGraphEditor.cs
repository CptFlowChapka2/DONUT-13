using System;
using Unity.GraphToolkit.Editor;
using UnityEditor;
using UnityEngine;

namespace OneButtonPlatformingGame.Tool_StateConnector_ET.Editor
{
    #region StateGraphEditor
    
    [Graph(AssetExtension)]
    [Serializable]
    class StateGraphEditor : Graph
    {
        public const string AssetExtension = "simpleg";

        [MenuItem("Assets/Create/Graph Toolkit Samples/Simple Graph", false)]
        static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<StateGraphEditor>();
        }
    }
    #endregion StateGraphEditor
    
    

    #region State
    [Serializable]
    class State : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<AnimationClip>("Transitory_Animation").Build();
            context.AddOutputPort("next").Build();
        }

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context
                .AddOption<CumulState>("CumulState")
                .WithDefaultValue(new CumulState(false, false, ActionState.None))
                .Build();
        }
    }
    #endregion State
    
    #region Animation
    [Serializable]
    class Animation : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("Entrance").Build();
            context.AddOutputPort<AnimationClip>("Clip").Build();
        }

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context
                .AddOption<AnimationClip>("Clip")
                .Build();
        }
        
    }
    #endregion Animation
}
