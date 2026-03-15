using UnityEngine;


public class HandStabilizer : MonoBehaviour
{
    public Rigidbody rightHandRigidbody, leftHandRigidbody;
    public TrainTripMover trainMover;
    public float smoothing = 0.1f; // Adjust as needed
    private Vector3 smoothedAcceleration;
    public ForceMode forceMode = ForceMode.Acceleration;

    public float correctiveForceFactor = 1.0f;

    void FixedUpdate()
    {
        if (trainMover == null)
            return;
        
        smoothedAcceleration = Vector3.Lerp(smoothedAcceleration, trainMover.trainAcceleration, smoothing);
        var correctiveForce = leftHandRigidbody.mass * -smoothedAcceleration * correctiveForceFactor;

        leftHandRigidbody.AddForce(correctiveForce, forceMode);
        rightHandRigidbody.AddForce(correctiveForce, forceMode);
    }
}