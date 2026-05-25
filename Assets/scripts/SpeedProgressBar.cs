using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpeedProgressBar : MonoBehaviour
{
    private GameObject speedProgressFillBar;//the speed fill bar
    private Slider sliderSpeedProgress;

    private float progressInSpeed;//its value goes from 0 to 1
    private float progressFillSpeed = 0.5f;
    private int stepsInSpeed;//how many speed levels are there
    private int currentSpeedStepLevel;

    private Color32 greenColor = new Color32(42, 173, 0, 255);
    private Color32 yellowColor = new Color32(158, 173, 0, 255);
    private Color32 redColor = new Color32(173, 25, 0, 255);
    private Color32 currentColor;
    

    [SerializeField] private Board gameBoard;

    // Start is called before the first frame update
    private void Awake()
    {
        sliderSpeedProgress = this.gameObject.GetComponent<Slider>();
        speedProgressFillBar = GameObject.FindGameObjectWithTag("speedFillBar");
        //let's set the speed according to the game mode
        if(!PlayerPrefs.HasKey("difficultyLevel"))
        {
            PlayerPrefs.SetInt("difficultyLevel", 1);// 0 is easy, 1 is balanced, 2 is hard
        }
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        if(difficultySelected == 0)//easy mode was selected
        {
            stepsInSpeed = 1;
            currentSpeedStepLevel = 0;
            currentColor = greenColor;

        }
        if(difficultySelected == 1)//flow mode was selected
        {
            stepsInSpeed = 8;
            currentSpeedStepLevel = 5;
            progressInSpeed = (float)this.currentSpeedStepLevel / (float)stepsInSpeed;//this progress in mission goes from 0 to 1 and it's important to increase the progress bar
            currentColor = yellowColor;
        }
        if(difficultySelected == 2)//anxiety mode is selected
        {
            stepsInSpeed = gameBoard.getPossibleSpeedsNumberInHardMode() - 1;//the -1 is because there's a initial speed so we don't have to count it as speeds
            currentSpeedStepLevel = 0;
            currentColor = greenColor;

        }

        Image fillBarImage = speedProgressFillBar.GetComponent<Image>();
        //Debug.Log("speedprogressbar.cs Awake() fillbarImage=" + fillBarImage);
        //Debug.Log("speedprogressbar.cs Awake() fillbarImage color" + fillBarImage.color);
        //Debug.Log("speedprogressbar.cs Awake() current color" + currentColor);
        if(fillBarImage != null)
        {
            fillBarImage.color = currentColor;
        }

    }
    void Start()
    {
            
    }

    // Update is called once per frame
    void Update()
    {
        if(sliderSpeedProgress.value < progressInSpeed)
        {
            sliderSpeedProgress.value += progressFillSpeed * Time.deltaTime;
        }
        if(sliderSpeedProgress.value > progressInSpeed)
        {
            sliderSpeedProgress.value -= progressFillSpeed * Time.deltaTime;
        }
    }

    private IEnumerator LerpColorOfFillBar (Color fromColor, Color toColor, float duration, int repetitions) {//duration is in seconds
       //Debug.Log("start lerping color from color " + fromColor + " to color " + toColor);
        Image fillBarImage = speedProgressFillBar.GetComponent<Image>();
        if(fillBarImage == null)
        {
            //Debug.Log("not lerping color! fill image is null");
            yield break;
        }
        for (int i = 0; i < repetitions; ++i) {
            //Debug.Log("lerping color repetition 1. to color:" + toColor); 
            float counter = 0;

            while (counter < duration) {
                counter += Time.deltaTime;

                float colorTime = counter / duration;
            //Debug.Log (colorTime);

            //Change color
                fillBarImage.color = Color.Lerp (fromColor, toColor, counter / duration);
            //Wait for a frame. yield return null is called so that the frame doesn't stutter while changing
            yield return null;
            }
            Color tmp = fromColor;
            fromColor = toColor;
            toColor = tmp;
        }
    }

    public void IncrementSpeed(int howManyStepsProgressed)//ammount progressed goes from 0 to 1
    {
        this.currentSpeedStepLevel = this.currentSpeedStepLevel + howManyStepsProgressed;
        progressInSpeed = (float)this.currentSpeedStepLevel / (float)stepsInSpeed;//this progress in mission goes from 0 to 1 and it's important to increase the progress bar
        Debug.Log("current speed step level=" + currentSpeedStepLevel + "; steps in speed=" + stepsInSpeed);
        if(progressInSpeed <= 0.25 && currentColor.Equals(greenColor) == false)
        {
            StartCoroutine(LerpColorOfFillBar(currentColor, greenColor, 1f, 1));
            currentColor = new Color32(42, 173, 0, 255);
        }
        else if(progressInSpeed > 0.25 && progressInSpeed <= 0.75 && currentColor.Equals(yellowColor) == false)
        {
            StartCoroutine(LerpColorOfFillBar(currentColor, yellowColor, 1f, 1));
            currentColor = new Color32(158, 173, 0, 255);
        }
        else if(progressInSpeed > 0.75 && currentColor.Equals(redColor) == false)
        {
            StartCoroutine(LerpColorOfFillBar(currentColor, redColor, 1f, 1));
            currentColor = new Color32(173, 25, 0, 255);
        }
    }

    public void DecrementSpeed(int howManyStepsDecremented)
    {
        Debug.Log("current speed step level=" + currentSpeedStepLevel + "; steps in speed=" + stepsInSpeed);
        //Debug.Log("decrementing speed hud");
        this.currentSpeedStepLevel = this.currentSpeedStepLevel - howManyStepsDecremented;
        progressInSpeed = (float)this.currentSpeedStepLevel / (float)stepsInSpeed;//this progress in mission goes from 0 to 1 and it's important to increase the progress bar
        //Debug.Log("progress in speed=" + progressInSpeed);
        if(progressInSpeed <= 0.25 && currentColor.Equals(greenColor) == false)
        {
            StartCoroutine(LerpColorOfFillBar(currentColor, greenColor, 1f, 1));
            currentColor = new Color32(42, 173, 0, 255);
        }
        else if(progressInSpeed > 0.25 && progressInSpeed <= 0.75 && currentColor.Equals(yellowColor) == false)
        {
            StartCoroutine(LerpColorOfFillBar(currentColor, yellowColor, 1f, 1));
            currentColor = new Color32(158, 173, 0, 255);
        }
        else if(progressInSpeed > 0.75 && currentColor.Equals(redColor) == false)
        {
            StartCoroutine(LerpColorOfFillBar(currentColor, redColor, 1f, 1));
            currentColor = new Color32(173, 25, 0, 255);
        }
    }
}
