using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncrementDotScript : MonoBehaviour
{
   private bool isTriggered = false;
    private void OnTriggerEnter(Collider other)
    {

        RejseStatus[] rejseStatusScripts = other.transform.root.GetComponentsInChildren<RejseStatus>();

        if(other.CompareTag("Train"))
        {
            if (rejseStatusScripts != null && !isTriggered)
            {
                Debug.Log("Triggered");
                isTriggered = true;
                foreach (var rejseStatusScript in rejseStatusScripts)
                {
                    rejseStatusScript.DecrementDot(rejseStatusScript.currentDotIndex);
                }
                StartCoroutine(Wait());
              
            }
        }
        
        
        IEnumerator Wait ()
        {
            yield return new WaitForSeconds(20f);
            isTriggered = false;
        }
    }
}
