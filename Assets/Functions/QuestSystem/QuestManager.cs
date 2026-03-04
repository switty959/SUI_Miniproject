using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class QuestManager : MonoBehaviour
{
    public static QuestManager instance;
    // Singleton pattern used for QuestManager. This means that there can only be one instance of the QuestManager class
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    [Header("Quest Data")]
    public List<QuestData> questList; // List of quest with different train IDs
    public QuestData currentQuest; // The player's current quest

    [Header("UI Elements for phone")]
    public TextMeshPro questText0; // Text description on the phone (Tag toget i reting af)
    public TextMeshPro questText1; // Text description on the phone (St� af p�)

    public TextMeshPro subText_WatchScreen; // Text description on the phone (Watch the screen)
    public TextMeshPro subText_CorrectTrack;  // Text description on the phone (Find the correct track)
    public TextMeshPro subText_CheckIn; // Text description on the phone (Check in)
    public TextMeshPro subText_CorrectTrain; // Text description on the phone (Find the correct train)

    public GameObject checkmark_WatchScreen;
    public GameObject checkmark_CorrectTrack;
    public GameObject checkmark_CheckIn;
    public GameObject checkmark_CorrectTrain;

    public bool completedWatchScreen;
    public bool completedCorrectTrack;
    public bool completedCheckIn;
    public bool completedCorrectTrain;

    public int subTaskCompleted;
    

    [Header("Random stuff")]
    public TextMeshPro questCompletedOrFail;
    public AudioClip questFailedSound;
    public AudioClip questCompleteSound;
    public AudioSource audioSource;
    public TextMeshPro delOpgaverCompleted;

    
    [SerializeField] private SpriteRenderer trainLineSprite;
    [SerializeField] private Sprite[] trainLineSprites;


    [SerializeField] private GameObject[] stationSignsTowardCenter;
    [SerializeField] private GameObject[] stationSignsAwayFromCenter;
    private void Start()
    {
        if (SceneManager.GetSceneByName("Map").isLoaded)
        {
            // Do stuff
            completedWatchScreen = false;
            completedCorrectTrack = false;
            completedCheckIn = false;
            completedCorrectTrain = false;
         
           

            AcceptQuest();
            
            Debug.Log("QuestManager started, current quest: " + currentQuest.questDescription);
            for (int i = 0; i < stationSignsTowardCenter.Length; i++)
            {
                var texts = stationSignsTowardCenter[i].GetComponentsInChildren<TextMeshPro>();
                var stations = TrainManager.instance.trainDataList[currentQuest.trainID].stations;
                var valbyIndex = stations.ToList().IndexOf("Valby");
                foreach (var t in texts)
                {
                    Debug.Log("Setting station sign text for station: " + stations[i + valbyIndex + 1]);
                    t.text = stations[i + valbyIndex + 1];
                }
                Debug.Log("Finished setting station sign text for station: " + stations[i + valbyIndex + 1]);
            }
            
            for (int i = 0; i < stationSignsAwayFromCenter.Length; i++)
            {
                var texts = stationSignsAwayFromCenter[i].GetComponentsInChildren<TextMeshPro>();
                var stations = TrainManager.instance.trainDataList[currentQuest.trainID].stations;
                var valbyIndex = stations.ToList().IndexOf("Valby");
                foreach (var t in texts)
                {
                    t.text = stations[i + valbyIndex + 1];
                }
            }

        }
        if (SceneManager.GetSceneByName("TrainTrip").isLoaded)
        {
            // Do stuff
            currentQuest = GameManager.instance.savedData.currentQuest;
            subTaskCompleted = GameManager.instance.savedData.subTasksCompleted;

            DisplayTrainTripQuest();

          

        }


    }

    private void Update()
    {
        SubTasksCompleted();
    }
    public void AcceptQuest()
    {
        // Assign a random quest to the player at the start of the game
        currentQuest = GetRandomQuest();
        DisplayQuestInfo(currentQuest);

        GameManager.instance.savedData.currentQuest = currentQuest;
        

          
        Debug.Log("QuestManager started, current quest: " + currentQuest.questDescription);
        for (int i = 0; i < stationSignsTowardCenter.Length; i++)
        {
            var texts = stationSignsTowardCenter[i].GetComponentsInChildren<TextMeshPro>();
            var stations = TrainManager.instance.trainDataList[currentQuest.trainID].stations;
            var valbyIndex = stations.ToList().IndexOf("Valby");
            foreach (var t in texts)
            {
                Debug.Log("Setting station sign text for station: " + stations[i + valbyIndex + 1]);
                t.text = stations[i + valbyIndex + 1];
            }
            Debug.Log("Finished setting station sign text for station: " + stations[i + valbyIndex + 1]);
        }
            
        for (int i = 0; i < stationSignsAwayFromCenter.Length; i++)
        {
            var texts = stationSignsAwayFromCenter[i].GetComponentsInChildren<TextMeshPro>();
            var stations = TrainManager.instance.trainDataList[currentQuest.trainID].stations;
            var valbyIndex = stations.ToList().IndexOf("Valby");
            foreach (var t in texts)
            {
                t.text = stations[i + valbyIndex + 1];
            }
        }
    }
    public void DisplayTrainTripQuest()
    {
        if (currentQuest != null)
        {
            trainLineSprite.enabled = true;

            questText0.text = currentQuest.questDescription + "\n";
            questText1.text = currentQuest.exitOnStation + "\n";

            //questText0.text = "";        
            //subText_WatchScreen.text = "";
            //subText_CorrectTrack.text = "";
            //subText_CheckIn.text = "";
            //subText_CorrectTrain.text = "";

  
          
        }
        if (GameManager.instance.savedData.completedWatchScreen)
        {
            subText_WatchScreen.color = Color.green;
            checkmark_WatchScreen.SetActive(true);
           
        }
        if (GameManager.instance.savedData.completedCorrectTrack)
        {
            subText_CorrectTrack.color = Color.green;
            checkmark_CorrectTrack.SetActive(true);
        }
        if (GameManager.instance.savedData.completedCheckIn)
        {
            subText_CheckIn.color = Color.green;
            checkmark_CheckIn.SetActive(true);
        }
        if (GameManager.instance.savedData.completedCorrectTrain)
        {
            subText_CorrectTrain.color = Color.green;
            checkmark_CorrectTrain.SetActive(true);


        }


        //Old System -- O =C, 1 = H, 2 = B, 3 = B, 4 = C, 5 = Bx
        //New System -- 0 = B, 1 = Bx, 2 = C, 3 = H
        if (currentQuest.trainID == 0)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[0];
            */
            trainLineSprite.sprite = trainLineSprites[2];
        }
        else if (currentQuest.trainID == 1)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[1];
        */
            trainLineSprite.sprite = trainLineSprites[3];
        }
        else if (currentQuest.trainID == 2)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[2];
        */
            trainLineSprite.sprite = trainLineSprites[0];
        }
        else if (currentQuest.trainID == 3)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[3];
        */
            trainLineSprite.sprite = trainLineSprites[0];
        }
        else if (currentQuest.trainID == 4)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[4];
        */
            trainLineSprite.sprite = trainLineSprites[2];
        }
        else if (currentQuest.trainID == 5)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[5];
        */
            trainLineSprite.sprite = trainLineSprites[1];
        }
    }

    public void CompleteQuest(QuestData quest)
    {
        // Complete quest, and end the game
        // Fade out/Blackscreen/Sound/Prompt....
        // Wait 2 second, fade to black into new scene.
        AudioManager.instance.allAroundAudioSource.enabled = false;
        SceneTransitionManager.instance.FadeToBlack_OUT();
        StartCoroutine(WaitTime(3));
        SceneTransitionManager.instance.FadeToBlack_IN();
        GameManager.instance.CompleteQuestArea();

      

        delOpgaverCompleted.text = "Delopgaver udf�rt: " + subTaskCompleted + "/4";
        audioSource.clip = questCompleteSound;
        audioSource.Play();
        Debug.Log("Quest Complete");
    

    }
    public void ExitOnTheWrongStation()
    {
        Debug.Log("You exited on the wrong station");
        AudioManager.instance.allAroundAudioSource.enabled = false;
        SceneTransitionManager.instance.FadeToBlack_OUT();
        StartCoroutine(WaitTime(3));
        SceneTransitionManager.instance.FadeToBlack_IN();
        GameManager.instance.FailQuestArea();

    }







    public void EnteredWrongTrain()
    {
        // Play sound, wrong train.
        Debug.Log("You entered the wrong train");
        // Display a prompt here
        SceneTransitionManager.instance.FadeToBlack_IN();
        GameManager.instance.ReTryRome();


    }

   

    private QuestData GetRandomQuest()
    {
        trainLineSprite.enabled = true;
        // Randomly select a quest template from the list
        int randomIndex = Random.Range(0, questList.Count); // Get a random quest based on our questList
        return questList[randomIndex];
    }

    private void DisplayQuestInfo(QuestData quest)
    {
        // Update the UI to display the quest information, including the train ID
       
        if(currentQuest != null)
        {
            trainLineSprite.enabled = true;
            questText0.text = quest.questDescription + "\n";
            questText1.text = quest.exitOnStation + "\n";

        }
        else
        {
            
            trainLineSprite.enabled = false;
            
        }

      
        //Old System -- O =C, 1 = H, 2 = B, 3 = B, 4 = C, 5 = Bx
        //New System -- 0 = B, 1 = Bx, 2 = C, 3 = H
        if (currentQuest.trainID == 0)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[0];
            */
            trainLineSprite.sprite = trainLineSprites[2];
        }
        else if (currentQuest.trainID == 1)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[1];
        */
            trainLineSprite.sprite = trainLineSprites[3];
        }
        else if (currentQuest.trainID == 2)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[2];
        */
            trainLineSprite.sprite = trainLineSprites[0];
        }
        else if (currentQuest.trainID == 3)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[3];
        */
            trainLineSprite.sprite = trainLineSprites[0];
        }
        else if (currentQuest.trainID == 4)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[4];
        */
            trainLineSprite.sprite = trainLineSprites[2];
        }
        else if (currentQuest.trainID == 5)
        {
            /*
            questInfoOnPhone.material = linjeMaterial[5];
        */
            trainLineSprite.sprite = trainLineSprites[1];
        }
     

    }


    public void SubTaskWatchScreen()
    {
        Debug.Log("Watching the info screen");
        subText_WatchScreen.color = Color.green;
        checkmark_WatchScreen.SetActive(true);
        completedWatchScreen = true;
        GameManager.instance.savedData.completedWatchScreen = completedWatchScreen;
        subTaskCompleted++;
    }
    public void SubTaskCheckIn()
    {
        if(GameManager.instance.hasCheckedIn)
        {
            Debug.Log("U managed to check in");
            subText_CheckIn.color = Color.green;
            checkmark_CheckIn.SetActive(true);
            completedCheckIn= true;
            GameManager.instance.savedData.completedCheckIn = completedCheckIn;
            subTaskCompleted++;
            
        }
    }
    public void SubTaskCorrectTrack(int trackID)
    {

        if (trackID == currentQuest.trainTrack)
        {
            Debug.Log("We are on the correct train track");
            subText_CorrectTrack.color = Color.green;
            checkmark_CorrectTrack.SetActive(true);
            completedCorrectTrack= true;
            GameManager.instance.savedData.completedCorrectTrack = completedCorrectTrack;
            subTaskCompleted++;
            
        }
    }
    public void SubTaskCorrectTrain()
    {
        Debug.Log("You entered to correct train");
        subText_CorrectTrain.color = Color.green;
        checkmark_CorrectTrain.SetActive(true);
        completedCorrectTrain = true;
        GameManager.instance.savedData.completedCorrectTrain = completedCorrectTrain;
        

        subTaskCompleted++;


    }
   
    public void SubTasksCompleted()
    {
        /*
        Debug.Log("You completed " + subTaskCompleted);
    */
    }

    IEnumerator WaitTime(float waitTime)
    {
        
        yield return new WaitForSeconds(waitTime);
        Debug.Log("Waited for " + waitTime + " seconds");
    
    }

   IEnumerator FadeIn(AudioSource audioSource, float duration)
    {
        float timer = 0f;
        audioSource.volume = 0f;
        audioSource.Play();

        while (timer < duration)
        {
            audioSource.volume = Mathf.Lerp(0, 1, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }
        audioSource.volume = 1;
    }
   
}


