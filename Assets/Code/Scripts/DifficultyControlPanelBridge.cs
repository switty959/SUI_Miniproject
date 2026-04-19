using UnityEngine;

public class DifficultyControlPanelBridge : MonoBehaviour
{
    [SerializeField] private DifficultyAdjuster difficultyAdjuster;
    [SerializeField] private bool autoApplyOnChange = true;
    [SerializeField] private bool playButtonSound = true;

    private void Awake()
    {
        if (difficultyAdjuster == null)
        {
            difficultyAdjuster = FindObjectOfType<DifficultyAdjuster>();
        }
    }

    // Call this from a physical start/apply button when you want to push all changes at once.
    public void ApplyDifficultyNow()
    {
        if (!TryGetAdjuster()) return;
        PlayFeedback();
        difficultyAdjuster.AdjustDifficulty();
    }

    // Lever input should be normalized to 0..1.
    public void SetOverallDifficultyFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;

        int level = ToDifficultyLevel(normalizedValue);
        difficultyAdjuster.SetNpcDensity(level);
        difficultyAdjuster.SetAmbientSoundLevel(level);
        difficultyAdjuster.SetDelayRangeFromDifficultyLevel(level);

        ApplyIfEnabled();
    }

    public void SetNpcDensityFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetNpcDensity(ToDifficultyLevel(normalizedValue));
        ApplyIfEnabled();
    }

    public void SetAmbientSoundFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetAmbientSoundLevel(ToDifficultyLevel(normalizedValue));
        ApplyIfEnabled();
    }

    public void SetDelayStrengthFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetDelayEnabled(true);
        difficultyAdjuster.SetDelayRangeFromDifficultyLevel(ToDifficultyLevel(normalizedValue));
        ApplyIfEnabled();
    }

    public void SetDelaysEnabled(bool enabled)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetDelayEnabled(enabled);
        ApplyIfEnabled();
    }

    public void SetTimeOfDay(int value)
    {
        if (!TryGetAdjuster())
        {
            Debug.LogWarning($"DifficultyControlPanelBridge.SetTimeOfDay({value}) ignored because no DifficultyAdjuster was found.", this);
            return;
        }

        Debug.Log($"DifficultyControlPanelBridge.SetTimeOfDay called with value {value}.", this);
        difficultyAdjuster.SetTimeOfDayValue(value);
        ApplyIfEnabled();
    }

    // No-arg wrappers are safer for UnityEvent<HVRPhysicsButton> static bindings.
    public void SetTimeOfDayRandom()
    {
        SetTimeOfDay(1);
    }

    public void SetTimeOfDayMorning()
    {
        SetTimeOfDay(2);
    }

    public void SetTimeOfDayDay()
    {
        SetTimeOfDay(3);
    }

    public void SetTimeOfDayEvening()
    {
        SetTimeOfDay(5);
    }

    public void IncreaseNpcDensity()
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetNpcDensity(difficultyAdjuster.npcDensity + 1);
        ApplyIfEnabled();
    }

    public void DecreaseNpcDensity()
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetNpcDensity(difficultyAdjuster.npcDensity - 1);
        ApplyIfEnabled();
    }

    public void IncreaseAmbientLevel()
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetAmbientSoundLevel(difficultyAdjuster.ambientSoundLevel + 1);
        ApplyIfEnabled();
    }

    public void DecreaseAmbientLevel()
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetAmbientSoundLevel(difficultyAdjuster.ambientSoundLevel - 1);
        ApplyIfEnabled();
    }

    private bool TryGetAdjuster()
    {
        if (difficultyAdjuster != null)
        {
            return true;
        }

        difficultyAdjuster = FindObjectOfType<DifficultyAdjuster>();
        if (difficultyAdjuster == null)
        {
            Debug.LogWarning("DifficultyControlPanelBridge could not find DifficultyAdjuster in the scene.");
            return false;
        }

        return true;
    }

    private void ApplyIfEnabled()
    {
        PlayFeedback();

        if (autoApplyOnChange)
        {
            difficultyAdjuster.AdjustDifficulty();
        }
    }

    private void PlayFeedback()
    {
        if (!playButtonSound) return;
        if (AudioManager.instance == null || AudioManager.instance.buttonPress == null) return;

        AudioManager.instance.PressButton(AudioManager.instance.buttonPress);
    }

    private static int ToDifficultyLevel(float normalizedValue)
    {
        float t = Mathf.Clamp01(normalizedValue);
        return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(1f, 10f, t)), 1, 10);
    }
}
