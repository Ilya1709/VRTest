using UnityEngine;
using UnityEditor;


[CustomEditor(typeof(RopeContructor))]
public class RopeConstructorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector(); // Draws the default Inspector fields

        var myScript = (RopeContructor)target;

        if (GUILayout.Button("Create rope in editor"))
        {
            myScript.CreateRope(); // Call a method in your target script
        }
    }
}

