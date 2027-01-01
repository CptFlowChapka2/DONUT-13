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
        Debug.Log(data.name);
    }
    private void SaveSO()
    {
        Debug.Log("Save");
    }
    private void SaveNewSO()
    {
        Debug.Log("Save");
    }
    
}