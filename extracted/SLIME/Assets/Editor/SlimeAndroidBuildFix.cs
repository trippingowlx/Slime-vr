#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Android;
using UnityEngine;

public sealed class SlimeAndroidBuildFix : IPreprocessBuildWithReport
{
    // Run before other build preprocessors so ARCore sees the corrected value.
    public int callbackOrder => -10000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android)
            return;

        // Cardboard's Android bridge and the custom manifest use UnityPlayerActivity.
        // Keep the generated Android entry point on Activity, not GameActivity.
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        Debug.Log("[SLIME] Android entry point set to Activity; minimum SDK forced to API 29.");
    }
}
#endif
