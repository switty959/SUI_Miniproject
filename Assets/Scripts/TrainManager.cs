using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainManager : MonoBehaviour
{
    public static TrainManager instance;

    [SerializeField] private GameObject[] trainBlockers;

    [SerializeField] private GameObject[] trains;

    Queue<GameObject> _trainQueue;
   
    public List<TrainData> trainDataList; // List of TrainData assets


    public bool shouldSpawnTrains = true;
    
    private void Awake()
    {
        instance = this;
        InitialisePools();
    }



    private void InitialisePools()
    {
        _trainQueue = new Queue<GameObject>();

        // Find all trains in the scene that are already placed and organize them into a pool
        for (int i = 0; i < trainDataList.Count; i++)
        {
            _trainQueue.Enqueue(trains[i]);
            trains[i].SetActive(false); 
        }
    }



    public void UnblockTrain(int track)
    {
        trainBlockers[track - 3].SetActive(false);
    }
    
    public void BlockTrain(int track)
    {
        trainBlockers[track - 3].SetActive(true);
    }
    
    
    public void SpawnTrain(int trainIndex)
    {
        if(!shouldSpawnTrains) return;
        if (_trainQueue.Count == 0)
        {
            Debug.LogWarning("No available trains in the pool!");
            return;
        }

        GameObject newTrain = _trainQueue.Dequeue(); // Get the next available train
        newTrain.SetActive(true);
        newTrain.transform.position = trainDataList[trainIndex].spawnPosition;
        newTrain.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

        TrainMover trainMover = newTrain.GetComponent<TrainMover>();
        trainMover.trainData = trainDataList[trainIndex];
        trainMover.questObjective = true;
        trainMover.InitialiseTrain();
        
        /*var trainMover = newTrain.GetComponent<Train>();
        trainMover.trainData = trainDataList[trainIndex];
        trainMover.questObjective = true;
        trainMover.InitialiseTrain();*/
    }

    public void DespawnTrain(GameObject train)
    {
        train.SetActive(false);
        _trainQueue.Enqueue(train); // Return train back to the pool
    }


   
    #region SpawnTrainFiller method. Currently not in use, but can be used to spawn trains without questObjective. These trains does not stop at the station.
    public void SpawnTrainFiller(int trainIndex) // Spawn a train without questObjective
    {
        
        Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);

        GameObject newTrain = Instantiate(trainDataList[trainIndex].trainPrefab, trainDataList[trainIndex].spawnPosition, rotation);
        TrainMover trainMover = newTrain.GetComponent<TrainMover>();
        trainMover.questObjective = false; // Set questObjective to false for the spawned train
       // trainMover.signText[0].text = "Out of order";

        // If needed, remove certain components from the train here to avoid confusing for the user.
        // For example, remove signs, or add a "Out of order" sign on the train.

    }
    #endregion


}

