using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;

public class EnterTrain : MonoBehaviour
{
    // Start is called before the first frame update

    public GameObject trainObject;
    public TrainData trainData;
    public Transform parent;
    public int spawnEntranceNumber;
    
    [SerializeField] private LayerMask playerLayer;
    public GameData saveData;

    [Tooltip("Optional: assign the conductor to trigger when the player boards the correct train.")]
    public ConductorBehaviour conductor;
    [Tooltip("Spawn points inside THIS train where the conductor can appear.")]
    public List<Transform> conductorSpawnPoints;
    void Start()
    {
        trainData = parent.GetComponent<TrainMover>().trainData;
        trainObject = parent.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Detected collision with " + other.name);
        //if (other.CompareTag("Player")) 
        if ((playerLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            if(trainData.trainID == QuestManager.instance.currentQuest.trainID)
            {
                Debug.Log("Correct train, populate savedata");
                
                saveData.trainDataEntered = trainData;
                saveData.trainObjectEntered = trainData.trainPrefab.gameObject;

                saveData.subTasksCompleted = QuestManager.instance.subTaskCompleted;

                saveData.position = other.transform.position;
                saveData.spawnEntranceNumber = spawnEntranceNumber;

                if (conductor != null)
                {
                    Debug.Log($"[EnterTrain] Triggering conductor with {conductorSpawnPoints.Count} spawn points.");
                    conductor.TriggerConductor(conductorSpawnPoints);
                }
                else
                {
                    Debug.LogWarning("[EnterTrain] Conductor is not assigned in the Inspector!");
                }
            }
            else
            {
                Debug.Log("Wrong train, Do not populate savedata");
            }
           
            


        }
    }


}
