using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.XR.OpenXR;

namespace MageWorkshop
{
    public static class QuestBuild
    {
        [MenuItem("Mage Workshop/Ustaw build na Meta Quest 3")]
        static void Setup()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.mageworkshop.pracownia");
            PlayerSettings.productName = "Pracownia alchemika";

            foreach (var feature in OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android).GetFeatures())
            {
                var type = feature.GetType();
                if (type.Namespace == "UnityEngine.XR.OpenXR.Features.Android" || type.Assembly.FullName.Contains("AndroidXR"))
                    feature.enabled = false;
                if (type.Name == "MetaQuestFeature" || type.Name == "OculusTouchControllerProfile" || type.Name == "MetaQuestTouchPlusControllerProfile")
                    feature.enabled = true;
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Mage Workshop: ustawienia Meta Quest 3 gotowe. File > Build And Run z podłączonymi goglami.");
        }
    }
}
