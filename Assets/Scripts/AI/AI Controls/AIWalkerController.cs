using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIWalkerController : MonoBehaviour
{
    private Mover mover;
    float currentVerticalSpeed = 0f;
    bool isGrounded;
    public float movementSpeed = 7f;
    public float jumpSpeed = 10f;
    public float gravity = 10f;
    [SerializeField] float closetRange = 3f;
    [SerializeField] float furthestRange = 12f;
    [SerializeField] bool hasNoticed = false;
    [SerializeField] bool needsToJump = false;
    Vector3 savedVelocity;

    [SerializeField] LayerMask layerMask;
    ObstacleAvoidance obstacleAvoidance;

    [SerializeField] public Pathfinder pathfinder;
    private List<AstarNode> path;

    public AstarNode startNode;
    public AstarNode goalNode;

    int currentPathIndex;
    bool isStuck = false;
    float stuckTimer = 0;

    bool startReset = false;
    float resetTimer = 5f;

    protected Transform tr;

    // Start is called before the first frame update
    void Start()
    {
        // Get references
        mover = GetComponent<Mover>();
        tr = transform;
        obstacleAvoidance = GetComponent<ObstacleAvoidance>();

        if(startNode != null && goalNode != null)
        {
            path = pathfinder.FindPath(startNode, goalNode);
        }

        if(path != null && path.Count > 0)
        {
            currentPathIndex = 1;
            obstacleAvoidance.currentDirection = path[currentPathIndex].transform;
        }
    }

    void FixedUpdate()
    {
        //Run initial mover ground check;
        mover.CheckForGround();
        //Check whether the character is grounded and store result;
        isGrounded = mover.IsGrounded();
        Vector3 _velocity = Vector3.zero;
        //RaycastHit hit;


        // Request a jump
        //if (Physics.Raycast(npcObject.position, npcObject.forward, out hit, 1.2f, layerMask))
        foreach(float distance in obstacleAvoidance.getDistances())
        {
            if(distance < obstacleAvoidance.getMaxRayDist())
            {
                isStuck = true;
            }
            else
            {
                isStuck = false;
                break;
            }
        }

        if (isStuck)
        {
            stuckTimer += Time.fixedDeltaTime;
        }
        else
        {
            stuckTimer = 0f;
        }

        if(stuckTimer >= 3f)
        {
            needsToJump = true;
            stuckTimer = 0;
        }
        else
        {
            needsToJump = false;
        }

        if(path != null)
        {
            //Add movement to velocity TOWARDS WAYPOINT NODE;
            if (currentPathIndex < path.Count && obstacleAvoidance.currentDirection != null)
            {
                _velocity = obstacleAvoidance.bestDirection * movementSpeed;

                if (Vector3.Distance(path[currentPathIndex].transform.position, transform.position) < 2f)
                {
                    currentPathIndex++;
                    if (currentPathIndex < path.Count)
                    {
                        obstacleAvoidance.currentDirection = path[currentPathIndex].transform;
                        obstacleAvoidance.calculateDirection();
                    }
                    else
                    {
                        startReset = true;
                        resetTimer = 5f;
                    }
                }
            }

            if (startReset)
            {
                resetTimer -= Time.fixedDeltaTime;
                if(resetTimer <= 0)
                {
                    currentPathIndex = 0;
                    startNode = goalNode;
                    goalNode = pathfinder.getAllNodes()[(int)Random.Range(0f, pathfinder.getAllNodes().Length)];
                    path = pathfinder.FindPath(startNode, goalNode);
                    startReset = false;
                }
            }

        }

        //Add movement to velocity TOWARDS PLAYER;
        /*
        if (Vector3.Distance(obstacleAvoidance.advancedWalkerController.transform.position, transform.position) > closetRange && Vector3.Distance(obstacleAvoidance.advancedWalkerController.transform.position, transform.position) < furthestRange)
        {
            hasNoticed = true;
            //_velocity = Vector3.ProjectOnPlane(advancedWalkerController.transform.position - transform.position, tr.up).normalized * movementSpeed;
        }
        else
        {
            hasNoticed = false;
        }
        */
        //Handle gravity;
        if (!isGrounded)
        {
            currentVerticalSpeed -= gravity * Time.fixedDeltaTime;
        }
        else
        {
            if (currentVerticalSpeed <= 0f)
                currentVerticalSpeed = 0f;
        }
        //Handle jumping;
        if (isGrounded && needsToJump)
        {
            currentVerticalSpeed = jumpSpeed;
            isGrounded = false;
        }
        //Add vertical velocity;
        _velocity += tr.up * currentVerticalSpeed;
        mover.SetExtendSensorRange(isGrounded);
        mover.SetVelocity(_velocity);
        savedVelocity = _velocity;
    }

    public Vector3 GetVelocity()
    {
        return savedVelocity;
    }
}
