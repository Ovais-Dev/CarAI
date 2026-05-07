using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    [Header("Car Properties")]
    public float motorTorque = 2000f;
    public float brakeTorque = 2000f;
    public float maxSpeed = 20f;
    public float steeringRange = 30f;
    public float steeringRangeAtMaxSpeed = 10f;
    public float centreOfGravityOffset = -1f;

    private WheelControl[] wheels;
    private Rigidbody rb;

    Vector2 control = Vector2.zero;
    public Transform waypoint;
    Vector2 dir;

    public Transform rayCheckPoint;

    [Header("Obstacle Avoidance")]
    public float maxObstacleAngle = 90f;
    public float noOfRays = 10f;
    public float maxCheckDistance = 10f;
    public LayerMask WhatIsObstacle;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        Vector3 centerOfMass = rb.centerOfMass;
        centerOfMass.y += centreOfGravityOffset;
        rb.centerOfMass = centerOfMass;

        wheels = GetComponentsInChildren<WheelControl>();

        waypoint = Waypoints.instance.FindNearestPoint(transform.position);
        dir = waypoint.position - transform.position;
        dir.Normalize();
    }

    private void Update()
    {
        //control.x = Input.GetAxis("Horizontal");
        //control.y = Input.GetAxis("Vertical");
        if (waypoint != null)
        {
            dir = waypoint.position - transform.position;
            dir.Normalize();
        }

        float forwardSpeed = Vector3.Dot(transform.forward, rb.velocity);
        float speedFactor = Mathf.InverseLerp(0, maxSpeed, Mathf.Abs(forwardSpeed));

        float currentMotorTorque = Mathf.Lerp(motorTorque, 0, speedFactor);
        //currentMotorTorque *= Vector3.Dot(transform.forward, rb.velocity.normalized);
        float currentSteeringRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        //bool isAccelerating = Mathf.Sign() == Mathf.Sign(forwardSpeed);

        Vector3 localDir = transform.InverseTransformPoint(waypoint.position);
        localDir.Normalize();

        float steer = Mathf.Clamp(localDir.x, -1f, 1f);
        float drive = Mathf.Clamp(localDir.z, -1f, 1f);

        foreach (var wheel in wheels)
        {
            if (wheel.isSteerable)
            {
                wheel.wheelCollider.steerAngle = steer * currentSteeringRange;
            }
           
                if (wheel.isMotorized)
                {
                   wheel.wheelCollider.motorTorque = drive * currentMotorTorque;
                }
                wheel.wheelCollider.brakeTorque = 0f;
            
        }

        WaypointControl();
    }
    void WaypointControl()
    {
        if (Vector3.Distance(transform.position, waypoint.position) < 5f)
        {
            waypoint = Waypoints.instance.GetNextPoint();
            dir = waypoint.position - transform.position;
            dir.Normalize();
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(rayCheckPoint.position, waypoint.position);
    }
    
}
