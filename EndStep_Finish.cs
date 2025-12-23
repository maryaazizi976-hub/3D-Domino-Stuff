using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndStep_Finish : MonoBehaviour
{
    public Animator animator;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Domino")
        {
            animator.enabled = true;
            //TODO: end game stuff...
        }
    }
}
