using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Domino_Start : MonoBehaviour         // must be change later
{
    public Animator animator;
    bool z;
    private void Update()
    {
        z = Input.GetKeyDown(KeyCode.Z);
        if (z)
        {
            animator.enabled = true;

        }
    }
}
