using UnityEngine;
using UnityEditor;
using HurricaneVR.Framework.Components;

public class RemoveDamageHandlersAndColliders : EditorWindow
{
    [MenuItem("Tools/Remove HVRDamageHandler and Colliders")]
    private static void RemoveComponents()
    {
        if (Selection.gameObjects.Length == 0)
        {
            Debug.LogWarning("No objects selected. Please select one or more root GameObjects.");
            return;
        }

        int totalDamageHandlersRemoved = 0;
        int totalCollidersRemoved = 0;

        foreach (GameObject root in Selection.gameObjects)
        {
            Transform[] allTransforms = root.GetComponentsInChildren<Transform>(true);

            foreach (Transform t in allTransforms)
            {
                // Remove all HVRDamageHandler components
                var damageHandlers = t.GetComponents<HVRDamageHandler>();
                foreach (var handler in damageHandlers)
                {
                    Undo.DestroyObjectImmediate(handler);
                    totalDamageHandlersRemoved++;
                }

                // Remove all Collider components
                var colliders = t.GetComponents<Collider>();
                foreach (var collider in colliders)
                {
                    Undo.DestroyObjectImmediate(collider);
                    totalCollidersRemoved++;
                }
            }
        }

        Debug.Log($"Finished. Removed {totalDamageHandlersRemoved} HVRDamageHandler(s) and {totalCollidersRemoved} Collider(s).");
    }
}
