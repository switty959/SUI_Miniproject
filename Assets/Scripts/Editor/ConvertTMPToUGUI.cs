using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEditor.SceneManagement; // 👈 needed
using UnityEditor.Experimental.SceneManagement; // 👈 needed

public class ConvertTMP3DToUGUI : EditorWindow
{
    private static List<GameObject> convertedTextObjects = new List<GameObject>();
    private static float textScaleFactor = 1.0f;

    [MenuItem("Tools/Convert TMP 3D to TMP UGUI")]
    static void ShowWindow()
    {
        ConvertSelectedTMPs();
        ConvertTMP3DToUGUI window = GetWindow<ConvertTMP3DToUGUI>("TMP Converter");
        window.Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("Adjust Text Scale", EditorStyles.boldLabel);
        textScaleFactor = EditorGUILayout.Slider("Scale Factor", textScaleFactor, 0.1f, 5.0f);

        if (GUILayout.Button("Apply Scale"))
        {
            ApplyScaleToTexts();
        }
    }

    static void ConvertSelectedTMPs()
    {
        GameObject[] selectedObjects = Selection.gameObjects;
        if (selectedObjects.Length == 0)
        {
            Debug.LogWarning("No objects selected! Please select at least one TextMeshPro object.");
            return;
        }

        // 🌟 Detect prefab stage
        PrefabStage prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
        Transform parentRoot = prefabStage != null ? prefabStage.prefabContentsRoot.transform : null;

        // Start undo group
        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();

        // 🌟 Find or create canvas inside prefab or scene
        GameObject canvasObj = null;
        if (prefabStage != null)
        {
            canvasObj = parentRoot.Find("ConvertedTextCanvas")?.gameObject;
        }
        else
        {
            canvasObj = GameObject.Find("ConvertedTextCanvas");
        }

        if (canvasObj == null)
        {
            canvasObj = new GameObject("ConvertedTextCanvas");
            Undo.RegisterCreatedObjectUndo(canvasObj, "Create Canvas");

            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

            canvasObj.AddComponent<GraphicRaycaster>();

            // 🌟 Set parent to prefab root if in prefab mode
            if (parentRoot != null)
                canvasObj.transform.SetParent(parentRoot, false);
        }

        Canvas canvasComponent = canvasObj.GetComponent<Canvas>();

        convertedTextObjects.Clear();

        HashSet<Transform> rootObjects = new HashSet<Transform>();

        foreach (GameObject obj in selectedObjects)
        {
            TextMeshPro tmp = obj.GetComponent<TextMeshPro>();
            if (tmp == null) continue;

            Transform rootTransform = obj.transform;
            while (rootTransform.parent != null && !rootObjects.Contains(rootTransform.parent))
            {
                rootTransform = rootTransform.parent;
            }

            if (!rootObjects.Contains(rootTransform))
                rootObjects.Add(rootTransform);

            Vector3 worldPosition = tmp.transform.position;
            Quaternion worldRotation = tmp.transform.rotation;
            Vector3 worldScale = tmp.transform.lossyScale;

            GameObject newTextObj = new GameObject(tmp.name);
            Undo.RegisterCreatedObjectUndo(newTextObj, "Convert TMP to TMP UGUI");

            RectTransform rectTransform = newTextObj.AddComponent<RectTransform>();
            TextMeshProUGUI tmpUGUI = newTextObj.AddComponent<TextMeshProUGUI>();

            newTextObj.transform.SetParent(canvasObj.transform, true);
            rectTransform.position = worldPosition;
            rectTransform.rotation = worldRotation;
            rectTransform.localScale = worldScale;

            rectTransform.sizeDelta = new Vector2(tmp.bounds.size.x, tmp.bounds.size.y);

            tmpUGUI.text = tmp.text;
            tmpUGUI.font = tmp.font;
            tmpUGUI.fontSize = tmp.fontSize;
            tmpUGUI.fontStyle = tmp.fontStyle;
            tmpUGUI.color = tmp.color;
            tmpUGUI.alignment = tmp.alignment;
            tmpUGUI.enableAutoSizing = tmp.enableAutoSizing;
            tmpUGUI.enableWordWrapping = tmp.enableWordWrapping;
            tmpUGUI.lineSpacing = tmp.lineSpacing;
            tmpUGUI.richText = tmp.richText;
            tmpUGUI.overflowMode = tmp.overflowMode;

            convertedTextObjects.Add(rootTransform.gameObject);

            Undo.DestroyObjectImmediate(tmp.gameObject);
        }

        foreach (Transform root in rootObjects)
        {
            root.SetParent(canvasObj.transform, true);
        }

        Undo.CollapseUndoOperations(undoGroup);

        Debug.Log("Conversion complete! Works inside prefab stage too.");
    }

    static void ApplyScaleToTexts()
    {
        foreach (GameObject textObj in convertedTextObjects)
        {
            if (textObj != null)
                textObj.transform.localScale = Vector3.one * textScaleFactor;
        }
        Debug.Log("Updated text scales in real-time.");
    }
}
