using UnityEngine;
using UnityEngine.UI; // ADDED: This fixes the Button reference error
using System.Collections.Generic;
using TMPro;

public class DebugUIFinder : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== SCANNING ALL UI ELEMENTS IN SCENE ===");
        
        // FIXED: Replaced deprecated FindObjectsOfType with FindObjectsByType
        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        
        List<string> allNames = new List<string>();
        List<string> panelNames = new List<string>();
        List<string> textNames = new List<string>();
        List<string> buttonNames = new List<string>();
        
        foreach (GameObject obj in allObjects)
        {
            if (obj.activeInHierarchy || !obj.activeInHierarchy) // Include both active and inactive
            {
                allNames.Add(obj.name);
                
                // Check if it's a panel
                if (obj.name.ToLower().Contains("panel") || obj.name.ToLower().Contains("canvas"))
                    panelNames.Add(obj.name + " (Full Path: " + GetFullPath(obj.transform) + ")");
                
                // Check if it's text
                if (obj.GetComponent<TMP_Text>() != null)
                    textNames.Add(obj.name + " (Full Path: " + GetFullPath(obj.transform) + ")");
                
                // Check if it's a button
                if (obj.GetComponent<Button>() != null) // FIXED: Button now works with the using directive
                    buttonNames.Add(obj.name + " (Full Path: " + GetFullPath(obj.transform) + ")");
            }
        }
        
        // Log everything found
        Debug.Log("=== ALL GAME OBJECT NAMES ===");
        foreach (string name in allNames)
        {
            Debug.Log("Object: " + name);
        }
        
        Debug.Log("=== PANELS/CANVASES FOUND ===");
        foreach (string panel in panelNames)
        {
            Debug.Log(panel);
        }
        
        Debug.Log("=== TEXT ELEMENTS FOUND ===");
        foreach (string text in textNames)
        {
            Debug.Log(text);
        }
        
        Debug.Log("=== BUTTONS FOUND ===");
        foreach (string button in buttonNames)
        {
            Debug.Log(button);
        }
        
        Debug.Log("=== SEARCH COMPLETE ===");
    }
    
    private string GetFullPath(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }
        return path;
    }
}