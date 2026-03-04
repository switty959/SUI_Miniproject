using System;
using UnityEngine;

public class TrainDoors : MonoBehaviour
{
    private Animator _animator;
    private bool isOpen = false;
    private bool canOpen = false;
    private bool isLocked = false;
    
    private bool _isClosing = false;
    private bool _isOpening = false;
    
    private bool _queuedClose = false;
    
    private static readonly string Open = "Train_Doors_Open";
    private static readonly string Close = "Train_Doors_Close";
    public bool isLeftSide = false;
    
    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }
    


    public void OpenDoors()
    {
        if(_isOpening || isOpen || !canOpen)
        {
            return;
        }
        _animator.Play(Open);
        _isOpening = true;
    }

    public void CloseDoors()
    {
        if (_isOpening)
        {
            _queuedClose = true;
            return;
        }

        if (!_isClosing && isOpen)
        {
            _isClosing = true;
            _animator.Play(Close);
        }
    }
    
    
    
    public void SetDoorsClosed()
    {
        isOpen = false;
        _isClosing = false;
        /*
        _animator.SetBool("isOpen", false);
        */

        if(isLocked)
        {
            canOpen = false;
            /*
            _animator.SetBool("canOpen", false);
            */
            return;
        }
        canOpen = true;
        /*
        _animator.SetBool("canOpen", true);
    */
    }
    
    public void SetDoorsOpen()
    {
        isOpen = true;
        canOpen = false;
        /*_animator.SetBool("isOpen", true);
        _animator.SetBool("canOpen", false);*/
        _isOpening = false;
        if (_queuedClose)
        {
            _queuedClose = false;
            CloseDoors();
        }
    }
  
    
    public void CloseAndLockDoors()
    { 
        CloseDoors();
        isLocked = true;
    }
    
    public void UnlockDoors()
    {
        isLocked = false;
        canOpen = true;
        /*
        _animator.SetBool("canOpen", true);
    */
    }
  
}
