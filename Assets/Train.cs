using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public enum TrainMode
{
    StationShuttle, 
    QuestJourney   
}

public class TrainController : MonoBehaviour
{
    public TrainMode mode = TrainMode.StationShuttle;

    public TrainData trainData;
    public TMP_Text[] stationText;
    public SpriteRenderer[] lineImage;

    public string overrideStationName;
    public Sprite overrideLineSprite;
    public AudioSource movingSound;
    public AudioSource notMovingSound;

    public float maxSpeed = 1f;
    public float acceleration = 0.5f;
    public float quickDecelerationRate = 2f;
    public float decelerationDistance = 5f;
    public float stopDistance = 0.1f;
    public float waitTime = 10f;

    private List<TrainDoors> _trainDoors = new List<TrainDoors>();
    private Transform currentDestination;
    private int currentIndex = 0;
    private bool hasPlayedOnce = false;
    private bool _onCorrectTrain;
    private bool isInTrain;
    private bool _doorsLocked;
    private float currentSpeed = 0f;
    private bool isMoving = false;

    [SerializeField] private GameObject enableOnEnter;
    [SerializeField] private TrainData questData;

    [Header("Only used for QuestJourney")]
    public Transform[] questDestinations;
    public TrainTripMover trainTripMover; // optionally remove this if integrating everything

    private void Awake()
    {
        _trainDoors = GetComponentsInChildren<TrainDoors>().ToList();
    }

    public void Initialise()
    {
        // Set text/line
        for (int i = 0; i < stationText.Length; i++)
            stationText[i].text = trainData != null && trainData.trainName != "" ? trainData.trainName : overrideStationName;

        currentDestination = (mode == TrainMode.QuestJourney) ? questDestinations[0] : trainData.boardingDestination;
        isMoving = true;
    }

    private void FixedUpdate()
    {
        if (isMoving)
            MoveTrain();
    }

    private void MoveTrain()
    {
        float distanceToDestination = Vector3.Distance(transform.position, currentDestination.position);

        // Door logic
        if (!_doorsLocked)
            CloseAndLockDoors();

        // Acceleration/Deceleration
        if (distanceToDestination < decelerationDistance && currentSpeed > 1f)
            currentSpeed = Mathf.Max(currentSpeed - quickDecelerationRate * Time.deltaTime, 1f);
        else if (currentSpeed < maxSpeed)
            currentSpeed = Mathf.Min(currentSpeed + acceleration * Time.deltaTime, maxSpeed);

        transform.position = Vector3.MoveTowards(transform.position, currentDestination.position, currentSpeed * Time.deltaTime);

        if (!hasPlayedOnce)
        {
            AudioManager.instance.allAroundAudioSource.volume = 1f;
            notMovingSound.Stop();
            movingSound.Play();
            hasPlayedOnce = true;
        }

        if (distanceToDestination <= stopDistance && currentSpeed <= 1f)
        {
            isMoving = false;
            hasPlayedOnce = false;
            AudioManager.instance.allAroundAudioSource.volume = 1f;
            movingSound.Stop();
            notMovingSound.Play();

            StartCoroutine(WaitAtDestination());
        }
    }

    IEnumerator WaitAtDestination()
    {
        UnlockDoors();

        TrainManager.instance.UnblockTrain(trainData.track);
        yield return new WaitForSeconds(waitTime);

        if (mode == TrainMode.QuestJourney)
        {
            currentIndex++;

            if (currentIndex >= questDestinations.Length)
            {
                // End of route
                yield break;
            }

            currentDestination = questDestinations[currentIndex];
        }
        else
        {
            currentDestination = (currentDestination == trainData.boardingDestination)
                ? trainData.departingDestination
                : trainData.boardingDestination;
        }

        if (isInTrain)
        {
            if (_onCorrectTrain)
            {
                trainTripMover?.InitialiseTrainJourney(); // optional if needed
                QuestManager.instance.SubTaskCorrectTrain();
                TrainManager.instance.shouldSpawnTrains = false;
            }
            else
            {
                QuestManager.instance.EnteredWrongTrain();
            }

            yield break;
        }

        yield return new WaitForSeconds(2);
        CloseAndLockDoors();
        currentSpeed = 0f;
        isMoving = true;
    }

    public void EnteredTrain()
    {
        isInTrain = true;
        enableOnEnter.SetActive(true);
        _onCorrectTrain = QuestManager.instance.currentQuest.trainID == trainData.trainID;
    }

    public void ExitedTrain()
    {
        enableOnEnter.SetActive(false);
        isInTrain = false;
        _onCorrectTrain = false;
    }

    public void MoveToExitDestination()
    {
        currentDestination = trainData.departingDestination;
        currentSpeed = maxSpeed;
        isMoving = true;
    }

    private void UnlockDoors()
    {
        foreach (var door in _trainDoors)
            door.UnlockDoors();
        _doorsLocked = false;
    }

    private void CloseAndLockDoors()
    {
        foreach (var door in _trainDoors)
            door.CloseAndLockDoors();
        _doorsLocked = true;
    }
}
