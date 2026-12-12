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
    public sealed class HomeLauncherGazeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        const float k_DwellSeconds = 1.35f;
        const float k_Distance = 0.82f;
        const float k_RightOffset = 0.28f;
        const float k_DownOffset = 0.25f;

        Transform m_Head;
        RectTransform m_CanvasRect;
        Button m_Button;
        bool m_Gazed;
        bool m_Fired;
        float m_GazeStarted;

        public void Initialize(HeadPoseFusion fusion)
        {
            if (fusion == null || m_CanvasRect != null) return;
            m_Head = fusion.transform;

            var canvasObject = new GameObject("SLIME Home Gaze Target", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GazeCanvas));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50;
            m_CanvasRect = (RectTransform)canvasObject.transform;
            m_CanvasRect.sizeDelta = new Vector2(180f, 64f);
            m_CanvasRect.localScale = Vector3.one * 0.001f;

            var buttonObject = new GameObject("Home Button", typeof(RectTransform), typeof(Image), typeof(Button), typeof(HomeLauncherGazeButtonTarget));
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
            m_Button.onClick.AddListener(SettingsPanelHub.Open);

            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            var labelRect = (RectTransform)labelObject.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(8f, 4f);
            labelRect.offsetMax = new Vector2(-8f, -4f);
            var label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = "⌂   HOME";
            label.fontSize = 25f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color(0.32f, 1f, 0.86f, 1f);
            label.raycastTarget = false;

            // The gaze pointer uses GazeCanvas's custom world-space raycast, not a screen raycaster.
            var target = buttonObject.GetComponent<HomeLauncherGazeButtonTarget>();
            target.Initialize(this);
        }

        void LateUpdate()
        {
            if (m_Head == null || m_CanvasRect == null) return;
            var right = m_Head.right * k_RightOffset;
            var down = -m_Head.up * k_DownOffset;
            var forward = m_Head.forward * k_Distance;
            var position = m_Head.position + right + down + forward;
            m_CanvasRect.SetPositionAndRotation(position, Quaternion.LookRotation(m_Head.position - position, Vector3.up));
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

        void Update()
        {
            if (!m_Gazed || m_Fired || m_Button == null || !m_Button.interactable) return;
            if (Time.unscaledTime - m_GazeStarted < k_DwellSeconds) return;
            m_Fired = true;
            m_Button.onClick.Invoke();
        }

        // Small forwarding component so pointer enter/exit on the button reaches the dwell controller.
        public sealed class HomeLauncherGazeButtonTarget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        {
            HomeLauncherGazeButton m_Owner;
            public void Initialize(HomeLauncherGazeButton owner) => m_Owner = owner;
            public void OnPointerEnter(PointerEventData eventData) => m_Owner?.OnPointerEnter(eventData);
            public void OnPointerExit(PointerEventData eventData) => m_Owner?.OnPointerExit(eventData);
        }
    }
}