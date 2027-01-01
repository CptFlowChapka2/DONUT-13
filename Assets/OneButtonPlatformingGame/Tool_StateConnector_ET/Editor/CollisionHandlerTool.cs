using System.Collections.Generic;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEditor.IMGUI.Controls;
using UnityEditor.ShortcutManagement;
using UnityEngine;

[EditorTool("CollisionHandlerTool", typeof(CollisionHandler))]
[Icon("animationdopesheetkeyframe")]
//https://github.com/halak/unity-editor-icons
public class CollisionHandlerTool : EditorTool
{
    //Raccourci actif uniquement dans la Scene View
    [Shortcut("CollisionHandlerTool/Activate", typeof(SceneView))]
    private static void Activate() => ToolManager.SetActiveTool<CollisionHandlerTool>();

    public override void OnActivated()
    {
    }

    public override void OnWillBeDeactivated()
    {
    }

    public override void OnToolGUI(EditorWindow window)
    {
        if (window is not SceneView)
            return;

        var t = target as CollisionHandler;
        
        EditorGUI.BeginChangeCheck();

        Handles.color = Color.rebeccaPurple;
        Matrix4x4 matrix = Matrix4x4.TRS(t.transform.position, t.transform.rotation, Vector3.one);
        var toUpdateLater = new List<UpdateInfo>();
        using (new Handles.DrawingScope(matrix))
        {
            for (var i = 0; i < t.groups.Length; i++)
            {
                for (var i1 = 0; i1 < t.groups[i].group.Length; i1++)
                {
                    toUpdateLater.Add(CreateAnHandle(t.groups[i].group[i1], t.groups[i].dirToCheck, t.distToCheck, i, i1));
                }
            }
        }


        if (EditorGUI.EndChangeCheck())
        {
            
            Undo.RecordObject(t, "CollisionHandlerTool");
            toUpdateLater.ForEach(x=>t.groups[x.firstIndex].group[x.secIndex]=x.pos);
        }
    }

    private UpdateInfo CreateAnHandle(Vector3 pos, Vector3 dir, float range,int groupIndex,int posIndex)
    {
        float size = HandleUtility.GetHandleSize(pos) * 0.15f;
        Vector3 snap = Vector3.one * 0.01f;
        Vector3 newTargetPosition = Handles.FreeMoveHandle(pos, size, snap, Handles.RectangleHandleCap);
        Handles.DrawLine(pos,pos+dir*range);

        return new UpdateInfo(newTargetPosition,groupIndex,posIndex);
    }
    
    private struct UpdateInfo
    {
        public Vector3 pos;
        public int firstIndex;
        public int secIndex;


        public UpdateInfo(Vector3 p , int fi ,int si)
        {
            pos = p;
            firstIndex = fi;
            secIndex = si;
        }
    }
    
}