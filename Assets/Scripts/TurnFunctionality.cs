using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnFunctionality : MonoBehaviour
{
    public float turnSpeed = 500f;

    Transform parentTransform;
    Transform tr;
    //Current (local) rotation around the (local) y axis of this gameobject;
    float currentYRotation = 0f;

    //If the angle between the current and target direction falls below 'fallOffAngle', 'turnSpeed' becomes progressively slower (and eventually approaches '0f');
    //This adds a smoothing effect to the rotation;
    float fallOffAngle = 90f;

    private void Start()
    {
        tr = transform;
        parentTransform = tr.parent;
    }

    public void turnTowards(Vector3 _vector, bool constraint)
    {
        Vector3 _currentForward = tr.forward;

        //Calculate (signed) angle between velocity and forward direction;
        float _angleDifference = VectorMath.GetAngle(_currentForward, _vector, parentTransform.up);

        //Calculate angle factor;
        float _factor = Mathf.InverseLerp(0f, fallOffAngle, Mathf.Abs(_angleDifference));
        
        //Calculate this frame's step;
        float _step = Mathf.Sign(_angleDifference) * _factor * Time.deltaTime * turnSpeed;

        //Clamp step;
        if (_angleDifference < 0f && _step < _angleDifference)
            _step = _angleDifference;
        else if (_angleDifference > 0f && _step > _angleDifference)
            _step = _angleDifference;

        if (constraint)
        {
            //Add step to current y angle;
            currentYRotation += _step;

            //Clamp y angle;
            if (currentYRotation > 360f)
                currentYRotation -= 360f;
            if (currentYRotation < -360f)
                currentYRotation += 360f;
        }

        //Set transform rotation using Quaternion.Euler;
        tr.localRotation = Quaternion.Euler(0f, currentYRotation, 0f);
    }

    void OnDisable()
    {
    }

    void OnEnable()
    {
        currentYRotation = transform.localEulerAngles.y;
    }
}
