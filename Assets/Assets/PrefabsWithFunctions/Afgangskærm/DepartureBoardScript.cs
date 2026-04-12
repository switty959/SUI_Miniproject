using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using Unity.Collections;
using UnityEngine.UI;

public class DepartureBoardScript : MonoBehaviour
{
  
    private float changeInterval = 60f; // Change the time in gamemanager
    public int lastSpawnedTrainID;

    private List<TextMeshProUGUI> stationNameTextList;
    private List<TextMeshProUGUI> trackNumberTextList;
    private List<Image> imageRendererList;
    private List<TextMeshProUGUI> timeRemainingTextList; // List for time remaining on each row.
    private List<int> currentDepartureIndices;
    private float timer;
    public bool canSpawn;

    [SerializeField]
    private Transform departurePanel;
    

    public bool firstSpawn;

    private float GetDelaySeconds()
    {
        // If difficulty has not been applied yet, default to no delay.
        return DifficultyAdjuster.DelaysEnabled ? DifficultyAdjuster.CurrentDelaySeconds : 0f;
    }

    private int GetDelayMinutes()
    {
        return DifficultyAdjuster.DelaysEnabled ? DifficultyAdjuster.CurrentDelayMinutes : 0;
    }
   

    void Start()
    {
        firstSpawn = true;
     
        InitializeDepartureDisplay();
        UpdateDepartureDisplay();

        changeInterval = GameManager.instance.trainSpawnInterval;

        InvokeRepeating(nameof(ChangeDepartures), 0f, 1f); // Update every second for time remaining.
   
    }

    void InitializeDepartureDisplay()
    {
        // This method initializes the departure display elements. It is called in Start(). 
        stationNameTextList = new List<TextMeshProUGUI>(); 
        trackNumberTextList = new List<TextMeshProUGUI>();
        imageRendererList = new List<Image>(); 
        timeRemainingTextList = new List<TextMeshProUGUI>(); 
        currentDepartureIndices = new List<int>();

        for (int i = 0; i < TrainManager.instance.trainDataList.Count; i++) // Loop through the departure objects.
        {
            Transform departureObject = departurePanel.transform.Find("Dep " + i); // Find the departure object.
            if (departureObject != null)
            {
                stationNameTextList.Add(departureObject.Find("StationName").GetComponent<TextMeshProUGUI>()); // Add station name TextMeshPro.
                trackNumberTextList.Add(departureObject.Find("TrackNumber").GetComponent<TextMeshProUGUI>()); // Add track number TextMeshPro.
                imageRendererList.Add(departureObject.Find("Image").GetComponent<Image>()); // Add image renderer.
                timeRemainingTextList.Add(departureObject.Find("Time").GetComponent<TextMeshProUGUI>()); // Add time remaining TextMeshPro.
                currentDepartureIndices.Add(i % TrainManager.instance.trainDataList.Count); // Initialize with sequential indices.
              
            }
            else
            {
                Debug.LogError("Departure" + i + " not found. Make sure it is a child of the GameObject.");
            }
        }
    }

    void UpdateDepartureDisplay()
    {
        float delaySeconds = GetDelaySeconds();
        int delayMinutes = GetDelayMinutes();

        for (int i = 0; i < TrainManager.instance.trainDataList.Count; i++)  
        {
            int departureIndex = currentDepartureIndices[i]; // Get the departure index for this departure display element.
            Debug.Log(departureIndex + " Departure index");

            // Set the station name, track number, and image for each departure display element.

            stationNameTextList[i].text = TrainManager.instance.trainDataList[departureIndex].trainName; // Set the station name.
            trackNumberTextList[i].text = TrainManager.instance.trainDataList[departureIndex].track.ToString(); // Set the track number.
            imageRendererList[i].sprite = TrainManager.instance.trainDataList[departureIndex].trainLineSprite; // Set the image.


            // Set the time remaining text.
            // Apply the same delay used by spawn logic so UI and train timing stay aligned.
            float timeRemaining = i * changeInterval + delaySeconds - timer;

            if (timeRemaining < 60f)
            {
                // Display ½ for less than 1 min remaining.
                timeRemainingTextList[i].text = "½min.";
            }
            else
            {
                // Display whole numbers with no seconds.
                int minutes = Mathf.FloorToInt(timeRemaining / 60);
                timeRemainingTextList[i].text = $"{minutes}min.";
            }

            // Mark the top departure as delayed for better readability.
            if (i == 0 && delayMinutes > 0)
            {
                timeRemainingTextList[i].text += $" (+{delayMinutes})";
            }
        }
    }


    void ChangeDepartures()
    {
        timer += 1f;

        // Keep board countdown updated every second.
        UpdateDepartureDisplay();

        float effectiveInterval = changeInterval + GetDelaySeconds();

        if (timer >= effectiveInterval)
        {
            timer = 0f;


            // Get the index of the train to spawn (the top index)
            int topIndex = currentDepartureIndices[0];

            if (firstSpawn)
            {
                // Make sure we spawn the first train in the list on the first iteration
                topIndex = (topIndex) % TrainManager.instance.trainDataList.Count;
                firstSpawn = false;
            }
            else

            {
                // Increment the top index to point to the next train
                topIndex = (topIndex + 1) % TrainManager.instance.trainDataList.Count;
            }
            
           

            // Find the ID of the train to be spawned
            int trainID = TrainManager.instance.trainDataList[topIndex].trainID;

            lastSpawnedTrainID = trainID; // currently not used, it is used for filler trains.

            // Update the departure indices with the new top index
            for (int i = 0; i < currentDepartureIndices.Count; i++)
            {
                currentDepartureIndices[i] = topIndex;

                // Increment the top index for the next iteration
                topIndex = (topIndex + 1) % TrainManager.instance.trainDataList.Count;
            }

            // Spawn the train at the new top index
            if (canSpawn)
            {
                TrainManager.instance.SpawnTrain(currentDepartureIndices[0]); // Spawn the train at the top index
            }


          
            // This is hard coded. The 5 seconds is just done by testing what feels right.
            StartCoroutine(WaitToUpdateDepartureDisplay(5));
            // UpdateDepartureDisplay();

        }
        changeInterval = GameManager.instance.trainSpawnInterval;
    }

    IEnumerator WaitToUpdateDepartureDisplay(float waitTime)
    {
       // Wait to update display while train is on station.
        yield return new WaitForSeconds(waitTime);
        UpdateDepartureDisplay();

    }

    //private IEnumerator SpawnDelayedTrainsAfterTopID() // These are filler trains for immersion
    //{
    //    yield return new WaitForSeconds(Random.Range(1f, 2f));


    //    if (lastSpawnedTrainID == 0)
    //    {
    //        TrainManager.instance.SpawnTrainFiller(2);

    //    }
    //    else if (lastSpawnedTrainID == 1)
    //    {
    //        TrainManager.instance.SpawnTrainFiller(3);
    //    }
    //    else if (lastSpawnedTrainID == 2)
    //    {
    //        TrainManager.instance.SpawnTrainFiller(5);
    //    }
    //    else if (lastSpawnedTrainID == 3)
    //    {
    //        TrainManager.instance.SpawnTrainFiller(4);
    //    }
    //    else if (lastSpawnedTrainID == 4)
    //    {
    //        TrainManager.instance.SpawnTrainFiller(1);
    //    }
    //    else if (lastSpawnedTrainID == 5)
    //    {
    //        TrainManager.instance.SpawnTrainFiller(0);
    //    }

    //}

    //private IEnumerator DelayedCode(int waitTime) // These are filler trains for immersion
    //{
    //    yield return new WaitForSeconds(waitTime);

    //}


}
