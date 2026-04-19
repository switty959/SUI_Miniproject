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
    public Range numberOfNpcs;
    public int npcDensity = 3; // from 1 to 10, where 1 means no NPCs and 10 means maximum NPC density
    public GameObject npcHolder;
    public bool isNPCEnabled,isTrainCondutorEnabled,isDelaysEnabled = true;
    public int timeOfDay = 3; // 1 = Random, 2 = Morning, 3 = Day, 4 = Evening/night
    public int ambientSoundLevel = 3; // 1 to 10, where 1 is the quietest ambience and 10 is the loudest
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void activateNPCs()
    {
        
        if (isNPCEnabled)
        {
            if (npcHolder!= null)
            {
                for (int i = 0; i < npcHolder.transform.childCount; i++)
                {
                    npcHolder.transform.GetChild(i).gameObject.SetActive(false);
                }
                int npcCount = npcHolder.transform.childCount;
                if(npcCount >0)
                {
                    int npcsToActivate = Mathf.RoundToInt((npcDensity / 10f) * npcCount);

                    // Build a shuffled list of indices (Fisher-Yates)
                    int[] indices = new int[npcCount];
                    for (int i = 0; i < npcCount; i++) indices[i] = i;
                    for (int i = npcCount - 1; i > 0; i--)
                    {
                        int j = Random.Range(0, i + 1);
                        int temp = indices[i];
                        indices[i] = indices[j];
                        indices[j] = temp;
                    }

                    for (int i = 0; i < npcsToActivate; i++)
                    {
                        npcHolder.transform.GetChild(indices[i]).gameObject.SetActive(true);
                    }
                }
            }
            else
            {
                Debug.LogWarning("NPC Holder is not assigned in the inspector.");
                return;
            }
       
        }
    }
    void activateTrainConductor()
    {
        if (isTrainCondutorEnabled)
        {
            // Activate the train conductor NPC
            // Assuming the train conductor is the first child of npcHolder
            npcHolder.transform.GetChild(0).gameObject.SetActive(true);
        }
    }
    void activateDelays()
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

        // Pick one delay window for this difficulty session.
        CurrentDelayMinutes = Random.Range(safeMin, safeMax + 1);
    }
    void adjustTimeOfDay()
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
    void adjustAmbientSound()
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
    public void AdjustDifficulty()
    {
        Debug.Log($"AdjustDifficulty applying: timeOfDay={timeOfDay}, npcDensity={npcDensity}, ambientSoundLevel={ambientSoundLevel}, delaysEnabled={isDelaysEnabled}, delayRange={minDelayMinutes}-{maxDelayMinutes}", this);
        activateNPCs();
        activateTrainConductor();
        activateDelays();
        adjustTimeOfDay();
        adjustAmbientSound();
    }

    public void SetNpcDensity(int level)
    {
        npcDensity = Mathf.Clamp(level, 1, 10);
    }

    public void SetAmbientSoundLevel(int level)
    {
        ambientSoundLevel = Mathf.Clamp(level, 1, 10);
    }

    public void SetTimeOfDayValue(int value)
    {
        timeOfDay = Mathf.Clamp(value, 1, 5);
        Debug.Log($"DifficultyAdjuster timeOfDay set to {timeOfDay} (input {value}).", this);
    }

    public void SetDelayEnabled(bool enabled)
    {
        isDelaysEnabled = enabled;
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
    }

    public void SetDelayRangeFromDifficultyLevel(int level)
    {
        int clampedLevel = Mathf.Clamp(level, 1, 10);
        float t = (clampedLevel - 1) / 9f;

        // Lower levels produce smaller delays, higher levels widen and shift the delay range upward.
        int computedMax = Mathf.RoundToInt(Mathf.Lerp(5f, 29f, t));
        int computedMin = Mathf.RoundToInt(Mathf.Lerp(1f, 20f, t));

        SetDelayRangeMinutes(computedMin, computedMax);
    }
}