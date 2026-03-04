using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine.Serialization;

public class TrainMover : MonoBehaviour
{
    // This script is attached to every train prefab. It handles the movement of the train, and the text and line images on the train

    private Transform currentDestination; // The current destination of the train
    public TrainData trainData; // TrainData asset
  

    public float maxSpeed = 1.0f; // The maximum speed of the train
    public float acceleration = 0.5f; // How quickly the train accelerates
    public float quickDecelerationRate = 2.0f; // The rate at which the train decelerates quickly within the deceleration distance
    public float decelerationDistance = 5.0f; // The distance from the destination at which the train starts to decelerate
    public float stopDistance = 0.1f; // Distance at which the train considers it has "arrived"
    public float waitTime = 10.0f; // Time to wait at destination before moving again


    public float currentSpeed = 0f; // Current speed of the train
    public bool isMoving = false; // Is the train moving?

    public bool questObjective; // Filler trains will not be a quest objective, and will drive straight through the station


    
    public TMP_Text[] stationText; // TextObjects
    public SpriteRenderer[] lineImage; // Gameobjects that hold renderer for lineImages

    public string overrideStationName; // Override station names in case the train is not part of the quest to avoid confusion
    public Sprite overrideLineSprite; // Override lineMaterial in case the train is not part of the quest to avoid confusion

    public int trainDataID;


    public AudioSource movingSound;
    public AudioSource notMovingSound;
    private bool hasPlayedOnce;
    
    private float fadeDuration = 1.0f; // Adjust the fade duration as needed

    /*
    private List<TrainDoors> _trainDoors = new List<TrainDoors>();
    */

    public bool isInTrain = false;
    [SerializeField] private TrainTripMover trainTripMover;
    [SerializeField] private GameObject enableOnEnter;

    [FormerlySerializedAs("_onCorrectTrain")] public bool onCorrectTrain;
    public List<TrainDoors> trainDoorsLeft;
    public List<TrainDoors> trainDoorsRight;

    
    public void InitialiseTrain()
    {
        
       hasPlayedOnce = false;
 
        for (int i = 0; i < stationText.Length; i++)
        {
           
            if (questObjective)
            {
                stationText[i].text = trainData.trainName; 
            }
            else
            {
                stationText[i].text = overrideStationName;
            }
        }
        for (int i = 0; i < lineImage.Length; i++)
        {
            if(questObjective)
            {
                lineImage[i].sprite = trainData.trainLineSprite;
            }
            else
            {
                lineImage[i].sprite = overrideLineSprite;
            }
           
        }
       
        // Set the first destination as the current one and start moving
        currentDestination = trainData.boardingDestination;
      
        trainDataID = trainData.trainID;

        /*
        _trainDoors = transform.GetComponentsInChildren<TrainDoors>().ToList();
        */
        
        isMoving = true;
    }

    void FixedUpdate()
    {
        if (isMoving )
        {
            MoveTrain();

        }
    }
   
    public void EnteredTrain()
    {
        isInTrain = true;
        
        //ToDo: Check if it is the correct train. If not, flag for fail once doors close, flag for correct train

        enableOnEnter.SetActive(true);
        
        var correctTrain = QuestManager.instance.currentQuest.trainID;
        if (correctTrain == trainData.trainID) onCorrectTrain = true;
        else onCorrectTrain = false;
    }
    
    public void ExitedTrain()
    {
        enableOnEnter.SetActive(false);
        isInTrain = false;
        onCorrectTrain = false;
    }
    
    
    void MoveTrain()
    {

        if(!hasPlayedOnce)
        {
            //   movingSound.Play();
            //StartCoroutine(FadeIn(notMovingSound, fadeDuration));
            //StartCoroutine(FadeOut(movingSound, fadeDuration));
            AudioManager.instance.allAroundAudioSource.volume = 1f;
            notMovingSound.Stop();
            movingSound.Play();
           
            hasPlayedOnce = true;
        }
        // Calculate the distance to the current destination
        float distanceToDestination = Vector3.Distance(transform.position, currentDestination.position);

        // Check if the train is within the deceleration distance and above 1f speed
        if (distanceToDestination < decelerationDistance && currentSpeed > 1f)
        {
            // Decelerate quickly to the speed of 1f
            currentSpeed = Mathf.Max(currentSpeed - quickDecelerationRate * Time.deltaTime, 1f);
            // Train slowing down, arrival
        }
        else if (currentSpeed < maxSpeed && distanceToDestination >= decelerationDistance)
        {
            // Accelerate the train until it reaches max speed
            currentSpeed = Mathf.Min(currentSpeed + acceleration * Time.deltaTime, maxSpeed);
        }

        // Move the train towards the current destination
        transform.position = Vector3.MoveTowards(transform.position, currentDestination.position, currentSpeed * Time.deltaTime);

        // Play train move sound here

        // If the train is close enough to the current destination, stop and start waiting
        if (distanceToDestination <= stopDistance && currentSpeed <= 1f )
        {
 
            
            isMoving = false; // Stop the train

            //  notMovingSound.Play();

            hasPlayedOnce = false;


            if (!hasPlayedOnce)
            {
                //StartCoroutine(FadeIn(movingSound, fadeDuration));
                //StartCoroutine(FadeOut(notMovingSound, fadeDuration));
                AudioManager.instance.allAroundAudioSource.volume = 1f;
                movingSound.Stop();
                notMovingSound.Play();
               
                hasPlayedOnce = true;
            }
            StartCoroutine(WaitAtDestination());

         

        }
    }

    IEnumerator WaitAtDestination()
    {
       
        UnlockDoors();
        TrainManager.instance.UnblockTrain(trainData.track);
        
        if(currentDestination == trainData.departingDestination)
        {
            TrainManager.instance.DespawnTrain(gameObject);
        } else
        {
            yield return new WaitForSeconds(waitTime);
            currentDestination = (currentDestination == trainData.boardingDestination) ? trainData.departingDestination : trainData.boardingDestination;

            
            
           CloseAndLockDoors();
           if (onCorrectTrain)
           {
               trainTripMover.enabled = true;
               this.enabled = false;
           }
           
           
           
            TrainManager.instance.BlockTrain(trainData.track);

            if (isInTrain) //Re-enable
            {
                if (onCorrectTrain)
                {
                    trainTripMover.InitialiseTrainJourney();
                    QuestManager.instance.SubTaskCorrectTrain();
                    TrainManager.instance.shouldSpawnTrains = false;
                }
                else
                {
                    QuestManager.instance.EnteredWrongTrain();
                }
                
                yield return null;
                yield break;
            }
                
            yield return new WaitForSeconds(2);
            
            currentSpeed = 0f; // Reset speed to 0 to start acceleration from a full stop
            isMoving = true; // Allow the train to start moving again
            hasPlayedOnce = false;
            // Play start sound 
        }
        
    }
    public void MoveToExitDestination()
    {
        currentDestination = trainData.departingDestination; // Set the exit destination as the current destination
        currentSpeed = maxSpeed; // Set the speed to maximum for acceleration
        isMoving = true; // Allow the train to start moving again
    }


    IEnumerator FadeIn(AudioSource audioSource, float duration)
    {
        float timer = 0f;
        audioSource.volume = 0f;
        audioSource.Play();

        while (timer < duration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, 1f, timer / duration);
            yield return null;
        }
    }

    IEnumerator FadeOut(AudioSource audioSource, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {

            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(1f, 0f, timer / duration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = 1f; // Reset volume to avoid audio glitches
    }
    
    private void UnlockDoors()
    {
        if(trainData._leftDoorsOpen)
        {
            foreach (var door in trainDoorsLeft)
            {
                door.UnlockDoors();
            }
        }
        else
        {
            foreach (var door in trainDoorsRight)
            {
                door.UnlockDoors();
            }
        }
    }
    
    private void CloseAndLockDoors()
    {

        foreach (var door in trainDoorsLeft)
        {
            door.CloseAndLockDoors();
        }

        foreach (var door in trainDoorsRight)
        {
            door.CloseAndLockDoors();
        }
        
    }
}
