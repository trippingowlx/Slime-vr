using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using CardboardXR.Interaction;
using CardboardXR.Stereo;

namespace CardboardXR.Hands
{
    // Small, persistent world-space Home target. It is gaze-dwell selectable, so the launcher
    // remains reachable without a palm gesture, screen tap, or Bluetooth clicker.
    public sealed class HomeLauncherGazeButton : MonoBehaviour
    {
        const float k_DwellSeconds = 1.35f;
        const float k_Distance = 0.95f;
        const float k_YawOffsetDegrees = 24f;
        const float k_DownOffset = 0.22f;
        const float k_FollowDeadZoneDegrees = 60f;

        Transform m_Head;
        RectTransform m_CanvasRect;
        Button m_Button;
        bool m_Gazed;
        bool m_Fired;
        float m_GazeStarted;
        float m_HomeYaw;
        float m_YawSpeed;
        bool m_Following;

        public void Initialize(HeadPoseFusion fusion)
        {
            if (fusion == null || m_CanvasRect != null) return;
            m_Head = fusion.transform;
            var flatForward = Vector3.ProjectOnPlane(m_Head.forward, Vector3.up);
            var headYaw = flatForward.sqrMagnitude > 1e-4f
                ? Quaternion.LookRotation(flatForward.normalized).eulerAngles.y
                : m_Head.eulerAngles.y;
            m_HomeYaw = headYaw + k_YawOffsetDegrees;

            var canvasObject = new GameObject("SLIME Home Gaze Target", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GazeCanvas));
            // Keep the target in world space, not parented to the rotating head transform.
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50;
            m_CanvasRect = (RectTransform)canvasObject.transform;
            m_CanvasRect.sizeDelta = new Vector2(180f, 64f);
            m_CanvasRect.localScale = Vector3.one * 0.001f;

            var buttonObject = new GameObject("Home Button", typeof(RectTransform), typeof(Image), typeof(Button), typeof(EventTrigger));
            buttonObject.transform.SetParent(m_CanvasRect, false);
            var rect = (RectTransform)buttonObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.035f, 0.09f, 0.105f, 0.94f);
            m_Button = buttonObject.GetComponent<Button>();
            m_Button.targetGraphic = image;
            m_Button.transition = Selectable.Transition.ColorTint;
            m_Button.onClick.AddListener(SettingsPanelHub.OpenHome);

            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            var labelRect = (RectTransform)labelObject.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(8f, 4f);
            labelRect.offsetMax = new Vector2(-8f, -4f);
            var label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = "SLIME  /  HOME";
            label.fontSize = 25f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color(0.32f, 1f, 0.86f, 1f);
            label.raycastTarget = false;

            // EventTrigger relays gaze enter/exit to this persistent controller.
            var trigger = buttonObject.GetComponent<EventTrigger>();
            trigger.triggers = new System.Collections.Generic.List<EventTrigger.Entry>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ => OnPointerEnter(null));
            trigger.triggers.Add(enter);
            var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            exit.callback.AddListener(_ => OnPointerExit(null));
            trigger.triggers.Add(exit);
        }

        void LateUpdate()
        {
            if (m_Head == null || m_CanvasRect == null) return;

            // The Home target should never sit over its own launcher panel.
            var shouldShow = !SettingsSummoner.IsPanelOpen;
            if (m_CanvasRect.gameObject.activeSelf != shouldShow)
            {
                m_Gazed = false;
                m_Fired = false;
                m_CanvasRect.gameObject.SetActive(shouldShow);
            }
            if (!shouldShow) return;

            var flatForward = Vector3.ProjectOnPlane(m_Head.forward, Vector3.up);
            var headYaw = flatForward.sqrMagnitude > 1e-4f
                ? Quaternion.LookRotation(flatForward.normalized).eulerAngles.y
                : m_Head.eulerAngles.y;
            m_HomeYaw = SettingsSummoner.FollowYaw(m_HomeYaw, headYaw, k_FollowDeadZoneDegrees,
                ref m_Following, ref m_YawSpeed, Time.unscaledDeltaTime);

            var direction = Quaternion.Euler(0f, m_HomeYaw, 0f) * Vector3.forward;
            var position = m_Head.position + direction * k_Distance - Vector3.up * k_DownOffset;
            m_CanvasRect.SetPositionAndRotation(position, Quaternion.LookRotation(direction, Vector3.up));
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            m_Gazed = true;
            m_Fired = false;
            m_GazeStarted = Time.unscaledTime;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            m_Gazed = false;
            m_Fired = false;
        }

        void OnDestroy()
        {
            // This canvas is deliberately world-rooted so it can stay reachable while the head turns.
            if (m_CanvasRect != null)
                Destroy(m_CanvasRect.gameObject);
        }

        void Update()
        {
            if (!m_Gazed || m_Fired || m_Button == null || !m_Button.interactable) return;
            if (Time.unscaledTime - m_GazeStarted < k_DwellSeconds) return;
            m_Fired = true;
            m_Button.onClick.Invoke();
        }

    }

}
