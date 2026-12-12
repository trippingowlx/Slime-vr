using System;
using System.Collections.Generic;
using UnityEngine;

namespace CardboardXR.Launcher
{
    public static class AndroidAppLauncher
    {
        public readonly struct InstalledApp
        {
            public readonly string PackageName;
            public readonly string Label;
            public InstalledApp(string packageName, string label) { PackageName = packageName; Label = label; }
        }

        // Enumerate metadata only. Icon decoding is deferred until its tile is on the visible page.
        public static List<InstalledApp> QueryLaunchableApps()
        {
            var apps = new List<InstalledApp>();
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var pm = activity.Call<AndroidJavaObject>("getPackageManager");
                using var intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.MAIN");
                intent.Call<AndroidJavaObject>("addCategory", "android.intent.category.LAUNCHER");
                using var infos = pm.Call<AndroidJavaObject>("queryIntentActivities", intent, 0);
                var own = Application.identifier;
                for (var i=0; i<infos.Call<int>("size"); i++)
                {
                    try
                    {
                        using var info = infos.Call<AndroidJavaObject>("get", i);
                        using var activityInfo = info.Get<AndroidJavaObject>("activityInfo");
                        var packageName = activityInfo.Get<string>("packageName");
                        if (string.IsNullOrEmpty(packageName) || packageName == own) continue;
                        using var labelObject = info.Call<AndroidJavaObject>("loadLabel", pm);
                        var label = labelObject != null ? labelObject.Call<string>("toString") : packageName;
                        apps.Add(new InstalledApp(packageName, string.IsNullOrEmpty(label) ? packageName : label));
                    }
                    catch (Exception e) { Debug.LogWarning($"[Launcher] Skipped app: {e.Message}"); }
                }
                apps.Sort((a,b) => string.Compare(a.Label,b.Label,StringComparison.OrdinalIgnoreCase));
                Debug.Log($"[Launcher] Found {apps.Count} launchable apps");
            }
            catch (Exception e) { Debug.LogWarning($"[Launcher] Query failed: {e.Message}"); }
#endif
            return apps;
        }

        public static Texture2D LoadIcon(string packageName, int size = 96)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var pm = activity.Call<AndroidJavaObject>("getPackageManager");
                using var drawable = pm.Call<AndroidJavaObject>("getApplicationIcon", packageName);
                using var bitmapClass = new AndroidJavaClass("android.graphics.Bitmap");
                using var configClass = new AndroidJavaClass("android.graphics.Bitmap$Config");
                using var config = configClass.GetStatic<AndroidJavaObject>("ARGB_8888");
                using var bitmap = bitmapClass.CallStatic<AndroidJavaObject>("createBitmap", size, size, config);
                using var canvas = new AndroidJavaObject("android.graphics.Canvas", bitmap);
                drawable.Call("setBounds", 0, 0, size, size);
                drawable.Call("draw", canvas);
                using var stream = new AndroidJavaObject("java.io.ByteArrayOutputStream");
                using var formatClass = new AndroidJavaClass("android.graphics.Bitmap$CompressFormat");
                using var png = formatClass.GetStatic<AndroidJavaObject>("PNG");
                bitmap.Call<bool>("compress", png, 90, stream);
                var texture = new Texture2D(2,2,TextureFormat.RGBA32,false);
                if (texture.LoadImage(stream.Call<byte[]>("toByteArray"))) return texture;
                UnityEngine.Object.Destroy(texture);
            }
            catch (Exception e) { Debug.LogWarning($"[Launcher] Icon load failed for {packageName}: {e.Message}"); }
#endif
            return null;
        }

        public static void Launch(string packageName)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var pm = activity.Call<AndroidJavaObject>("getPackageManager");
                using var launchIntent = pm.Call<AndroidJavaObject>("getLaunchIntentForPackage", packageName);
                if (launchIntent == null) { Debug.LogWarning($"[Launcher] No launch intent for {packageName}"); return; }
                activity.Call("startActivity", launchIntent);
                Debug.Log($"[Launcher] Launched {packageName}");
            }
            catch (Exception e) { Debug.LogWarning($"[Launcher] Launch failed for {packageName}: {e.Message}"); }
#else
            Debug.Log($"[Launcher] (Editor/non-Android) Would launch {packageName}");
#endif
        }
    }
}