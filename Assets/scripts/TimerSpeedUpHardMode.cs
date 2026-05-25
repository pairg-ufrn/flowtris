using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerSpeedUpHardMode : MonoBehaviour
{
    private float timer;//this weill be used to count time here and then 
    [SerializeField] Board board;//it needs to know board so it can speed up game
    // Start is called before the first frame update
    private float [] possibleSpeedUpWaitingTimes = new float [] {25f, 20f, 15f, 10f, 10f, 2.5f, 2.5f, 2.5f, 1.25f, 1.25f, 1f};//the waiting times for a speed up piece 
    private int indexSpeedUpWaitingTime;
    private float currentWaitingTimeToSpeedUp;
    private bool timerStarted;
    void Start()
    {
        timer = 0f;
        indexSpeedUpWaitingTime = 0;
        currentWaitingTimeToSpeedUp = possibleSpeedUpWaitingTimes[indexSpeedUpWaitingTime];
        timerStarted = false;

    }

    public void StartTimer()
    {
        timerStarted = true;
    }

    public bool IsItTimeToSpeedUp()
    {
        if(indexSpeedUpWaitingTime + 1 < possibleSpeedUpWaitingTimes.Length)//first barrier: there's still times possible for speeding up
        {
            if(timer > currentWaitingTimeToSpeedUp)//second barrier: the timer already got to the current speed up waiting time
            {
                return true;
            }
            else{
                return false;
            }
        }
        else{
            return false;
        }
    }


    // Update is called once per frame
    void Update()
    {
        if(timerStarted == true)
        {
             timer += Time.deltaTime;
            if(IsItTimeToSpeedUp() == true)
            {
                //speed up occurs, but only in hardmode 
                if(board.GetDifficultyLevel() == 2 && board.IsPlayerInGameOver() == false)
                {
                    board.SpeedUpGame();
                    indexSpeedUpWaitingTime++;
                    currentWaitingTimeToSpeedUp = possibleSpeedUpWaitingTimes[indexSpeedUpWaitingTime];
                }
                timer = 0f;
            }
        }
       
    }
}
