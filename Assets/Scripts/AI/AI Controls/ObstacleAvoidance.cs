using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleAvoidance : MonoBehaviour
{
    [SerializeField] float detector1 = 0.45f;
    [SerializeField] float detector2 = 1f;
    [SerializeField] float detector3 = 3f;
    [SerializeField] float maxRayDist = 2f;
    [SerializeField] LayerMask layerMask;
    bool diverting = false;
    Vector3[] directions = new Vector3[7];
    float[] distances = new float[7];
    public Vector3 bestDirection = Vector3.zero;

    float frameCounter = 0;

    Vector3 targetForward;
    Vector3 targetRight;

    public Transform currentDirection;

    // Start is called before the first frame update
    void Start()
    {
        if (currentDirection != null)
        {
            calculateDirection();
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (currentDirection != null && Vector3.Angle(targetForward, Vector3.ProjectOnPlane(currentDirection.transform.position - transform.position, transform.up)) > 35f)
        {
            calculateDirection();
        }

        //Debug.DrawRay(transform.position, Vector3.ProjectOnPlane(currentDirection.transform.position - transform.position, transform.up), Color.black);
        Debug.DrawRay(transform.position, directions[0], Color.green);
        Debug.DrawRay(transform.position, directions[1], Color.green);
        Debug.DrawRay(transform.position, directions[2], Color.green);
        Debug.DrawRay(transform.position, directions[3], Color.green);
        Debug.DrawRay(transform.position, directions[4], Color.green);
        Debug.DrawRay(transform.position, directions[5], Color.green);
        Debug.DrawRay(transform.position, directions[6], Color.green);

        frameCounter++;

        if(frameCounter >= 15)
        {
            for (int i = 0; i < directions.Length; i++)
            {
                Vector3 direction = directions[i];
                RaycastHit hit;
                if (Physics.Raycast(transform.position, direction, out hit, maxRayDist, layerMask))
                {
                    distances[i] = hit.distance;
                }
                else
                {
                    distances[i] = maxRayDist;
                }
            }

            frameCounter = 0;
        }

        float[] basePriorities = new float[directions.Length];

        for (int i = 0; i < distances.Length; i++)
        {
            basePriorities[i] = distances[i] / maxRayDist; // Ratio between 0 and 1
        }

        float[] finalPriorities = new float[directions.Length];
        basePriorities.CopyTo(finalPriorities, 0); // Copy base priorities

        for (int i = 0; i < basePriorities.Length; i++)
        {
            float remainder = 1 - basePriorities[i];
            int prevIndex = (i - 1 + directions.Length) % directions.Length; // Handle wrap-around
            int nextIndex = (i + 1) % directions.Length; // Handle wrap-around

            finalPriorities[prevIndex] += remainder * 0.5f;
            finalPriorities[nextIndex] += remainder * 0.5f;

            // Further distribute to X+-2 if needed
            int prevPrevIndex = (i - 2 + directions.Length) % directions.Length;
            int nextNextIndex = (i + 2) % directions.Length;

            finalPriorities[prevPrevIndex] += remainder * 0.25f;
            finalPriorities[nextNextIndex] += remainder * 0.25f;
        }

        int bestDirectionIndex = 0;
        float highestPriority = finalPriorities[0];

        for (int i = 1; i < finalPriorities.Length; i++)
        {
            if (finalPriorities[i] > highestPriority)
            {
                bestDirectionIndex = i;
                highestPriority = finalPriorities[i];
            }
        }

        bestDirection = directions[bestDirectionIndex];
        
    }

    public void calculateDirection()
    {
        targetForward = Vector3.ProjectOnPlane(currentDirection.transform.position - transform.position, transform.up).normalized;
        targetRight = Vector3.Cross(Vector3.ProjectOnPlane(currentDirection.transform.position - transform.position, transform.up).normalized, transform.up);

        directions[0] = targetForward;
        directions[1] = (targetForward + (targetRight * detector1)).normalized;
        directions[2] = (targetForward + (targetRight * -detector1)).normalized;
        directions[3] = (targetForward + (targetRight * detector2)).normalized;
        directions[4] = (targetForward + (targetRight * -detector2)).normalized;
        directions[5] = (targetForward + (targetRight * detector3)).normalized;
        directions[6] = (targetForward + (targetRight * -detector3)).normalized;
    }

    public float[] getDistances()
    {
        return distances;
    }

    public float getMaxRayDist()
    {
        return maxRayDist;
    }
}
