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

        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        Debug.Log("[SLIME] Android minimum SDK forced to API 29 before build.");
    }
}
#endif
