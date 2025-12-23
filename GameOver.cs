using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    public GameObject gameOverPanle;

    void OpenPanle()
    {
        gameOverPanle.SetActive(true);
        Time.timeScale = 0.0f;
    }
    private void Update()
    {
        if (V.e.enemyTouch)
        {
            OpenPanle();
        }
    }

}
