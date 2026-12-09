# SLIME modification (2026): added a local test-first Android build entry point for SLIME.
#!/usr/bin/env bash
# SLIME Android build helper. Requires Unity 6000.6.8f1 with Android Build Support.
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
UNITY_BIN="${UNITY:-}"
if [[ -z "$UNITY_BIN" ]]; then
  echo "Set UNITY to the Unity 6000.6.8f1 executable path."
  echo 'Example: UNITY="/Applications/Unity/Hub/Editor/6000.6.8f1/Unity.app/Contents/MacOS/Unity" bash Tools/build_android.sh'
  exit 2
fi
if [[ ! -x "$UNITY_BIN" ]]; then
  echo "Unity executable not found or not executable: $UNITY_BIN" >&2
  exit 2
fi
mkdir -p "$ROOT/Builds" "$ROOT/BuildLogs"
if command -v zsh >/dev/null 2>&1; then
  (cd "$ROOT" && zsh Tools/make_videos.sh)
else
  echo "zsh not found; skipping optional custom-video bundling (the sample clips are already included)."
fi
if pgrep -f 'Unity.*-projectPath' >/dev/null 2>&1; then
  echo "Close the SLIME project in the Unity Editor before using batch mode." >&2
  exit 2
fi

# First ensure build-target settings and XR loader assets are configured.
"$UNITY_BIN" -batchmode -projectPath "$ROOT" \
  -executeMethod ProjectBootstrap.ProjectSetup.Apply \
  -logFile "$ROOT/BuildLogs/setup.log"

# Run EditMode tests before the Android player build.
"$UNITY_BIN" -batchmode -projectPath "$ROOT" -runTests -testPlatform EditMode \
  -testResults "$ROOT/BuildLogs/tests.xml" -logFile "$ROOT/BuildLogs/tests.log"
python3 - "$ROOT/BuildLogs/tests.xml" <<'PY'
import sys
import xml.etree.ElementTree as ET
try:
    root = ET.parse(sys.argv[1]).getroot()
except Exception as exc:
    print(f"Could not read Unity test results: {exc}", file=sys.stderr)
    raise SystemExit(1)
print(f"EditMode tests: total={root.get('total')} passed={root.get('passed')} failed={root.get('failed')}")
for case in root.iter('test-case'):
    if case.get('result') == 'Failed':
        failure = case.findtext('failure/message') or 'No failure message supplied'
        print(f"FAILED: {case.get('fullname')}: {failure[:500]}")
raise SystemExit(0 if root.get('failed') == '0' else 1)
PY

# BuildAndroid writes Builds/SLIME.apk using Unity's local debug signing unless a release
# keystore is explicitly configured by Unity settings.
"$UNITY_BIN" -batchmode -projectPath "$ROOT" -buildTarget Android \
  -executeMethod ProjectBootstrap.StereoBuilder.BuildAndroid \
  -logFile "$ROOT/BuildLogs/build.log"
if [[ ! -s "$ROOT/Builds/SLIME.apk" ]]; then
  echo "Unity did not produce Builds/SLIME.apk. Inspect BuildLogs/build.log." >&2
  exit 1
fi
printf '\nSLIME APK created: %s\n' "$ROOT/Builds/SLIME.apk"
sha256sum "$ROOT/Builds/SLIME.apk" 2>/dev/null || shasum -a 256 "$ROOT/Builds/SLIME.apk"
