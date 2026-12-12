# SLIME — spatial VR for Android

SLIME is a phone-powered VR/XR application for compatible Android phones and Cardboard-style viewers. The current foundation is the reviewed CardboardXR Unity project, rebranded and themed for SLIME. It is a real Unity project, not a mock-up or a pretend APK.

## What is in this build

- **Stereoscopic VR:** per-eye rendering, lens-distortion correction, mono/viewer modes, and QR-based viewer profile setup.
- **Head tracking:** gyro-based rotation tracking, with ARCore pose fusion for supported 6DoF experiences.
- **Passthrough and room understanding:** camera passthrough, environment/plane detection, room scanning, surface-aware placement, and anchors.
- **Hand interaction:** MediaPipe hand tracking, hand skeleton visualization, pinch/grab/point interactions, plus gaze/reticle and screen-tap input.
- **Spatial UI:** Material 3-style world-space panels with a custom SLIME graphite, mint, and cyan theme; app tiles support hands-free gaze dwell selection (1.4 seconds).
- **Home launcher:** a persistent world-space Home target opens the centered launcher by gaze dwell (1.35 seconds); the library contains SLIME experiences and installed Android launchable apps, with app icons loaded only for the visible page.
- **Interactive experiences:** Cube Sandbox, 360 Video, Air Paint, Orb Rush, and Portal.
- **360 media playback:** mono, side-by-side, top/bottom, 360° and 180° formats; filename tags; local Videos folder; optional Google Drive list/download workflow; play/pause, seek, next, format, and playback-speed controls (0.5×–2× when supported by the device decoder). Playback textures are capped at 2048 px per dimension to reduce mobile GPU memory use.

This combines the Phase 1 XR foundation with selected Phase 2A Home-launcher features. It is not a claim that every experimental feature from all four reference projects has been merged. See [SOURCE_REVIEW.md](SOURCE_REVIEW.md) for the feature-by-feature status and limitations.

## Device requirements

The baseline Android target is **Android 10 or later, 64-bit ARM, ARCore-capable hardware, and Vulkan support**. Some features (6DoF, passthrough, room surfaces, hand tracking) depend on the phone's ARCore camera/depth support and may be unavailable on unsupported devices. The app is designed for a compatible phone used in a Cardboard-style viewer; it is not a standalone Quest/Pico headset application.

The exact fit, lens profile, thermals, frame rate, camera availability, and hand tracking quality vary by phone and viewer. The project has not been device-tested as SLIME in this environment.

## Build the Android APK

The build container used to prepare this project did not contain Unity, the Android SDK/NDK, or the Android packaging tools, and outbound package downloads were unavailable. Therefore no installable APK is included in this handoff. The project is prepared for a local Unity Android build.

1. Install **Unity 6000.6.8f1** through Unity Hub.
2. In Unity Hub, add **Android Build Support**, including Android SDK & NDK Tools and OpenJDK.
3. Open this folder (`SLIME`) as a Unity project. Allow Unity Package Manager to resolve the packages listed in `Packages/manifest.json`.
4. Close the Unity Editor before running the batch build script. The project uses the Unity batch-mode builder and needs the project lock to be free.
5. Run the command below from a terminal on a desktop with Unity installed:

   ```bash
   UNITY="/path/to/Unity" bash Tools/build_android.sh
   ```

   On macOS, a typical Unity executable path is:

   ```bash
   UNITY="/Applications/Unity/Hub/Editor/6000.6.8f1/Unity.app/Contents/MacOS/Unity" bash Tools/build_android.sh
   ```

6. The APK is written to `Builds/SLIME.apk`. Unity's local debug signing is used by default, so this APK is for testing/sideloading. The custom icon artwork is in `Brand/SLIME-icon.svg` and `Brand/SLIME-icon-512.png`; assign the PNG under **Player Settings → Icon** before a release build. A later release build should use a private signing keystore that is backed up securely; do not share the keystore or passwords.

The Android build script also runs the project's EditMode tests first. Read the logs in `BuildLogs/` if Unity reports a package, import, compilation, test, or build error.

## Video files

Put supported video files in the app's `Videos` folder under its private external files directory. The app can also read `videos.txt` there; put one Google Drive link per line, optionally followed by a filename containing a format tag. Common tags include `_360`, `_180`, `_sbs`, `_tb`, and `_mono`.

For testing through ADB:

```bash
adb push sample_360_sbs.mp4 /sdcard/Android/data/com.slime.vr/files/Videos/
```

## Privacy and permissions

Camera access is needed for ARCore-based tracking, passthrough, room scanning, and hand tracking. Camera frames are used on-device by the XR pipeline. Internet access is used for viewer QR short-link resolution and optional Google Drive video downloads. Do not enable features or grant permissions you do not want to use.

## Project map

- `Assets/_Project/Stereo` — stereo rig, distortion, tracking and AR foundations.
- `Assets/_Project/Hands` — MediaPipe model assets and gesture tracking.
- `Assets/_Project/Interaction` — gaze, reticle, pinch and grab interactions.
- `Assets/_Project/UI` — world-space Material UI components.
- `Assets/_Project/Demos` — the five included experiences.
- `Assets/Editor/ProjectBootstrap` — reproducible scene generation and Android build entry point.
- `Tools/build_android.sh` — test + Android build helper.

## License

The retained CardboardXR base is under Apache License 2.0; its original `LICENSE` and `THIRD_PARTY_NOTICES.md` are included. SLIME-specific branding and modifications are documented in `SOURCE_REVIEW.md`. The other supplied projects were reviewed as references; their source and proprietary binaries are not silently bundled into this project.
