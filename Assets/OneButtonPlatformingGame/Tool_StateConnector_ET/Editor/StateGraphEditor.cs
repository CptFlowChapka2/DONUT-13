using System;
using System.Collections.Generic;
using System.Linq;
using Unity.GraphToolkit.Editor;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace OneButtonPlatformingGame.Tool_StateConnector_ET.Editor
{
    #region StateGraphEditor

    [Graph(AssetExtension)]
    [Serializable]
    class StateGraphEditor : Graph
    {
        public const string AssetExtension = "stateg";

        [MenuItem("Assets/Create/StateGraphEditor/StateGraphEditor", false)]
        static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<StateGraphEditor>();
        }


    }

    [GraphToolbarElement(id, typeof(StateGraphEditor), order: 200)]
    class FillWillAllPossibleCombination : EditorToolbarButton, IAccessContainerWindow
    {
        public const string id = "StateGraphEditor/FillWillAllPossibleCombination";
        public EditorWindow containerWindow { get; set; }

        public FillWillAllPossibleCombination()
        {
            text = "Fill Will All Possible Combination";
            tooltip = "Create a State node for all possible State";
            icon = EditorGUIUtility.IconContent("console.infoicon").image as Texture2D;
            clicked += OnClick;
        }

        void OnClick()
        {
            if (containerWindow is IGraphWindow graphWindow)
            {
                graphWindow.Graph.UndoBeginRecordGraph("Fill");
                for (int i = 0; i < graphWindow.Graph.GetNodes().Count(); i++)
                {
                    if( graphWindow.Graph.GetNode(i) is null)
                    {
                        graphWindow.Graph.UndoEndRecordGraph();
                        return;
                    }
                    graphWindow.Graph.RemoveNode(graphWindow.Graph.GetNode(i));
                }

                Vector2 pos = Vector2.zero;
                foreach (var action in ((ActionState[])Enum.GetValues(typeof(ActionState))))
                {
                    State st1 = new State(new CumulState(false, false, action));
                    st1.Position = new Vector2(pos.x, pos.y);
                    State st2 = new State(new CumulState(false, true, action));
                    st2.Position = new Vector2(pos.x, pos.y - 250);
                    State st3 = new State(new CumulState(true, true, action));
                    st3.Position = new Vector2(pos.x, pos.y - 500);
                    State st4 = new State(new CumulState(true, false, action));
                    st4.Position = new Vector2(pos.x, pos.y - 750);

                    graphWindow.Graph.AddNode(st1);
                    graphWindow.Graph.AddNode(st2);
                    graphWindow.Graph.AddNode(st3);
                    graphWindow.Graph.AddNode(st4);

                    pos.x += 500;
                }

                graphWindow.Graph.UndoEndRecordGraph();
            }
        }

        [GraphToolbarElement(id, typeof(StateGraphEditor), order: 200)]
        class CreateRuntimeGraph : EditorToolbarButton, IAccessContainerWindow
        {
            public const string path = "Assets/OneButtonPlatformingGame/Tool_StateConnector_ET";
            public const string id = "StateGraphEditor/CreateRuntimeGraph";
            public EditorWindow containerWindow { get; set; }

            public CreateRuntimeGraph()
            {
                text = "CreateRuntimeGraph";
                tooltip = "Save to a runtimeGraph";
                icon = EditorGUIUtility.IconContent("console.infoicon").image as Texture2D;
                clicked += OnClick;
            }

            void OnClick()
            {
                if (containerWindow is IGraphWindow graphWindow)
                {
                    var rtg = ScriptableObject.CreateInstance<RuntimeStateGraph>();
                    
                    rtg.Build(GraphDatabase.LoadGraphForImporter<StateGraphEditor>(AssetDatabase.GUIDToAssetPath(graphWindow.Graph.AssetGuid)));
                    
                    AssetDatabase.AddObjectToAsset(rtg,path+rtg.ToString()+".asset");
                }
            }
        }

        #endregion StateGraphEditor



        #region State

        [Serializable]
        class State : Node
        {
            public CumulState _cumulState = new CumulState();

            public State(CumulState cumulState = new CumulState())
            {
                _cumulState = cumulState;
            }

            protected override void OnDefinePorts(IPortDefinitionContext context)
            {
                context.AddInputPort<AnimationClip>("Transitory_Animation").Build();
                context.AddOutputPort("next").Build();
            }

            protected override void OnDefineOptions(IOptionDefinitionContext context)
            {
                context.AddOption<ActionState>("Action").WithDefaultValue(_cumulState.currentAction).Build();
                context.AddOption<bool>("isGrounded").WithDefaultValue(_cumulState.isGrounded).Build();
                context.AddOption<bool>("isOnWalll").WithDefaultValue(_cumulState.isOnWall).Build();
            }

            public override void OnDisable()
            {
                GetNodeOptionByName("Action").TryGetValue<ActionState>(out var a);
                GetNodeOptionByName("isGrounded").TryGetValue<bool>(out var g);
                GetNodeOptionByName("isGrounded").TryGetValue<bool>(out var w);
                _cumulState = new CumulState(g, w, a);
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
}
