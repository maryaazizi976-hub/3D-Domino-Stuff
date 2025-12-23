using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Domino_Rotation : MonoBehaviour
{
    public Animator animator;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Domino")
        {
           animator.enabled = true;
           
        }
        if(collision.gameObject.tag == "Enemy")
        {
            V.e.enemyTouch = true;

        }
    }
   
}
