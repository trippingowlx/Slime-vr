using System;

namespace CardboardXR.Stereo
{
    // Routes UI requests without creating an assembly cycle: OpenRequested opens the settings toolbar
    // (SettingsSummoner); HomeRequested opens the centered library and toolbar (AppLibrary).
    public static class SettingsPanelHub
    {
        public static event Action OpenRequested;
        public static event Action HomeRequested;

        // Open the settings toolbar only.
        public static void Open() => OpenRequested?.Invoke();

        // Open the centered Home library together with its settings toolbar.
        public static void OpenHome() => HomeRequested?.Invoke();
    }
}
