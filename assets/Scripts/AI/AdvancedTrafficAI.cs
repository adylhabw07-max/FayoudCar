using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdvancedTrafficAI : MonoBehaviour
{
    [Header("AI Settings")]
    public float maxSpeed = 60f;
    public float acceleration = 10f;
    public float brakeForce = 15f;
    public float steerSensitivity = 2f;
    public float detectionRange = 20f;
    public float safeFollowDistance = 8f;
    
    [Header("Lane Settings")]
    public int currentLane = 0;
    public float laneWidth = 3.5f;
    public float laneChangeSpeed = 2f;
    public bool canChangeLanes = true;
    
    [Header("Traffic Behavior")]
    public AIPersonality personality = AIPersonality.Normal;
    public float aggressionLevel = 0.5f;
    public float cautionLevel = 0.5f;
    public float reactionTime = 0.3f;
    
    [Header("Detection")]
    public LayerMask obstacleLayer = -1;
    public LayerMask vehicleLayer = -1;
    public LayerMask playerLayer = -1;
    
    [Header("Waypoints")]
    public Transform[] waypoints;
    public int currentWaypointIndex = 0;
    public float waypointReachDistance = 5f;
    
    // Components
    private Rigidbody rb;
    private WheelCollider[] wheelColliders;
    private Transform[] wheelMeshes;
    
    // AI State
    private AIState currentState = AIState.Following;
    private float currentSpeed = 0f;
    private float targetSpeed = 0f;
    private Vector3 targetPosition;
    private bool isChangingLanes = false;
    private float laneChangeProgress = 0f;
    private int targetLane = 0;
    
    // Detection
    private List<Collider> nearbyVehicles = new List<Collider>();
    private Collider frontVehicle;
    private float distanceToFrontVehicle = float.MaxValue;
    
    // Traffic Light Detection
    private TrafficLight currentTrafficLight;
    private float distanceToTrafficLight = float.MaxValue;
    
    public enum AIState
    {
        Following,
        Stopping,
        ChangingLanes,
        Overtaking,
        WaitingAtLight,
        Emergency
    }
    
    public enum AIPersonality
    {
        Cautious,
        Normal,
        Aggressive,
        Reckless
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        wheelColliders = GetComponentsInChildren<WheelCollider>();
        
        // Find wheel meshes
        wheelMeshes = new Transform[wheelColliders.Length];
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            wheelMeshes[i] = wheelColliders[i].transform.GetChild(0);
        }
        
        // Set personality-based parameters
        ApplyPersonality();
        
        // Initialize target
        if (waypoints.Length > 0)
        {
            targetPosition = waypoints[currentWaypointIndex].position;
        }
        
        targetSpeed = maxSpeed;
        
        // Start detection coroutine
        StartCoroutine(DetectionUpdate());
    }

    void Update()
    {
        UpdateAI();
        UpdateMovement();
        UpdateWheelVisuals();
    }

    void ApplyPersonality()
    {
        switch (personality)
        {
            case AIPersonality.Cautious:
                maxSpeed *= 0.8f;
                safeFollowDistance *= 1.5f;
                aggressionLevel = 0.2f;
                cautionLevel = 0.9f;
                reactionTime *= 1.3f;
                break;
                
            case AIPersonality.Normal:
                aggressionLevel = 0.5f;
                cautionLevel = 0.5f;
                break;
                
            case AIPersonality.Aggressive:
                maxSpeed *= 1.2f;
                safeFollowDistance *= 0.7f;
                aggressionLevel = 0.8f;
                cautionLevel = 0.3f;
                reactionTime *= 0.8f;
                break;
                
            case AIPersonality.Reckless:
                maxSpeed *= 1.4f;
                safeFollowDistance *= 0.5f;
                aggressionLevel = 1f;
                cautionLevel = 0.1f;
                reactionTime *= 0.6f;
                canChangeLanes = true;
                break;
        }
    }

    IEnumerator DetectionUpdate()
    {
        while (true)
        {
            DetectNearbyVehicles();
            DetectTrafficLights();
            UpdateAIState();
            
            yield return new WaitForSeconds(0.1f);
        }
    }

    void DetectNearbyVehicles()
    {
        nearbyVehicles.Clear();
        frontVehicle = null;
        distanceToFrontVehicle = float.MaxValue;
        
        // Raycast forward to detect vehicles
        RaycastHit hit;
        Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;
        Vector3 rayDirection = transform.forward;
        
        if (Physics.Raycast(rayOrigin, rayDirection, out hit, detectionRange, vehicleLayer | playerLayer))
        {
            frontVehicle = hit.collider;
            distanceToFrontVehicle = hit.distance;
        }
        
        // Sphere detection for nearby vehicles
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRange, vehicleLayer | playerLayer);
        foreach (Collider col in colliders)
        {
            if (col != GetComponent<Collider>())
            {
                nearbyVehicles.Add(col);
            }
        }
    }

    void DetectTrafficLights()
    {
        currentTrafficLight = null;
        distanceToTrafficLight = float.MaxValue;
        
        // Find traffic lights ahead
        TrafficLight[] trafficLights = FindObjectsOfType<TrafficLight>();
        foreach (TrafficLight light in trafficLights)
        {
            Vector3 directionToLight = light.transform.position - transform.position;
            float distance = directionToLight.magnitude;
            
            // Check if light is ahead and within range
            if (distance < 50f && Vector3.Dot(transform.forward, directionToLight.normalized) > 0.7f)
            {
                if (distance < distanceToTrafficLight)
                {
                    currentTrafficLight = light;
                    distanceToTrafficLight = distance;
                }
            }
        }
    }

    void UpdateAIState()
    {
        // Priority: Traffic lights > Front vehicle > Lane changing > Following
        
        if (currentTrafficLight != null && distanceToTrafficLight < 30f)
        {
            if (currentTrafficLight.GetCurrentState() == TrafficLight.LightState.Red ||
                (currentTrafficLight.GetCurrentState() == TrafficLight.LightState.Yellow && distanceToTrafficLight < 15f))
            {
                currentState = AIState.WaitingAtLight;
                return;
            }
        }
        
        if (frontVehicle != null && distanceToFrontVehicle < safeFollowDistance * 2f)
        {
            if (distanceToFrontVehicle < safeFollowDistance)
            {
                currentState = AIState.Stopping;
            }
            else if (canChangeLanes && ShouldChangeLanes())
            {
                currentState = AIState.ChangingLanes;
            }
            else
            {
                currentState = AIState.Following;
            }
            return;
        }
        
        if (isChangingLanes)
        {
            currentState = AIState.ChangingLanes;
            return;
        }
        
        currentState = AIState.Following;
    }

    bool ShouldChangeLanes()
    {
        if (isChangingLanes || !canChangeLanes) return false;
        
        // Check if we can change lanes based on personality
        float changeProbability = aggressionLevel * 0.8f;
        if (Random.Range(0f, 1f) > changeProbability) return false;
        
        // Check available lanes
        int[] availableLanes = GetAvailableLanes();
        if (availableLanes.Length == 0) return false;
        
        // Choose best lane
        targetLane = ChooseBestLane(availableLanes);
        return targetLane != currentLane;
    }

    int[] GetAvailableLanes()
    {
        List<int> available = new List<int>();
        
        // Check left lane
        if (currentLane > 0 && IsLaneClear(currentLane - 1))
        {
            available.Add(currentLane - 1);
        }
        
        // Check right lane
        if (currentLane < 2 && IsLaneClear(currentLane + 1)) // Assuming 3 lanes
        {
            available.Add(currentLane + 1);
        }
        
        return available.ToArray();
    }

    bool IsLaneClear(int lane)
    {
        Vector3 lanePosition = GetLanePosition(lane);
        
        // Check for vehicles in target lane
        foreach (Collider vehicle in nearbyVehicles)
        {
            Vector3 vehiclePos = vehicle.transform.position;
            float distanceToLane = Vector3.Distance(vehiclePos, lanePosition);
            
            if (distanceToLane < laneWidth * 0.6f)
            {
                float relativeDistance = Vector3.Distance(transform.position, vehiclePos);
                if (relativeDistance < safeFollowDistance * 1.5f)
                {
                    return false;
                }
            }
        }
        
        return true;
    }

    int ChooseBestLane(int[] availableLanes)
    {
        // Simple strategy: choose the lane with least traffic ahead
        int bestLane = availableLanes[0];
        float bestScore = EvaluateLane(bestLane);
        
        for (int i = 1; i < availableLanes.Length; i++)
        {
            float score = EvaluateLane(availableLanes[i]);
            if (score > bestScore)
            {
                bestScore = score;
                bestLane = availableLanes[i];
            }
        }
        
        return bestLane;
    }

    float EvaluateLane(int lane)
    {
        float score = 1f;
        Vector3 lanePosition = GetLanePosition(lane);
        
        // Penalize based on vehicles ahead in this lane
        foreach (Collider vehicle in nearbyVehicles)
        {
            Vector3 vehiclePos = vehicle.transform.position;
            Vector3 directionToVehicle = vehiclePos - transform.position;
            
            if (Vector3.Dot(transform.forward, directionToVehicle.normalized) > 0.5f)
            {
                float distanceToLane = Vector3.Distance(vehiclePos, lanePosition);
                if (distanceToLane < laneWidth)
                {
                    score -= 0.3f;
                }
            }
        }
        
        return score;
    }

    Vector3 GetLanePosition(int lane)
    {
        Vector3 roadCenter = transform.position;
        Vector3 laneOffset = transform.right * (lane - 1) * laneWidth;
        return roadCenter + laneOffset;
    }

    void UpdateAI()
    {
        switch (currentState)
        {
            case AIState.Following:
                HandleFollowing();
                break;
                
            case AIState.Stopping:
                HandleStopping();
                break;
                
            case AIState.ChangingLanes:
                HandleLaneChange();
                break;
                
            case AIState.WaitingAtLight:
                HandleTrafficLight();
                break;
        }
        
        // Update waypoint following
        UpdateWaypointFollowing();
    }

    void HandleFollowing()
    {
        targetSpeed = maxSpeed;
        
        if (frontVehicle != null)
        {
            // Adjust speed based on front vehicle
            float speedRatio = Mathf.Clamp01(distanceToFrontVehicle / (safeFollowDistance * 2f));
            targetSpeed = maxSpeed * speedRatio;
        }
    }

    void HandleStopping()
    {
        if (frontVehicle != null)
        {
            float stopDistance = Mathf.Max(2f, distanceToFrontVehicle - 3f);
            targetSpeed = Mathf.Clamp(stopDistance / safeFollowDistance * maxSpeed * 0.5f, 0f, maxSpeed * 0.3f);
        }
        else
        {
            targetSpeed = maxSpeed * 0.8f;
        }
    }

    void HandleLaneChange()
    {
        if (!isChangingLanes)
        {
            isChangingLanes = true;
            laneChangeProgress = 0f;
        }
        
        laneChangeProgress += Time.deltaTime * laneChangeSpeed;
        
        if (laneChangeProgress >= 1f)
        {
            currentLane = targetLane;
            isChangingLanes = false;
            laneChangeProgress = 0f;
        }
        
        targetSpeed = maxSpeed * 0.8f; // Slow down during lane change
    }

    void HandleTrafficLight()
    {
        if (currentTrafficLight != null)
        {
            if (currentTrafficLight.GetCurrentState() == TrafficLight.LightState.Red)
            {
                float stopDistance = Mathf.Max(0f, distanceToTrafficLight - 5f);
                targetSpeed = Mathf.Clamp(stopDistance / 20f * maxSpeed * 0.3f, 0f, maxSpeed * 0.2f);
            }
            else if (currentTrafficLight.GetCurrentState() == TrafficLight.LightState.Yellow)
            {
                if (distanceToTrafficLight < 15f)
                {
                    targetSpeed = 0f; // Stop for yellow if close
                }
                else
                {
                    targetSpeed = maxSpeed; // Continue if far
                }
            }
            else
            {
                targetSpeed = maxSpeed;
            }
        }
    }

    void UpdateWaypointFollowing()
    {
        if (waypoints.Length == 0) return;
        
        Vector3 directionToWaypoint = waypoints[currentWaypointIndex].position - transform.position;
        float distanceToWaypoint = directionToWaypoint.magnitude;
        
        if (distanceToWaypoint < waypointReachDistance)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
        
        targetPosition = waypoints[currentWaypointIndex].position;
        
        // Adjust target position for lane changes
        if (isChangingLanes)
        {
            Vector3 currentLanePos = GetLanePosition(currentLane);
            Vector3 targetLanePos = GetLanePosition(targetLane);
            targetPosition = Vector3.Lerp(currentLanePos, targetLanePos, laneChangeProgress);
        }
        else
        {
            targetPosition = GetLanePosition(currentLane);
        }
    }

    void UpdateMovement()
    {
        // Speed control
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, 
            (targetSpeed > currentSpeed ? acceleration : brakeForce) * Time.deltaTime);
        
        // Steering
        Vector3 directionToTarget = (targetPosition - transform.position).normalized;
        float steerAngle = Vector3.SignedAngle(transform.forward, directionToTarget, Vector3.up);
        steerAngle = Mathf.Clamp(steerAngle, -30f, 30f) * steerSensitivity;
        
        // Apply to wheel colliders
        if (wheelColliders.Length >= 4)
        {
            // Front wheels steering
            wheelColliders[0].steerAngle = steerAngle;
            wheelColliders[1].steerAngle = steerAngle;
            
            // All wheels motor torque
            float motorTorque = currentSpeed * 100f;
            for (int i = 0; i < wheelColliders.Length; i++)
            {
                wheelColliders[i].motorTorque = motorTorque;
            }
            
            // Braking
            float brakeTorque = (targetSpeed < currentSpeed) ? brakeForce * 100f : 0f;
            for (int i = 0; i < wheelColliders.Length; i++)
            {
                wheelColliders[i].brakeTorque = brakeTorque;
            }
        }
    }

    void UpdateWheelVisuals()
    {
        for (int i = 0; i < wheelColliders.Length && i < wheelMeshes.Length; i++)
        {
            if (wheelMeshes[i] != null)
            {
                Vector3 pos;
                Quaternion rot;
                wheelColliders[i].GetWorldPose(out pos, out rot);
                wheelMeshes[i].position = pos;
                wheelMeshes[i].rotation = rot;
            }
        }
    }

    // Public methods
    public void SetWaypoints(Transform[] newWaypoints)
    {
        waypoints = newWaypoints;
        currentWaypointIndex = 0;
    }

    public void SetPersonality(AIPersonality newPersonality)
    {
        personality = newPersonality;
        ApplyPersonality();
    }

    public AIState GetCurrentState()
    {
        return currentState;
    }

    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }

    void OnDrawGizmos()
    {
        // Draw detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        // Draw target position
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(targetPosition, 1f);
        
        // Draw waypoint path
        if (waypoints != null && waypoints.Length > 1)
        {
            Gizmos.color = Color.blue;
            for (int i = 0; i < waypoints.Length; i++)
            {
                int nextIndex = (i + 1) % waypoints.Length;
                Gizmos.DrawLine(waypoints[i].position, waypoints[nextIndex].position);
            }
        }
    }
}

