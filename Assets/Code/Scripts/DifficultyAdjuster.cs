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
    public int maxNumberOfNpcs;
    public Range numberOfNpcs;
    public GameObject npcHolder;
    public bool isNPCEnabled,isTrainCondutorEnabled,isDelaysEnabled = true;
    public int timeOfDay = 3; // 1 = Random, 2 = Morning, 3 = Day, 4 = Evening/night
    public int ambientSoundLevel = 3; // 1 = Random, 2 = Low, 3 = Medium, 4 = High
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxNumberOfNpcs = npcHolder.transform.childCount;
        numberOfNpcs = new Range(0, maxNumberOfNpcs);
        for (int i = 0; i < maxNumberOfNpcs; i++)
        {
            npcHolder.transform.GetChild(i).gameObject.SetActive(false);
        }
    }

    
    public void activateNPCs()
    {
        if (isNPCEnabled)
        {
            int randomNumberOfNpcsActivation = Random.Range(0, numberOfNpcs.max + 1);//how many npcs to activate

            for (int i = 0; i < randomNumberOfNpcsActivation; i++)
            {
                int randomNpcIndex = Random.Range(0, maxNumberOfNpcs);//which npc to activate
                npcHolder.transform.GetChild(randomNpcIndex).gameObject.SetActive(true);
            }
        }
    }
    public void activateTrainConductor()
    {
        if (isTrainCondutorEnabled)
        {
            // Activate the train conductor NPC
            // Assuming the train conductor is the first child of npcHolder
            npcHolder.transform.GetChild(0).gameObject.SetActive(true);
        }
    }
    public void activateDelays()
    {
        if (isDelaysEnabled)
        {
            // this should add a delay mechanic to the game, such as increasing the time it takes for 
            // certain actions to complete or introducing random events that cause delays.
        }
    }
    public void adjustTimeOfDay()
    {
        // Adjust the time of day based on the timeOfDay variable
        // This could involve changing the lighting, skybox, and other visual elements to reflect the selected time of day.
    }
    public void adjustAmbientSound()
    {
        // Adjust the ambient sound level based on the ambientSoundLevel variable
        // This could involve changing the volume of background music, sound effects, and other audio elements to create a more immersive experience.
    }
}