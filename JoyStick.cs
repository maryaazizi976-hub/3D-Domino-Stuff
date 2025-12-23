using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoyStick : MonoBehaviour
{
    public FixedJoystick fixedJoystick;
    public Vector2 SendJoyDirection()
    {
        Vector2 f = fixedJoystick.Direction;
        return f;
    }
    public bool AreChange()
    {
        if (fixedJoystick.Horizontal == 0 || fixedJoystick.Vertical == 0)
        {
            return false;
        }
        else
        { 
            return true;
        }
    }
}