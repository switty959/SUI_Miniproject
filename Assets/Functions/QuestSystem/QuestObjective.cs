using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestObjective : MonoBehaviour
{
    public Transform parent;
    public Animator animator;
    [SerializeField] private LayerMask playerLayer;

    private bool doorAnimPlayed;
    private void Awake()
    {
       
       animator = GetComponentInParent<Animator>();
    }
    private void Start()
    {
        doorAnimPlayed = false;
    }

    private void OnTriggerEnter(Collider other)
    {
       // OldMethod(other);
       if ((playerLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            Debug.Log("Triggered");
          
          
            QuestManager questManager = QuestManager.instance;
            // Check if the player has a quest
            if(!parent.GetComponent<TrainMover>().isMoving) // Only check if the train is not moving
            {
                if (questManager.currentQuest != null)
                {

                    if (questManager.currentQuest.trainID == parent.GetComponent<TrainMover>().trainData.trainID && GameManager.instance.hasCheckedIn)

                    {      
                        Debug.Log("Correct train,  you are checked in");

                        if (!QuestManager.instance.completedCorrectTrain)
                        {
                            QuestManager.instance.SubTaskCorrectTrain();

                        }
                     
                        
                        GameManager.instance.restrictedAreaGameObject.SetActive(false);
                        SceneTransitionManager.instance.GoToScene(1);
                        // Play open sound here


                    }
                    else if (questManager.currentQuest.trainID == parent.GetComponent<TrainMover>().trainData.trainID && !GameManager.instance.hasCheckedIn)
                    {
                        Debug.Log("Correct train, but you are not checked in");


                        if (!QuestManager.instance.completedCorrectTrain)
                        {
                            QuestManager.instance.SubTaskCorrectTrain();

                        }

                       
                        GameManager.instance.restrictedAreaGameObject.SetActive(false);
                        SceneTransitionManager.instance.GoToScene(1);
                    }
                    else
                    {
                        
                        StartCoroutine(WrongTrain());
                       
                        
                        // Maybe turn the button red to indicate it is the wrong train?
                    }

                    if (!doorAnimPlayed)
                    {
                        animator.SetTrigger("doorButtonPressed");
                        AudioManager.instance.allAroundAudioSource.volume = 0.5f;
                        AudioManager.instance.PlayAudioClip(AudioManager.instance.openDoorSound);
                        
                        
                        doorAnimPlayed = true;
                    }

                }
            }
          
        }
      
    }

    IEnumerator WrongTrain()
    {


        // Fadetoblack
        SceneTransitionManager.instance.FadeToBlack_OUT();
        yield return new WaitForSeconds(2);
        QuestManager.instance.EnteredWrongTrain();

    }

    
}
