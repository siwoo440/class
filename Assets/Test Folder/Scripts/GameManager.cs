using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.LowLevel;

public class GameManager : MonoBehaviour
{
    public GameObject gameovertext;
    public Text timetext;
    public Text recordText;

    private float surviveTime;
    private bool isGameover;
    
    void Start()
    {
        surviveTime = 0;
        isGameover = false;
    }

    void Update()
    {
        if(!isGameover)
        {
            surviveTime += Time.deltaTime;
            timetext.text = "Time:" + (int)surviveTime;
        }
        else
        {
            if(Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("test");
            }
        }
    }
    public void EndGame()
    {
        isGameover = true;
        gameovertext.SetActive(true);
        float bestTime = PlayerPrefs.GetFloat("BestTime");
        if(surviveTime > bestTime)
        {
            bestTime = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestTime);
        }
        recordText.text = "Best Time:" + (int)bestTime;
    }
}
