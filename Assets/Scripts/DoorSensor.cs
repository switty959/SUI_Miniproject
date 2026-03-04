using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorSensor : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private Transform sensor1, sensor2;
    [SerializeField] private LayerMask detectionLayer;
    
    private static readonly string _open = "Interior_Doors_Open";
    private static readonly string _close = "Interior_Doors_Close";


    private void Start()
    {
        StartCoroutine(nameof(ScanForHand));
    }
    private IEnumerator ScanForHand()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            var hit = Physics.Raycast(sensor1.position, Vector3.down, 5, detectionLayer);
            var hit2 = Physics.Raycast(sensor2.position, Vector3.down, 5, detectionLayer);
            if (!hit && !hit2) continue;
            //Open Door
            StopCoroutine(nameof(WaitToCloseDoor));
            doorAnimator.Play(_open);
            StartCoroutine(nameof(WaitToCloseDoor));
        }
    }

    private IEnumerator WaitToCloseDoor()
    {
        yield return new WaitForSeconds(3);
        //Close Door
        doorAnimator.Play(_close);
    }
}