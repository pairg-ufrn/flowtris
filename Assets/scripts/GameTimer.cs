using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using System.Diagnostics;

public class GameTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gameTimerText;
    [SerializeField] private TextMeshProUGUI debugTimerText;
    [SerializeField] private TextMeshProUGUI realTimeText;
    private float currentTime;
    private int minutesElapsed;
    private int secondsElapsed;

    [SerializeField] private Board gameBoard;//it needs to know the game board so it knows when the user pressed the start game button
    private int timeAppearsCount = 0; // Counter to make the time appear and reappear again 2 times every 5 minutes

    // Start is called before the first frame update
    private void Start()
    {
        currentTime = 0;
        secondsElapsed = 0;
        minutesElapsed = 0;
        if(gameBoard.GetDifficultyLevel() == 0 )
        {
            realTimeText.enabled = true;
        }
        else
        {
            realTimeText.enabled= false;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if(gameBoard.HasPlayerStartedGame() == true && gameBoard.IsGamePaused() == false && gameBoard.IsPlayerInGameOver() == false)
        {
            //UnityEngine.Debug.Log("GameTimer//game time is passing...");
            currentTime += Time.deltaTime;
            minutesElapsed = (int)(currentTime / 60f);
            secondsElapsed = (int) (currentTime - minutesElapsed * 60f);
            UpdateGameTimeAndCheckIfTimerNeedsToAppearInGame();
           

        }

        if(gameBoard.GetDifficultyLevel() == 0)
        {
            UpdateRealTimeDisplay(); // Update real time every frame
        }
        
    }

    private void UpdateGameTimeAndCheckIfTimerNeedsToAppearInGame()
    {
        if(gameBoard.GetDifficultyLevel() == 0 || gameBoard.GetDifficultyLevel() == 1)//difficulty is on easy or flow mode, so the game timer must be updated 
        {
             gameTimerText.text = string.Format("{0:00}:{1:00}", minutesElapsed, secondsElapsed);//the format is specifying that there are arguments 0, 1 and 2 that I pass right after, and the digits after :, like {0:00}, specify that my number has TWO digits (the 00 part)
        }
        if(gameBoard.GetDifficultyLevel() > 0)//difficulty is not on easy, so just the debug timer needs to be updated
        {
            debugTimerText.text = string.Format("{0:00}:{1:00}", minutesElapsed, secondsElapsed);
        }

        if (minutesElapsed != 0 && minutesElapsed % 5 == 0 && secondsElapsed == 0 && timeAppearsCount < 2) // Check if divisible by 5 and not zero and seconds are zero and the timer appeared and reappeared less than two times
        {
            UnityEngine.Debug.Log("gameTimer// it is time for the game time to appear briefly again");
            //if the minuteselapsed are a mulltiple of 5, we'll make it appear briefly
            this.gameBoard.MakeGameTimeAppearBriefly();

        }
        else if (minutesElapsed % 2 != 0)
        {
            timeAppearsCount = 0; // Reset the counter for the next interval
        }
    }


    public string GetMinutesSecondsSpentInGame()
    {
        return string.Format("{0:00}:{1:00}", minutesElapsed, secondsElapsed);
    }

    public int GetMinutesSpentIngame()
    {
        return minutesElapsed;
    }

    private void UpdateRealTimeDisplay()
    {
        if (realTimeText != null)
        {
            DateTime now = DateTime.Now;
            realTimeText.text = now.ToString("HH:mm:ss"); // "HH" for 24-hour format, "mm" for minutes
        }
    }
}
