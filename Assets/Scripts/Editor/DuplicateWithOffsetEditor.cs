using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class DuplicateUIWithOffsetEditor : EditorWindow
{
    private int numberOfCopies = 5;
    private Vector2 offset = new Vector2(100, 0); // Offset in UI canvas units

    [MenuItem("Tools/Duplicate UI Prefab With Offset")]
    public static void ShowWindow()
    {
        GetWindow<DuplicateUIWithOffsetEditor>("Duplicate UI With Offset");
    }

    void OnGUI()
    {
        GUILayout.Label("Duplicate Selected UI Prefab", EditorStyles.boldLabel);

        numberOfCopies = EditorGUILayout.IntField("Number of Copies", numberOfCopies);
        offset = EditorGUILayout.Vector2Field("Offset Per Copy", offset);

        if (GUILayout.Button("Duplicate"))
        {
            DuplicateSelectedUI();
        }
    }

    void DuplicateSelectedUI()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogWarning("No GameObject selected!");
            return;
        }

        RectTransform rectTransform = selected.GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogWarning("Selected object is not a UI element (RectTransform).");
            return;
        }

        GameObject prefab = PrefabUtility.GetCorrespondingObjectFromSource(selected);
        if (prefab == null)
        {
            Debug.LogWarning("Selected object is not a prefab instance.");
            return;
        }

        Transform parent = selected.transform.parent;

        Undo.RegisterCompleteObjectUndo(parent, "Duplicate UI With Offset");

        for (int i = 1; i <= numberOfCopies; i++)
        {
            GameObject copy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            copy.name = selected.name + "_Copy" + i;

            RectTransform copyRect = copy.GetComponent<RectTransform>();
            copyRect.anchoredPosition = rectTransform.anchoredPosition + offset * i;
            copyRect.localRotation = rectTransform.localRotation;
            copyRect.localScale = rectTransform.localScale;

            Undo.RegisterCreatedObjectUndo(copy, "Duplicate UI With Offset");
        }

        Debug.Log($"{numberOfCopies} UI copies of '{selected.name}' created.");
    }
}
