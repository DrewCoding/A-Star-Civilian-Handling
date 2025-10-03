using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnTowardsAIController : MonoBehaviour
{
    AIWalkerController controller;
    //Speed at which this gameobject turns toward the controller's velocity;

    Transform parentTransform;
    Transform tr;

    TurnFunctionality turnFunctionality;
    //Current (local) rotation around the (local) y axis of this gameobject;
    float currentYRotation = 0f;

    //If the angle between the current and target direction falls below 'fallOffAngle', 'turnSpeed' becomes progressively slower (and eventually approaches '0f');
    //This adds a smoothing effect to the rotation;
    float fallOffAngle = 90f;

    //Whether the current controller momentum should be ignored when calculating the new direction;

    //Setup;
    void Start()
    {
        tr = transform;
        parentTransform = tr.parent;
        turnFunctionality = GetComponent<TurnFunctionality>();
        controller = GetComponentInParent<AIWalkerController>();
        //Throw warning if no controller has been assigned;
        if (controller == null)
        {
            Debug.LogWarning("No controller script has been assigned to this 'TurnTowardControllerVelocity' component!", this);
            this.enabled = false;
        }
    }

    void LateUpdate()
    {

        //Get controller velocity;
        Vector3 _velocity;
        _velocity = controller.GetVelocity();

        //Project velocity onto a plane defined by the 'up' direction of the parent transform;
        _velocity = Vector3.ProjectOnPlane(_velocity, parentTransform.up);

        float _magnitudeThreshold = 0.001f;

        //If the velocity's magnitude is smaller than the threshold, return;
        if (_velocity.magnitude < _magnitudeThreshold)
            return;

        //Normalize velocity direction;
        _velocity.Normalize();

        turnFunctionality.turnTowards(_velocity, true);

    }
}
