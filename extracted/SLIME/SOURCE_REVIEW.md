# SLIME source review and integration record

This file records the four nested projects found in the supplied `All in one.zip`, what they contribute to SLIME, and why certain pieces are not represented as integrated features.

## Source archive inventory

| Supplied project | Main technologies | Review outcome |
|---|---|---|
| CardboardXR | Unity 6000.6.8f1, C#, AR Foundation, ARCore/ARKit, XR Hands, Unity Inference Engine | **Phase 1 foundation.** Its Unity project is copied into this workspace, rebranded as SLIME, and its dark Material 3 palette is restyled. |
| CardboardHome | Android Java, Cardboard SDK, gaze/magnet interaction | Launcher behavior reviewed. It is GPL-2.0; no source was copied. SLIME independently implements gaze dwell selection for its app tiles. |
| mpv-android-vr | Android Kotlin, mpv/FFmpeg, GLSL projection shader, Xreal integration | Media-player controls and projection options reviewed. The README labels it a proof of concept; packaged Xreal libraries are vendor binaries and are not included. |
| PhoneXR | Kotlin, C++, Vulkan, ARCore, MediaPipe | Tracking and late-reprojection architecture reviewed. README and `AGENTS.md` limit the prototype to Samsung Galaxy S20 hardware with device-specific optical calibration; it is not a safe universal phone base. |

The archive contains substantial source sets: roughly 180 C#/shader files in CardboardXR, 8 Java files in CardboardHome, 54 Kotlin/Java/GLSL files in mpv-android-vr, and 120+ Kotlin/C++ files in PhoneXR. The architecture and feature-bearing source files were inspected; this review is not a claim of a completed compile or line-by-line audit of every file.

## Feature status

| Capability from the references | SLIME Phase 1 status | Notes |
|---|---|---|
| Split-screen stereoscopic rendering | Integrated | CardboardXR stereo rig and per-eye rendering retained. |
| Viewer distortion profiles / QR setup | Integrated | Viewer profile scanner and distortion compositor retained. |
| Gyro head tracking | Integrated | Retained from CardboardXR. |
| ARCore 6DoF pose fusion | Integrated where supported | Requires compatible ARCore phone/camera support. |
| Passthrough camera view | Integrated where supported | Requires camera permission and working AR session. |
| Plane/surface detection and anchors | Integrated where supported | Room scan and object placement foundation retained. |
| Hand skeleton tracking and pinch/grab/point | Integrated where supported | MediaPipe/Unity Inference pipeline retained. |
| Gaze, reticle and touch input | Integrated | Existing CardboardXR gaze/tap/pinch route retained. |
| Dwell-to-select launcher navigation | Implemented in source; needs device QA | SLIME app tiles now auto-select after 1.4 seconds of continuous pointer focus. The dwell timer resets when focus leaves the tile. |
| Android installed-app launcher / app allow-list | Integrated independently in Phase 2A source; device QA pending | SLIME uses Android PackageManager through Unity's JNI bridge, Android 11+ package-visibility queries, gaze/pinch-selectable app tiles, and lazy icon loading. No CardboardHome source was copied. |
| Voice activation / magnetic-ring selection / launcher settings | Not integrated | Features from CardboardHome; require device-specific input and lifecycle validation. |
| Cube Sandbox, Air Paint, Orb Rush and Portal | Integrated | Included in the CardboardXR demo catalog. |
| 360° / 180° media sphere and basic stereo layouts | Integrated | Mono, side-by-side, top/bottom, 360° and 180° playback are present. Video output textures are capped at 2048 px per dimension to limit mobile GPU memory use. |
| Local video library and Google Drive list/download | Integrated | Present in CardboardXR video demo; Google Drive needs network and user-provided links. |
| mpv advanced projections (dual fisheye, cylindrical, cubemap, dual-vertical, etc.) | Not integrated | CardboardXR currently uses equirectangular 360°/180° mapping. The mpv shader is a separate renderer and requires a carefully ported/tested projection pipeline. |
| Xreal One Pro head tracking and vendor SDK | Not integrated | The reference contains proprietary Xreal framework/runtime binaries; these are intentionally excluded. |
| FOV/fisheye-FOV controls from mpv | Not integrated | Requires advanced projection mapping, not just adding UI labels. |
| PhoneXR late-stage reprojection and Vulkan renderer | Not integrated | The reference is hard-calibrated for a Galaxy S20. Copying it would be unsafe for other Android phones without per-device calibration and testing. |
| PhoneXR Aura Glove / pinch haptics | Not integrated as a separate feature | SLIME retains the CardboardXR hand-tracking interaction path, not the S20-specific Vulkan pipeline. |

## Branding and project changes

- Product name: `SLIME`.
- Android package: `com.slime.vr`.
- Company label: `SLIME Labs`.
- Android output: `Builds/SLIME.apk`.
- Material 3 tokens now use graphite surfaces, electric mint primary, and cyan secondary accents.
- Internal C# namespaces and assembly names remain `CardboardXR.*` to preserve the serialized Unity scene references and avoid an unsafe mass rename. They are implementation namespaces, not the visible app identity.

## Licensing and excluded components

- **CardboardXR:** Apache License 2.0. Its original `LICENSE` and `THIRD_PARTY_NOTICES.md` are retained with the project. This is the codebase used as SLIME's Phase 1 foundation.
- **PhoneXR:** Apache License 2.0. Reviewed as a reference; no PhoneXR code was copied into SLIME.
- **CardboardHome:** GPL-2.0. No CardboardHome source was copied. SLIME independently implements the installed-app query/launch flow and gaze-dwell Home library in its own Unity code; the reference project's Java implementation is not included.
- **mpv-android-vr:** root project declares MIT, but the archive includes extracted Xreal framework libraries and large prebuilt native binaries. These are not included in SLIME. The advanced projection/player implementation remains a future integration item. SLIME now bounds the playback RenderTexture to 2048 px per dimension to reduce GPU memory pressure on phones.

## Known validation limits

No Unity Editor, Android SDK/NDK, Gradle, `adb`, `aapt`, `d8`, `zipalign`, or `apksigner` was installed in the build container. External downloads were unavailable. Consequently this handoff is a prepared Unity source project, not a compiled or device-tested APK. A Unity Android build and physical-device QA are still required before calling it stable.
