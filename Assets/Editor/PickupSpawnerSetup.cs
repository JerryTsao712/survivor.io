using UnityEngine;
using UnityEditor;

public class PickupSpawnerSetup : Editor
{
    [MenuItem("Survivor/Add Pickup Spawner")]
    public static void Setup()
    {
        GameObject spawnerGO = GameObject.Find("EnemySpawner");
        if (spawnerGO == null)
        {
            spawnerGO = new GameObject("PickupSpawner");
            Debug.Log("[PickupSpawnerSetup] EnemySpawner not found, created new PickupSpawner GO.");
        }

        if (spawnerGO.GetComponent<PickupSpawner>() == null)
        {
            spawnerGO.AddComponent<PickupSpawner>();
            Debug.Log("[PickupSpawnerSetup] PickupSpawner added.");
        }
        else
        {
            Debug.Log("[PickupSpawnerSetup] PickupSpawner already exists.");
        }

        EditorUtility.SetDirty(spawnerGO);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }
}
