using System;

namespace CardboardXR.Stereo
{
    // Lets code that can't reach the hands assembly open the app's settings panel: the phone-screen
    // menu, for when there's no hand to summon it with. SettingsSummoner answers it.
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
