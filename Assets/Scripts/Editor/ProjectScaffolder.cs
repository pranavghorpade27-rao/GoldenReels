using System.IO;
using UnityEditor;
using UnityEngine;

namespace SlotGame.Editor
{
    /// <summary>
    /// One-shot project bootstrap. Runs headlessly with:
    /// -executeMethod SlotGame.Editor.ProjectScaffolder.Run
    /// </summary>
    public static class ProjectScaffolder
    {
        private const string TmpSettingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";

        [MenuItem("SlotGame/Build/Full Bootstrap")]
        public static void Run()
        {
            ConfigurePlayerSettings();
            VerifyTmpEssentials();
            SpriteFactory.GenerateAll();
            SlotMachineBuilder.BuildScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SlotGame] SCAFFOLD_OK");
        }

        [MenuItem("SlotGame/Build/Recreate Game Scene")]
        public static void RecreateScene() => SlotMachineBuilder.BuildScene();

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "Demo Studio";
            PlayerSettings.productName = "Golden Reels";
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.runInBackground = true;
            PlayerSettings.resizableWindow = true;
            Debug.Log("[SlotGame] Player settings configured.");
        }

        private static void VerifyTmpEssentials()
        {
            if (File.Exists(TmpSettingsPath))
            {
                Debug.Log("[SlotGame] TMP essentials present.");
                return;
            }

            Debug.LogError("[SlotGame] TMP essentials missing at " + TmpSettingsPath
                           + ". Re-import TMP Essential Resources before building the scene.");
        }
    }
}
