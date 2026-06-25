using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.IO;

public class StatsAndUpgradeSetup : MonoBehaviour
{
public static void Setup()
    {
        string upgradePath = "Assets/ScriptableObjects/Upgrades/Upgrade_MaxHealth.asset";
        UpgradeData hpUpgrade = AssetDatabase.LoadAssetAtPath<UpgradeData>(upgradePath);
        if (hpUpgrade == null)
        {
            hpUpgrade = ScriptableObject.CreateInstance<UpgradeData>();
            AssetDatabase.CreateAsset(hpUpgrade, upgradePath);
        }
        hpUpgrade.upgradeName = "\u2764 Max Health";
        hpUpgrade.description = "+20 Max Health";
        hpUpgrade.upgradeType = UpgradeType.MaxHealth;
        hpUpgrade.value = 20f;
        EditorUtility.SetDirty(hpUpgrade);

        var lum = FindObjectOfType<LevelUpManager>();
        if (lum != null)
        {
            bool alreadyIn = false;
            if (lum.allUpgrades != null)
                foreach (var u in lum.allUpgrades) if (u == hpUpgrade) alreadyIn = true;

            if (!alreadyIn)
            {
                var list = new System.Collections.Generic.List<UpgradeData>(lum.allUpgrades ?? new UpgradeData[0]);
                list.Add(hpUpgrade);
                lum.allUpgrades = list.ToArray();
                EditorUtility.SetDirty(lum);
            }
        }

        GameObject canvasGO = GameObject.Find("Canvas");
        Transform pausePanelT = canvasGO != null ? canvasGO.transform.Find("PausePanel") : null;
        GameObject pausePanel = pausePanelT != null ? pausePanelT.gameObject : null;
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (pausePanel != null)
        {
            Transform existing = pausePanel.transform.Find("PauseStats");
            Text statsText;
            if (existing == null)
            {
                GameObject go = new GameObject("PauseStats", typeof(RectTransform));
                go.transform.SetParent(pausePanel.transform, false);
                RectTransform rt = go.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(500, 160);
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0, -110);

                statsText = go.AddComponent<Text>();
                statsText.font = font;
                statsText.fontSize = 22;
                statsText.alignment = TextAnchor.UpperCenter;
                statsText.color = Color.white;
                statsText.text = "Move Speed: 0\nAttack Speed: 0/s\nAttack Damage: 0\nHealth: 0 / 0";
            }
            else
            {
                statsText = existing.GetComponent<Text>();
            }

            var pm = FindObjectOfType<PauseManager>();
            if (pm != null)
            {
                pm.pauseStatsText = statsText;
                EditorUtility.SetDirty(pm);
            }
        }
        else
        {
            Debug.LogWarning("[StatsAndUpgradeSetup] PausePanel not found.");
        }

        GameObject minimapCam = GameObject.Find("MinimapCamera");
        if (minimapCam != null)
        {
            Camera cam = minimapCam.GetComponent<Camera>();
            if (cam != null)
                cam.orthographicSize = 20f;
            EditorUtility.SetDirty(minimapCam);
        }
        else
        {
            Debug.LogWarning("[StatsAndUpgradeSetup] MinimapCamera not found.");
        }

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[StatsAndUpgradeSetup] Done!");
    }
}
