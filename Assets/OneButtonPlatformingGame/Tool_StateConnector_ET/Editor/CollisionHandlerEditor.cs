using FMOD;
using OneButtonPlatformingGame.Tool_StateConnector_ET.ScriptableOBject;
using UnityEditor;
using UnityEditor.Searcher;
using UnityEditor.UIElements;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UIElements.Button;
using Debug = UnityEngine.Debug;


//https://github.com/halak/unity-editor-icons

[CustomEditor(typeof(CollisionHandler))]
public class CollisionHandlerEditor : Editor
{
    private CollisionHandlerData data;
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        
        //groupe en collonne , la synthaxe de la chaine égal est un merci LLM
        
        var group = new VisualElement();
        group.style.flexDirection = FlexDirection.Row;
        group.style.paddingLeft = group.style.paddingRight = group.style.paddingTop = group.style.paddingBottom = 8;

        ObjectField so = new ObjectField();
        so.objectType = typeof(CollisionHandlerData);
        so.label = "select a save";
        group.Add(so);

        data = so.value as CollisionHandlerData ;
        
        var Load = new Button(LoadSO) { text = "Load" };
        group.Add(Load);
        var Save = new Button(SaveSO) { text = "Save" };
        group.Add(Save);
        
        root.Add(group);
        
        root.Add(base.CreateInspectorGUI());
        
        return root;
    }

    private void LoadSO()
    {
        Debug.Log("load");
    }
    private void SaveSO()
    {
        Debug.Log("Save");
    }
    
}