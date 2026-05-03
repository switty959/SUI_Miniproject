using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Range
{
    public int min;
    public int max;
    public Range(int min, int max) { this.min = min; this.max = max; }
}

public class DifficultyAdjuster : MonoBehaviour
{
    // Global delay state read by other systems (e.g., departure board/spawn timing).
    public static bool DelaysEnabled { get; private set; }
    public static int CurrentDelayMinutes { get; private set; }
    public static float CurrentDelaySeconds => CurrentDelayMinutes * 60f;

    [SerializeField] private Material[] skyboxMaterials =  new Material[4]; // Array to hold different skybox materials for different times of day
    [SerializeField, Range(1, 29)] private int minDelayMinutes = 1;
    [SerializeField, Range(1, 29)] private int maxDelayMinutes = 29;
    [SerializeField, Range(1, 29)] private int selectedDelayMinutes = 1;
    public int SelectedDelayMinutes => selectedDelayMinutes;
    public Range numberOfNpcs;
    public int npcDensity = 3; // from 1 to 10, where 1 means no NPCs and 10 means maximum NPC density
    public GameObject npcHolder;
    [Tooltip("Optional: assign a Transform to use as the center of the NPC preview area.")]
    public Transform npcPreviewRoot;
    [Tooltip("Space between each NPC in the preview area.")]
    public float npcPreviewSpacing = 1f;
    public Transform conductorPreviewSlot;
    private GameObject _conductorPreviewInstance;
    private readonly List<GameObject> _previewInstances = new List<GameObject>();
    public int ActiveNpcCount => npcHolder != null ? Mathf.RoundToInt((npcDensity / 10f) * (npcHolder.transform.childCount - 1)) : 0;
    public bool isNPCEnabled = true, isTrainCondutorEnabled = true, isDelaysEnabled = true;
    public int timeOfDay = 3; // 1 = Random, 2 = Morning, 3 = Day, 4 = Evening/night
    public int ambientSoundLevel = 3; // 1 to 10, where 1 is the quietest ambience and 10 is the loudest
    [Header("Debug Overview")]
    [SerializeField] private bool debugNpcEnabled;
    [SerializeField] private bool debugTrainConductorEnabled;
    [SerializeField] private int debugNpcDensity;
    [SerializeField] private int debugAmbientSoundLevel;
    [SerializeField] private int debugTimeOfDay;
    [SerializeField] private bool debugDelaysEnabled;
    [SerializeField] private int debugSelectedDelayMinutes;
    [SerializeField, TextArea(3, 6)] private string debugSummary;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void ActivateNPCs()
    {
        if (npcHolder == null)
        {
            Debug.LogWarning("NPC Holder is not assigned in the inspector.");
            return;
        }

        // Child 0 is reserved for the train conductor and is managed separately.
        int npcCount = npcHolder.transform.childCount - 1;
        // Keep all real NPCs deactivated — they will be activated by LaunchSimulation
        for (int i = 0; i < npcCount; i++)
            npcHolder.transform.GetChild(i + 1).gameObject.SetActive(false);

        SpawnPreviewNPCs();
    }

    void SpawnPreviewNPCs()
    {
        // Destroy any existing preview clones
        foreach (var inst in _previewInstances)
            if (inst != null) Destroy(inst);
        _previewInstances.Clear();

        if (!isNPCEnabled || npcHolder == null || npcPreviewRoot == null) return;

        // Clone directly from npcHolder children (child 0 is conductor, skip it)
        int npcCount = npcHolder.transform.childCount - 1;
        if (npcCount <= 0) return;

        int npcsToShow = Mathf.RoundToInt((npcDensity / 10f) * npcCount);
        npcsToShow = Mathf.Clamp(npcsToShow, 0, npcCount);

        // Shuffle indices (Fisher-Yates)
        int[] indices = new int[npcCount];
        for (int i = 0; i < npcCount; i++) indices[i] = i + 1;
        for (int i = npcCount - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = indices[i]; indices[i] = indices[j]; indices[j] = tmp;
        }

        float clutterFactor = 0.33f; // Lower = more cluttered
        float xSpacing = npcPreviewSpacing * clutterFactor;
        float totalWidth = (npcsToShow - 1) * xSpacing;
        float zigzagDepth = npcPreviewSpacing * 0.25f; // Less pronounced zigzag, closer to center
        for (int i = 0; i < npcsToShow; i++)
        {
            float xOffset = -totalWidth / 2f + i * xSpacing;
            float zOffset = ((i % 2 == 0) ? zigzagDepth : -zigzagDepth); // Alternate forward/back, but less distance
            Vector3 pos = npcPreviewRoot.position + npcPreviewRoot.right * xOffset + npcPreviewRoot.forward * zOffset;
            GameObject source = npcHolder.transform.GetChild(indices[i]).gameObject;
            GameObject clone = Instantiate(source, pos, npcPreviewRoot.rotation);
            // Strip NavMeshAgent and NavMeshMover so the clone doesn't try to navigate
            var agent = clone.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null) Destroy(agent);
            var mover = clone.GetComponent<NavMeshMover>();
            if (mover != null) Destroy(mover);
            clone.SetActive(true);
            _previewInstances.Add(clone);
        }
    }

    public void ActivateTrainConductor()
    {
        if (npcHolder == null || npcHolder.transform.childCount == 0) return;
        var conductor = npcHolder.transform.GetChild(0);
        // Keep real conductor deactivated; show a clone at the preview slot
        conductor.gameObject.SetActive(false);

        if (_conductorPreviewInstance != null) Destroy(_conductorPreviewInstance);
        if (!isTrainCondutorEnabled || conductorPreviewSlot == null) return;

        _conductorPreviewInstance = Instantiate(conductor.gameObject, conductorPreviewSlot.position, conductorPreviewSlot.rotation);
        var agent = _conductorPreviewInstance.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) Destroy(agent);
        var mover = _conductorPreviewInstance.GetComponent<NavMeshMover>();
        if (mover != null) Destroy(mover);
        _conductorPreviewInstance.SetActive(true);
    }
    public void ActivateDelays()
    {
        if (!isDelaysEnabled)
        {
            DelaysEnabled = false;
            CurrentDelayMinutes = 0;
            return;
        }

        DelaysEnabled = true;

        int safeMin = Mathf.Clamp(minDelayMinutes, 1, 29);
        int safeMax = Mathf.Clamp(maxDelayMinutes, 1, 29);
        if (safeMin > safeMax)
        {
            int temp = safeMin;
            safeMin = safeMax;
            safeMax = temp;
        }

        CurrentDelayMinutes = Mathf.Clamp(selectedDelayMinutes, safeMin, safeMax);
    }
    public void AdjustTimeOfDay()
    {
        switch (timeOfDay)
        {
            case 1: // Random
                int randomNumber= Random.Range(0, 4); // Randomly select between Morning, Day, and Evening/night
                RenderSettings.skybox = skyboxMaterials[randomNumber]; // Set the skybox based on the randomly selected time of day
                break;
            case 2: // Morning
            RenderSettings.skybox = skyboxMaterials[0];
                // Set the time of day to morning
                break;
            case 3: // Day
                RenderSettings.skybox = skyboxMaterials[1];
                // Set the time of day to day
                break;
            case 4: // Sunset
                RenderSettings.skybox = skyboxMaterials[2];
                // Set the time of day to sunset
                break;
            case 5: // Evening/night
                RenderSettings.skybox = skyboxMaterials[3];
                // Set the time of day to evening/night
                break;
            
        }
        // Adjust the time of day based on the timeOfDay variable
        // This could involve changing the lighting, skybox, and other visual elements to reflect the selected time of day.
    }
    public void AdjustAmbientSound()
    {
        if (AudioManager.instance == null || AudioManager.instance.allAroundAudioSource == null)
        {
            Debug.LogWarning("AudioManager or allAroundAudioSource is missing. Cannot adjust ambient sound.");
            return;
        }

        const float minAmbientVolume = 0.20f;
        const float maxAmbientVolume = 0.75f;

        int clampedLevel = Mathf.Clamp(ambientSoundLevel, 1, 10);
        float normalizedLevel = (clampedLevel - 1) / 9f;
        float targetVolume = Mathf.Lerp(minAmbientVolume, maxAmbientVolume, normalizedLevel);

        AudioManager.instance.allAroundAudioSource.volume = targetVolume;
    }

    private void Awake()
    {
        RefreshDebugOverview();
    }

    private void Start()
    {
        AdjustDifficulty();
    }

    public void AdjustDifficulty()
    {
        Debug.Log($"AdjustDifficulty applying: timeOfDay={timeOfDay}, npcDensity={npcDensity}, ambientSoundLevel={ambientSoundLevel}, delaysEnabled={isDelaysEnabled}, delayRange={minDelayMinutes}-{maxDelayMinutes}, selectedDelay={selectedDelayMinutes}", this);
        ActivateNPCs();
        ActivateTrainConductor();
        ActivateDelays();
        AdjustTimeOfDay();
        AdjustAmbientSound();
        RefreshDebugOverview();
    }

    /// <summary>Destroys preview clones and activates the real NPCs at their first waypoints.</summary>
    public void LaunchSimulation()
    {
        // Destroy NPC preview clones
        foreach (var inst in _previewInstances)
            if (inst != null) Destroy(inst);
        _previewInstances.Clear();

        // Destroy conductor preview clone — real conductor stays inactive until player boards
        if (_conductorPreviewInstance != null) Destroy(_conductorPreviewInstance);

        // Activate real NPCs
        if (npcHolder == null || !isNPCEnabled) return;
        int npcCount = npcHolder.transform.childCount - 1;
        int npcsToActivate = Mathf.RoundToInt((npcDensity / 10f) * npcCount);

        // Shuffle indices
        int[] indices = new int[npcCount];
        for (int i = 0; i < npcCount; i++) indices[i] = i + 1;
        for (int i = npcCount - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int tmp = indices[i]; indices[i] = indices[j]; indices[j] = tmp;
        }

        for (int i = 0; i < npcsToActivate; i++)
        {
            var npc = npcHolder.transform.GetChild(indices[i]);
            npc.gameObject.SetActive(true);
            var mover = npc.GetComponent<NavMeshMover>();
            if (mover != null) mover.WarpToFirstWaypoint();
        }
    }

    public void SetNpcDensity(int level)
    {
        npcDensity = Mathf.Clamp(level, 1, 10);
        RefreshDebugOverview();
        AdjustDifficulty();
    }

    public void SetAmbientSoundLevel(int level)
    {
        ambientSoundLevel = Mathf.Clamp(level, 1, 10);
        RefreshDebugOverview();
    }

    public void SetNpcEnabled(bool enabled)
    {
        isNPCEnabled = enabled;
        RefreshDebugOverview();
        AdjustDifficulty();
    }

    public void SetTrainConductorEnabled(bool enabled)
    {
        isTrainCondutorEnabled = enabled;
        RefreshDebugOverview();
    }

    public void SetTimeOfDayValue(int value)
    {
        timeOfDay = Mathf.Clamp(value, 1, 5);
        Debug.Log($"DifficultyAdjuster timeOfDay set to {timeOfDay} (input {value}).", this);
        RefreshDebugOverview();
    }

    public void SetDelayEnabled(bool enabled)
    {
        isDelaysEnabled = enabled;
        RefreshDebugOverview();
    }

    public void SetDelayRangeMinutes(int minMinutes, int maxMinutes)
    {
        int safeMin = Mathf.Clamp(minMinutes, 1, 29);
        int safeMax = Mathf.Clamp(maxMinutes, 1, 29);

        if (safeMin > safeMax)
        {
            int temp = safeMin;
            safeMin = safeMax;
            safeMax = temp;
        }

        minDelayMinutes = safeMin;
        maxDelayMinutes = safeMax;
        selectedDelayMinutes = Mathf.Clamp(selectedDelayMinutes, minDelayMinutes, maxDelayMinutes);
        RefreshDebugOverview();
    }

    public void SetDelayMinutesNormalized(float normalizedValue)
    {
        int safeMin = Mathf.Clamp(minDelayMinutes, 1, 29);
        int safeMax = Mathf.Clamp(maxDelayMinutes, 1, 29);

        if (safeMin > safeMax)
        {
            int temp = safeMin;
            safeMin = safeMax;
            safeMax = temp;
        }

        selectedDelayMinutes = Mathf.RoundToInt(Mathf.Lerp(safeMin, safeMax, Mathf.Clamp01(normalizedValue)));
        RefreshDebugOverview();
    }

    public void SetDelayMinutesFromDifficultyLevel(int level)
    {
        int clampedLevel = Mathf.Clamp(level, 1, 10);
        float t = (clampedLevel - 1) / 9f;
        SetDelayMinutesNormalized(t);
    }

    public void SetDelayRangeFromDifficultyLevel(int level)
    {
        SetDelayMinutesFromDifficultyLevel(level);
    }

    private void OnValidate()
    {
        RefreshDebugOverview();
    }

    public void RefreshDebugOverview()
    {
        minDelayMinutes = Mathf.Clamp(minDelayMinutes, 1, 29);
        maxDelayMinutes = Mathf.Clamp(maxDelayMinutes, 1, 29);

        if (minDelayMinutes > maxDelayMinutes)
        {
            int temp = minDelayMinutes;
            minDelayMinutes = maxDelayMinutes;
            maxDelayMinutes = temp;
        }

        selectedDelayMinutes = Mathf.Clamp(selectedDelayMinutes, minDelayMinutes, maxDelayMinutes);

        debugNpcEnabled = isNPCEnabled;
        debugTrainConductorEnabled = isTrainCondutorEnabled;
        debugNpcDensity = npcDensity;
        debugAmbientSoundLevel = ambientSoundLevel;
        debugTimeOfDay = timeOfDay;
        debugDelaysEnabled = isDelaysEnabled;
        debugSelectedDelayMinutes = selectedDelayMinutes;

        debugSummary =
            $"NPC Enabled: {debugNpcEnabled}\n" +
            $"Train Conductor Enabled: {debugTrainConductorEnabled}\n" +
            $"NPC Density: {debugNpcDensity}\n" +
            $"Ambient Sound Level: {debugAmbientSoundLevel}\n" +
            $"Time Of Day: {debugTimeOfDay}\n" +
            $"Delays Enabled: {debugDelaysEnabled}\n" +
            $"Selected Delay: {debugSelectedDelayMinutes} min";
    }
}