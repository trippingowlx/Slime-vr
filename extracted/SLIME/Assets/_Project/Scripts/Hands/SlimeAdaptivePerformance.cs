using UnityEngine;

/// <summary>
/// Lightweight adaptive quality controller for mobile VR.
/// It reacts to sustained frame-time pressure rather than individual spikes.
/// It never raises quality above the level configured by the project.
/// </summary>
[DefaultExecutionOrder(-200)]
public sealed class SlimeAdaptivePerformance : MonoBehaviour
{
    const float k_SampleWindow = 2f;
    const float k_LowFpsThreshold = 48f;
    const float k_RecoveryFpsThreshold = 57f;
    const float k_ChangeDelay = 6f;

    ShadowQuality m_OriginalShadows;
    ShadowResolution m_OriginalShadowResolution;
    float m_OriginalShadowDistance;
    float m_OriginalLodBias;
    float m_SampleTime;
    float m_Elapsed;
    float m_ChangeTime;
    int m_Frames;
    int m_Level;
    bool m_Initialized;

    void Awake()
    {
        m_OriginalShadows = QualitySettings.shadows;
        m_OriginalShadowResolution = QualitySettings.shadowResolution;
        m_OriginalShadowDistance = QualitySettings.shadowDistance;
        m_OriginalLodBias = QualitySettings.lodBias;
        m_Initialized = true;
        Debug.Log("[SLIME Performance] Adaptive quality enabled.");
    }

    void Update()
    {
        m_Elapsed += Time.unscaledDeltaTime;
        m_SampleTime += Time.unscaledDeltaTime;
        m_Frames++;

        if (m_SampleTime < k_SampleWindow)
            return;

        float fps = m_Frames / Mathf.Max(0.001f, m_SampleTime);
        m_Frames = 0;
        m_SampleTime = 0f;

        if (Time.unscaledTime - m_ChangeTime < k_ChangeDelay)
            return;

        if (fps < k_LowFpsThreshold && m_Level < 2)
        {
            SetLevel(m_Level + 1);
            m_ChangeTime = Time.unscaledTime;
        }
        else if (fps > k_RecoveryFpsThreshold && m_Level > 0)
        {
            SetLevel(m_Level - 1);
            m_ChangeTime = Time.unscaledTime;
        }
    }

    void SetLevel(int level)
    {
        m_Level = Mathf.Clamp(level, 0, 2);

        if (m_Level == 0)
        {
            QualitySettings.shadows = m_OriginalShadows;
            QualitySettings.shadowResolution = m_OriginalShadowResolution;
            QualitySettings.shadowDistance = m_OriginalShadowDistance;
            QualitySettings.lodBias = m_OriginalLodBias;
        }
        else if (m_Level == 1)
        {
            QualitySettings.shadows = m_OriginalShadows == ShadowQuality.Disable
                ? ShadowQuality.Disable : ShadowQuality.HardOnly;
            QualitySettings.shadowResolution = ShadowResolution.Low;
            QualitySettings.shadowDistance = Mathf.Min(m_OriginalShadowDistance, 12f);
            QualitySettings.lodBias = Mathf.Min(m_OriginalLodBias, 0.8f);
        }
        else
        {
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.shadowDistance = 0f;
            QualitySettings.lodBias = Mathf.Min(m_OriginalLodBias, 0.55f);
        }

        Debug.Log($"[SLIME Performance] Adaptive quality level {m_Level} (0=original, 1=balanced, 2=performance).");
    }

    void OnDestroy()
    {
        if (!m_Initialized)
            return;

        QualitySettings.shadows = m_OriginalShadows;
        QualitySettings.shadowResolution = m_OriginalShadowResolution;
        QualitySettings.shadowDistance = m_OriginalShadowDistance;
        QualitySettings.lodBias = m_OriginalLodBias;
    }
}
