using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CardboardXR.Demos
{
    // Shows an app's tagline while gaze is on its tile and supports hands-free dwell selection.
    public class AppTileGaze : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] TMP_Text m_Target;
        [SerializeField] string m_Tagline;
        [SerializeField] string m_Prompt;
        [Header("Gaze selection")]
        [SerializeField, Min(0.25f)] float m_DwellSeconds = 1.4f;
        [SerializeField] bool m_DwellSelect = true;

        Button m_Button;
        float m_GazeStartedAt;
        bool m_IsGazed;
        bool m_Selected;

        public void Initialize(TMP_Text target, string tagline, string prompt)
        {
            m_Target = target;
            m_Tagline = tagline;
            m_Prompt = prompt;
        }

        void Awake() => m_Button = GetComponent<Button>();

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (m_Target != null)
                m_Target.text = m_Tagline;
            m_IsGazed = true;
            m_Selected = false;
            m_GazeStartedAt = Time.unscaledTime;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            m_IsGazed = false;
            m_Selected = false;
            if (m_Target != null && m_Target.text == m_Tagline)
                m_Target.text = m_Prompt;
        }

        void Update()
        {
            if (!m_DwellSelect || !m_IsGazed || m_Selected || m_Button == null ||
                !m_Button.interactable || !m_Button.gameObject.activeInHierarchy)
                return;

            if (Time.unscaledTime - m_GazeStartedAt < m_DwellSeconds)
                return;

            m_Selected = true;
            m_Button.onClick.Invoke();
        }

        void OnDisable()
        {
            m_IsGazed = false;
            m_Selected = false;
        }
    }
}
