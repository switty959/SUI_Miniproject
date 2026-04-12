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
    [SerializeField] private Material[] skyboxMaterials =  new Material[4]; // Array to hold different skybox materials for different times of day
    public Range numberOfNpcs;
    public int npcDensity = 3; // from 1 to 10, where 1 means no NPCs and 10 means maximum NPC density
    public GameObject npcHolder;
    public bool isNPCEnabled,isTrainCondutorEnabled,isDelaysEnabled = true;
    public int timeOfDay = 3; // 1 = Random, 2 = Morning, 3 = Day, 4 = Evening/night
    public int ambientSoundLevel = 3; // 1 = Random, 2 = Low, 3 = Medium, 4 = High
    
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
        if (isDelaysEnabled)
        {
            // this should add a delay mechanic to the game, such as increasing the time it takes for 
            // certain actions to complete or introducing random events that cause delays.
        }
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
        // Adjust the ambient sound level based on the ambientSoundLevel variable
        // This could involve changing the volume of background music, sound effects, and other audio elements to create a more immersive experience.
    }
    public void AdjustDifficulty()
    {
        activateNPCs();
        activateTrainConductor();
        activateDelays();
        adjustTimeOfDay();
        adjustAmbientSound();
    }
}