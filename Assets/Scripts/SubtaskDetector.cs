using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;

public class SubtaskDetector : MonoBehaviour
{
    public int trainTrack;
    public LayerMask playerLayer;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Subtask Detector Triggered: " + this.gameObject.name + " - " + other.gameObject.name);
        if(playerLayer.Contains(other.gameObject.layer))
        {
            Debug.Log("Subtask Detected: " + this.gameObject.name);
            
            if(this.gameObject.name == "SubTask_WatchScreen")
            {
                if (!QuestManager.instance.completedWatchScreen)
                {
                    QuestManager.instance.SubTaskWatchScreen();
                }
               
            }
            if (this.gameObject.name == "SubTask_CorrectTrack")
            {
                if (!QuestManager.instance.completedCorrectTrack)
                {
                    QuestManager.instance.SubTaskCorrectTrack(trainTrack);
                }


            }
 
        }
    }

    private void OnTriggerExit(Collider other)
    {

        if (playerLayer.Contains(other.gameObject.layer))
        {
         
            if (this.gameObject.name == "SubTask_CorrectTrack")
            {
                if(QuestManager.instance.completedCorrectTrack)
                {
                    QuestManager.instance.completedCorrectTrack = false;
                    QuestManager.instance.subTaskCompleted--;
                    QuestManager.instance.subText_CorrectTrack.color = Color.white;
                    QuestManager.instance.checkmark_CorrectTrack.SetActive(false);
                }
                
            }
        }
    }
}
