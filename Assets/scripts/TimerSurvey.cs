using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerSurvey : MonoBehaviour //this class will count the minutes and seconds the player took to answer the survey
{
    private bool timerStarted;
    private float currentTime;//this will be used to count time here and then 
    private float minutesElapsed;
    private float secondsElapsed;

    // Start is called before the first frame update
    void Start()
    {
        minutesElapsed = 0;
        secondsElapsed = 0;
        currentTime = 0;
    }

    public void StartTimer()
    {
        timerStarted = true;
    }

    public void StopTimer()
    {
        timerStarted = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (timerStarted == true)
        {
            currentTime += Time.deltaTime;
            minutesElapsed = (int)(currentTime / 60f);
            secondsElapsed = (int)(currentTime - minutesElapsed * 60f);
        }
    }

    public string GetMinutesSecondsSpentInSurvey()
    {
        return string.Format("{0:00}:{1:00}", minutesElapsed, secondsElapsed);
    }

    public void ResetTimer()
    {
        minutesElapsed = 0;
        secondsElapsed = 0;
        currentTime = 0;
    }


}
