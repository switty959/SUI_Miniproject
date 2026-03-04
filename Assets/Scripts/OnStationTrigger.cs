using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnStationTrigger : MonoBehaviour
{
    // Det er vigtigt stationname er det samme som Questname 
    public string stationName;
   

    private void Start()
    {
      
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered " + stationName);
            var handStabilizer = other.GetComponentInParent<HandStabilizer>();
            if (handStabilizer == null)
            {
                handStabilizer = other.GetComponent<HandStabilizer>();
            }
            if(handStabilizer != null)
            {
                handStabilizer.trainMover.enabled = false;
            }
            
           // trainTripMover.enabled = false; // Stop the trains functionality when we enter the station

            QuestStatus();
            // Fade to black ? 
        }
    }

    public void QuestStatus()
    {
        if(QuestManager.instance.currentQuest.exitOnStation == stationName)
        {
            QuestManager.instance.CompleteQuest(QuestManager.instance.currentQuest);

        }else
        {
            QuestManager.instance.ExitOnTheWrongStation();
        }
    }

}
