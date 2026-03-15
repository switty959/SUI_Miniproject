using System;
using HurricaneVR.Framework.Core.Player;
using UnityEngine;

public class ParentToTrain : MonoBehaviour
{
    [SerializeField] HandStabilizer handStabilizer;
    
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Train"))
        {
            transform.parent = other.transform;
            other.transform.GetComponentInParent<TrainMover>().EnteredTrain();
            handStabilizer.trainMover = other.transform.GetComponentInParent<TrainTripMover>();
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Train"))
        {
            transform.parent = null;
            other.transform.GetComponentInParent<TrainMover>().ExitedTrain();
            handStabilizer.trainMover = null;
        }
    }
}
