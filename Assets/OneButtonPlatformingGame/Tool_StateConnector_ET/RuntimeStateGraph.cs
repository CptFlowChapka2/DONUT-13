using System.Linq;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace OneButtonPlatformingGame.Tool_StateConnector_ET
{
    public class RuntimeStateGraph : ScriptableObject
    {
        public RuntimeStateGraphData _graph;

        public void Build(Graph graph)
        {
            _graph = new RuntimeStateGraphData(graph);
        }
        
    }
}

public class RuntimeStateGraphData
{
    private INode[] _nodes;
    private IVariable[] _variables;

    public RuntimeStateGraphData(Graph graph)
    {
        _nodes = graph.GetNodes().ToArray();
        _variables = graph.GetVariables().ToArray();
    }
}