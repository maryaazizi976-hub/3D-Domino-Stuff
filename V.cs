using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class V : MonoBehaviour
{
   public static V e;
    public bool enemyTouch;
    private void Start()
    {
        if (e != this)
        {
            e= this;
        }
    }

}
