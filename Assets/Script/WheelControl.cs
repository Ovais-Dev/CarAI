using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WheelControl : MonoBehaviour
{
    public Transform wheel;

    
    public WheelCollider wheelCollider;

    public bool isSteerable;
    public bool isMotorized;

    Vector3 position;
    Quaternion rotation;
    private void Start()
    {

        wheelCollider = GetComponent<WheelCollider>();
    }

    private void Update()
    {
        wheelCollider.GetWorldPose(out position, out rotation);
        wheel.transform.position = position;
        wheel.transform.rotation = rotation;
    }
}
