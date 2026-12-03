using UnityEditor;
using UnityEngine;

public static class FindMissingScriptsRecursivelyAndRemove
{
    [MenuItem("Edit/Cleanup Missing Scripts in Scene")]
    private static void CleanupWholeScene()
    {
        int removed = 0;
        int checkedObjects = 0;

        // GetObjectsOfType includes inactive GameObjects
        foreach (GameObject root in GetAllRootObjects())
            CleanRecursive(root, ref removed, ref checkedObjects);

        if (removed == 0)
            Debug.Log($"[MissingScripts] Checked {checkedObjects} objects — nothing to remove.");
        else
            Debug.Log($"[MissingScripts] Checked {checkedObjects} objects, removed {removed} missing script(s).");
    }

    [MenuItem("Edit/Cleanup Missing Scripts in Selection")]
    private static void CleanupSelection()
    {
        if (Selection.gameObjects.Length == 0)
        {
            Debug.LogWarning("[MissingScripts] Nothing selected.");
            return;
        }

        int removed = 0;
        int checkedObjects = 0;

        foreach (GameObject go in Selection.gameObjects)
            CleanRecursive(go, ref removed, ref checkedObjects);

        if (removed == 0)
            Debug.Log($"[MissingScripts] Checked {checkedObjects} objects — nothing to remove.");
        else
            Debug.Log($"[MissingScripts] Checked {checkedObjects} objects, removed {removed} missing script(s).");
    }

    private static void CleanRecursive(GameObject go, ref int removed, ref int checkedObjects)
    {
        checkedObjects++;

        int count = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (count > 0)
        {
            Undo.RegisterCompleteObjectUndo(go, "Remove Missing Scripts");
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            removed += count;
        }

        foreach (Transform child in go.transform)
            CleanRecursive(child.gameObject, ref removed, ref checkedObjects);
    }

    private static GameObject[] GetAllRootObjects()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        return scene.GetRootGameObjects();
    }
}
