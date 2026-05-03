using TMPro;
using UnityEngine;

public class DifficultyControlPanelBridge : MonoBehaviour
{
    [SerializeField] private DifficultyAdjuster difficultyAdjuster;
    [SerializeField] private bool autoApplyOnChange = true;
    [SerializeField] private bool playButtonSound = true;
    [Header("Switch Labels")]
    [SerializeField] private TMP_Text npcSwitchLabel;
    [SerializeField] private TMP_Text delaySwitchLabel;
    [SerializeField] private TMP_Text conductorSwitchLabel;
    [Header("Lever Labels")]
    [SerializeField] private TMP_Text npcLeverLabel;
    [SerializeField] private TMP_Text ambientLeverLabel;
    [SerializeField] private TMP_Text delayLeverLabel;
    [Header("Daytime Button Labels")]
    [SerializeField] private TMP_Text randomDayLabel;
    [SerializeField] private TMP_Text morningLabel;
    [SerializeField] private TMP_Text dayLabel;
    [SerializeField] private TMP_Text eveningLabel;
    // For each switch, set the HVR step index that means ON (the other step = OFF).
    // Step 0 = forward/up position, step 1 = backward/down position.
    private int npcSwitchOnStep = 1;
    private int delaySwitchOnStep = 1;
    private int conductorSwitchOnStep = 1;
    // For each 10-step lever, set the HVR step index reported at each physical end.
    // Min step = level 1 end, Max step = level 10 end.
    private int npcLeverMinStep = 0;
    private int npcLeverMaxStep = 9;
    private int ambientLeverMinStep = 0;
    private int ambientLeverMaxStep = 9;
    private int delayLeverMinStep = 0;
    private int delayLeverMaxStep = 13;

    private string _npcLeverOriginalText;
    private string _ambientLeverOriginalText;
    private string _delayLeverOriginalText;

    private void Awake()
    {
        if (difficultyAdjuster == null)
        {
            difficultyAdjuster = FindFirstObjectByType<DifficultyAdjuster>();
        }
    }

    private void Start()
    {
        if (npcLeverLabel != null) _npcLeverOriginalText = npcLeverLabel.text;
        if (ambientLeverLabel != null) _ambientLeverOriginalText = ambientLeverLabel.text;
        if (delayLeverLabel != null) _delayLeverOriginalText = delayLeverLabel.text;
    }

    // Call this from a physical start/apply button when you want to push all changes at once.
    public void ApplyDifficultyNow()
    {
        if (!TryGetAdjuster()) return;
        // PlayFeedback(); // Let HVR scripts handle audio
        difficultyAdjuster.AdjustDifficulty();
    }

    // Call this from the "Start Simulation" button — applies settings then warps NPCs to their waypoints.
    public void StartSimulation()
    {
        if (!TryGetAdjuster()) return;
        // PlayFeedback(); // Let HVR scripts handle audio
        difficultyAdjuster.AdjustDifficulty();
        difficultyAdjuster.LaunchSimulation();
    }

    public void SetOverallDifficultyFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;
        int step = Mathf.RoundToInt(normalizedValue);
        int npcLevel = NormalizeLeverStepToLevel(step, npcLeverMinStep, npcLeverMaxStep);
        difficultyAdjuster.SetNpcDensity(npcLevel);
        difficultyAdjuster.SetAmbientSoundLevel(NormalizeLeverStepToLevel(step, ambientLeverMinStep, ambientLeverMaxStep));
        difficultyAdjuster.SetDelayMinutesNormalized(NormalizeStep(step, delayLeverMinStep, delayLeverMaxStep));
        ApplyIfEnabled(false);
    }

    public void SetNpcDensityFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;
        int level = NormalizeLeverStepToLevel(Mathf.RoundToInt(normalizedValue), npcLeverMinStep, npcLeverMaxStep);
            difficultyAdjuster.SetNpcDensity(level);
            difficultyAdjuster.ActivateNPCs();
        if (npcLeverLabel != null) npcLeverLabel.text = _npcLeverOriginalText + ": " + difficultyAdjuster.ActiveNpcCount;
        ApplyIfEnabled(true);
    }

    public void SetNpcDensityFromStep(int stepIndex)
    {
        if (!TryGetAdjuster()) return;
        int level = NormalizeLeverStepToLevel(stepIndex, npcLeverMinStep, npcLeverMaxStep);
            difficultyAdjuster.SetNpcDensity(level);
            difficultyAdjuster.ActivateNPCs();
        if (npcLeverLabel != null) npcLeverLabel.text = _npcLeverOriginalText + ": " + difficultyAdjuster.ActiveNpcCount;
        ApplyIfEnabled(true);
    }

    public void SetAmbientSoundFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;
        int level = NormalizeLeverStepToLevel(Mathf.RoundToInt(normalizedValue), ambientLeverMinStep, ambientLeverMaxStep);
            difficultyAdjuster.SetAmbientSoundLevel(level);
            difficultyAdjuster.AdjustAmbientSound();
        if (ambientLeverLabel != null) ambientLeverLabel.text = _ambientLeverOriginalText + ": " + level;
        ApplyIfEnabled(false);
    }

    public void SetAmbientSoundFromStep(int stepIndex)
    {
        if (!TryGetAdjuster()) return;
        int level = NormalizeLeverStepToLevel(stepIndex, ambientLeverMinStep, ambientLeverMaxStep);
            difficultyAdjuster.SetAmbientSoundLevel(level);
            difficultyAdjuster.AdjustAmbientSound();
        if (ambientLeverLabel != null) ambientLeverLabel.text = _ambientLeverOriginalText + ": " + level;
        ApplyIfEnabled(false);
    }

    public void SetDelayStrengthFromLever(float normalizedValue)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetDelayEnabled(true);
        float normalized = NormalizeStep(Mathf.RoundToInt(normalizedValue), delayLeverMinStep, delayLeverMaxStep);
            difficultyAdjuster.SetDelayMinutesNormalized(normalized);
            difficultyAdjuster.ActivateDelays();
        if (delayLeverLabel != null) delayLeverLabel.text = _delayLeverOriginalText + ": " + difficultyAdjuster.SelectedDelayMinutes + " minutes";
        ApplyIfEnabled(false);
    }

    public void SetDelayStrengthFromStep(int stepIndex)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetDelayEnabled(true);
        float normalized = NormalizeStep(stepIndex, delayLeverMinStep, delayLeverMaxStep);
            difficultyAdjuster.SetDelayMinutesNormalized(normalized);
            difficultyAdjuster.ActivateDelays();
        if (delayLeverLabel != null) delayLeverLabel.text = _delayLeverOriginalText + ": " + difficultyAdjuster.SelectedDelayMinutes + " minutes";
        ApplyIfEnabled(false);
    }

    public void SetDelaysEnabled(bool enabled)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetDelayEnabled(enabled);
        if (delaySwitchLabel != null)
            delaySwitchLabel.color = enabled ? Color.green : Color.black;
        difficultyAdjuster.ActivateDelays();
    }

    public void SetDelaysEnabledFromStep(int stepIndex)
    {
        SetDelaysEnabled(stepIndex != 0);
    }

    public void EnableDelays()
    {
        SetDelaysEnabled(true);
    }

    public void DisableDelays()
    {
        SetDelaysEnabled(false);
    }

    public void SetNpcEnabled(bool enabled)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetNpcEnabled(enabled);
        if (npcSwitchLabel != null)
            npcSwitchLabel.color = enabled ? Color.green : Color.black;
        difficultyAdjuster.ActivateNPCs();
    }

    public void SetNpcEnabledFromStep(int stepIndex)
    {
        SetNpcEnabled(stepIndex != 0);
    }

    public void EnableNpc()
    {
        SetNpcEnabled(true);
    }

    public void DisableNpc()
    {
        SetNpcEnabled(false);
    }

    public void SetTrainConductorEnabled(bool enabled)
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetTrainConductorEnabled(enabled);
        if (conductorSwitchLabel != null)
            conductorSwitchLabel.color = enabled ? Color.green : Color.black;
        difficultyAdjuster.ActivateTrainConductor();
    }

    public void SetTrainConductorEnabledFromStep(int stepIndex)
    {
        SetTrainConductorEnabled(stepIndex != 0);
    }

    public void EnableTrainConductor()
    {
        SetTrainConductorEnabled(true);
    }

    public void DisableTrainConductor()
    {
        SetTrainConductorEnabled(false);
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
        HighlightDayTimeButton(value);
        difficultyAdjuster.AdjustTimeOfDay();
    }

    private void HighlightDayTimeButton(int value)
    {
        if (randomDayLabel != null) randomDayLabel.color = value == 1 ? Color.green : Color.black;
        if (morningLabel != null)   morningLabel.color   = value == 2 ? Color.green : Color.black;
        if (dayLabel != null)       dayLabel.color       = value == 3 ? Color.green : Color.black;
        if (eveningLabel != null)   eveningLabel.color   = value == 5 ? Color.green : Color.black;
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
        ApplyIfEnabled(true);
    }

    public void DecreaseNpcDensity()
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetNpcDensity(difficultyAdjuster.npcDensity - 1);
        ApplyIfEnabled(true);
    }

    public void IncreaseAmbientLevel()
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetAmbientSoundLevel(difficultyAdjuster.ambientSoundLevel + 1);
        ApplyIfEnabled(false);
    }

    public void DecreaseAmbientLevel()
    {
        if (!TryGetAdjuster()) return;
        difficultyAdjuster.SetAmbientSoundLevel(difficultyAdjuster.ambientSoundLevel - 1);
        ApplyIfEnabled(false);
    }

    private bool TryGetAdjuster()
    {
        if (difficultyAdjuster != null)
        {
            return true;
        }

        difficultyAdjuster = FindFirstObjectByType<DifficultyAdjuster>();
        if (difficultyAdjuster == null)
        {
            Debug.LogWarning("DifficultyControlPanelBridge could not find DifficultyAdjuster in the scene.");
            return false;
        }

        return true;
    }


    // Overload: only update all when requested
    private void ApplyIfEnabled(bool updateAll)
    {
        if (autoApplyOnChange)
        {
            if (updateAll)
                difficultyAdjuster.AdjustDifficulty();
            else
                difficultyAdjuster.RefreshDebugOverview();
        }
    }
    

    private void PlayFeedback()
    {
        if (!playButtonSound) return;
        if (AudioManager.instance == null || AudioManager.instance.buttonPress == null) return;

        AudioManager.instance.PressButton(AudioManager.instance.buttonPress);
    }

    // Maps a raw HVR step index to a 1..10 difficulty level using the configured lever endpoints.
    private int NormalizeLeverStepToLevel(int stepIndex, int minStep, int maxStep)
    {
        float t = NormalizeStep(stepIndex, minStep, maxStep);
        return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(1f, 10f, t)), 1, 10);
    }

    // Maps a raw HVR step index to 0..1 using the configured lever endpoints.
    private static float NormalizeStep(int stepIndex, int minStep, int maxStep)
    {
        if (maxStep == minStep) return 0f;
        return Mathf.Clamp01((float)(stepIndex - minStep) / (maxStep - minStep));
    }


}
