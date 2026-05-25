using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using Lean.Localization;

public class MissionProgressBar : MonoBehaviour
{
    private Slider sliderMissionProgress;

    private int totalMissionsClearedInMatch;

    private float progressInMission;//its value goes from 0 to 1
    private float progressFillSpeed = 0.5f;

    
    private readonly string [] missions = new string [] {"7;Complete 7 singles", "5;Complete 5 singles", "3;Complete 3 singles", "5;Complete 5 doubles", "3;Complete 3 doubles", "2;Complete 2 triples", "1;Complete 1 triple", "1; Complete 1 flowtris"};//the missions in the game
    [SerializeField] private Sprite [] imagesExampleMissions;//index 0 = example singles; 1 = example doubles; 2 = example triples; 3 = example tetris
    private String activeMission;
    private bool isAMissionCurrentlyActive;//a boolean that will be able to tell if a user has accepted a mission
    private int missionWorth; 
    private int stepsInCurrentMission;
    private int stepsProgressedInMission;

    private TMP_Text missionText;
    private TMP_Text missionRewardText;//the label that specifies how many points is the current mission worth it 
    private TMP_Text missionProgressText;
    private bool isPlayerChangingMission;

    private GameObject progressFillBar;//the fill bar
    private GameObject illustrationExampleMission;//the gameobject givig the example of the mission to accomplish
    private bool fillBarIsChangingColor;

    [SerializeField] private Board gameBoard;//the game Board and responsible for calculating points for each mission
    [SerializeField] private AudioManager sfxManager;//the manager responsible for sound FXs

    [SerializeField] private GameObject missionModePanel;//the whole mission mode panel and all its components.
    private bool isMissionInFadeOutFadeInProcess;//the mission is in the process of changing, and the mission panel es fading out/fading in 

    [SerializeField] GameObject panelTextAcceptOrSkipMission;//the texts asking if player accepts mission or not
    [SerializeField] GameObject panelTextMissionAccepted;//when the player accepts a mission, this text appears instead of the panel asking to accept or skip mission
    [SerializeField] LeanLocalization localizationManager;

    private float currentTime;//it will be used to remind the user of the mission from time to time
    public int GetCurrentMissionWorth()
    {
        return this.missionWorth;
    }

    public int GetTotalMissionsCleared()
    {
        return this.totalMissionsClearedInMatch;
    }

    private void Awake()
    {
        sliderMissionProgress = this.gameObject.GetComponent<Slider>();
        totalMissionsClearedInMatch = 0;
        progressInMission = 0;
        missionWorth = 0;
        stepsProgressedInMission = 0;
        missionText = GameObject.FindGameObjectWithTag("Mission").GetComponent<TMP_Text>();
        missionProgressText = GameObject.FindGameObjectWithTag("MissionProgress").GetComponent<TMP_Text>();
        progressFillBar = GameObject.FindGameObjectWithTag("MissionFillBar");
        illustrationExampleMission = GameObject.FindGameObjectWithTag("ImageExampleMission");
        missionRewardText = GameObject.FindGameObjectWithTag("TextRewardMission").GetComponent<TMP_Text>();
        fillBarIsChangingColor = false;
        isPlayerChangingMission = false;
        isMissionInFadeOutFadeInProcess = false;
        isAMissionCurrentlyActive = false;
        currentTime = 0;
    }
    // Start is called before the first frame update
    void Start()
    {
        AssignNewRandomMission();
        /*IncrementProgressMission(1);
        StartCoroutine(CompleteMission());*/
        
    }



    // Update is called once per frame
    void Update()
    {
        if(sliderMissionProgress.value < progressInMission)
        {
            //Debug.Log("updating mission slider. slider mission progress" + sliderMissionProgress.value + "<" + progressInMission);
            sliderMissionProgress.value += progressFillSpeed * Time.deltaTime;
        }
        /*Image fillBarImage = progressFillBar.GetComponent<Image>();
         fillBarImage.color = Color.Lerp(fillBarImage.color, Color.red, Mathf.PingPong(Time.time * 0.01f, 1.0f));*/
        if(Input.GetKeyDown(KeyCode.Backspace) && this.gameBoard.IsGamePaused() == false)
        {
            //player doesn't accept the mission proposed to him and wants to skip a mission
            if(this.isAMissionCurrentlyActive == true)
            {
                //sfxManager.PlaySFX(sfxManager.errorSFX);
            }
            else
            {
                //player CAN request a new mission, so let's change the mission
                if(this.isMissionInFadeOutFadeInProcess == false)
                {
                    this.isPlayerChangingMission = true;//isPlayerChangingMission will remain true until FadeIsDoneAssigner.cs changes it. it's a code associated to an animation step in mission mode panel, step "missionModeDissappear" in the Animator window
                    this.isMissionInFadeOutFadeInProcess = true;
                    //we'll can the animator in mission mode so it can start the fade in fade out process animation. when the animation is halfway, NewMissionAssigner will call AssignNewRandomMission()
                    Animator missionModePanelAnimator = missionModePanel.GetComponent<Animator>();
                    missionModePanelAnimator.SetTrigger("MissionSkipped");

                }
            }

        }
        if((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && this.gameBoard.IsGamePaused() == false && isAMissionCurrentlyActive == false)
        {
            //there isn't a mission currently active
            //the player accepted the mission proposed to him and will set the mission as active
            AcceptCurrentMission();
        }

        if(gameBoard.IsGamePaused() == false && gameBoard.IsPlayerInGameOver() == false)
        {
            currentTime += Time.deltaTime;
            if(currentTime >= 20)
            {
                //Debug.Log("missionProgressBar: it has passed 20 minutes");
                if(isAMissionCurrentlyActive == false && gameBoard.IsGamePaused() == false && gameBoard.IsPlayerInGameOver() == false)
                {
                    //Debug.Log("and yet a mission is not currently active");
                    //let's remind the player that there's a mission yet to be accepted
                    this.StartMissionReminderProcess();
                }
                currentTime = 0;
            }
        }
    }

    public void MissionFadeInFadeOutProcessIsDone()
    {
        this.isMissionInFadeOutFadeInProcess = false;
    }

    public bool IsAMissionInProgress()
    {
        return this.isAMissionCurrentlyActive;
    }

    public void AcceptCurrentMission()
    {
        this.isAMissionCurrentlyActive = true;
        this.panelTextAcceptOrSkipMission.SetActive(false);
        this.panelTextMissionAccepted.SetActive(true);
        Animator animatorMissionAccepted = panelTextMissionAccepted.GetComponent<Animator>();
        animatorMissionAccepted.SetTrigger("showFadeMission");
        Debug.Log("a mission was accepted.panel mission accepted is active=" + this.panelTextMissionAccepted.activeSelf);
    }

    public void IncrementProgressMission(int howManyStepsProgressed)//ammount progressed goes from 0 to 1
    {
        this.stepsProgressedInMission = this.stepsProgressedInMission + howManyStepsProgressed;
        //Debug.Log("steps progressed in mission:" + this.stepsProgressedInMission);
        //Debug.Log("steps in current mission:" + this.stepsInCurrentMission);
        String newProgressText = this.stepsProgressedInMission + " / " + this.stepsInCurrentMission;
        missionProgressText.SetText(newProgressText);
        progressInMission = (float)this.stepsProgressedInMission / (float)stepsInCurrentMission;//this progress in mission goes from 0 to 1 and it's important to increase the progress bar
        //Debug.Log("new progress in mission:" + progressInMission);
    }



    public void ResetProgressMission()
    {
        progressInMission = 0;
        sliderMissionProgress.value = 0;
        this.stepsProgressedInMission = 0;
    }

    public bool HasPlayerAdvancedInMission(int numberRowsCleared)
    {
        if(this.activeMission.Contains("single") && numberRowsCleared == 1)
        {
            return true;
        }
        else if (this.activeMission.Contains("double") && numberRowsCleared == 2)
        {
            return true;
        }
        else if(this.activeMission.Contains("triple") && numberRowsCleared == 3)
        {
            return true;
        }
        else if(this.activeMission.Contains("flowtris") && numberRowsCleared == 4)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void AssignNewRandomMission()
    {
        Debug.Log("assigning a new mission");
        int indexNewMission = UnityEngine.Random.Range(0, this.missions.Length);
        String [] dataNewMission = missions[indexNewMission].Split(";");
        String newMission = dataNewMission[1];
        while(newMission == activeMission)
        {
            //the player must not get a repeated mission
            indexNewMission = UnityEngine.Random.Range(0, this.missions.Length);
            dataNewMission = missions[indexNewMission].Split(";");
            newMission = dataNewMission[1];
        }

        this.missionText.SetText(newMission);
        this.activeMission = newMission;
        this.stepsInCurrentMission = Int32.Parse(dataNewMission[0]);
        //now we need to know how many steps are in current mission

        ResetProgressMission();
        //now we just need to change the text describing mission progress
         String newProgressText = this.stepsProgressedInMission + " / " + this.stepsInCurrentMission;
        missionProgressText.SetText(newProgressText);
        //and set the picture that gives the example of the new mission
        this.ChangeExampleMissionPicture();
        //and update how many points is mission worth it
        int howManyLinesIsMissionWorth = this.HowManyLinesClearIsCurrentMissionWorthIt();
        //Debug.Log("new random mission:" + this.activeMission);
        //Debug.Log("new random mission. how many lines is mission worth:" + howManyLinesIsMissionWorth);
        int pointsWorth = gameBoard.HowManyPointsIsScoreWorthIt(howManyLinesIsMissionWorth, true);
        string newMissionRewardText; 
        if(localizationManager.CurrentLanguage == "Portuguese")
        {
            newMissionRewardText = "PRÊMIO: +" + pointsWorth + " PONTOS";
        }
        else
        {
            newMissionRewardText = "REWARD: +" + pointsWorth + " POINTS";
        }
        this.missionWorth = pointsWorth;
        this.missionRewardText.text = newMissionRewardText;
        this.isPlayerChangingMission = false;//new mission was set
        //Debug.Log("new mission was assigned");
        this.panelTextAcceptOrSkipMission.SetActive(true);
        this.panelTextMissionAccepted.SetActive(false);
        this.isAMissionCurrentlyActive = false;//the player still didn't accept the mission, so it's not active yet. it will acept typing Y or N
    }

    public void ChangeExampleMissionPicture()
    {
        if(illustrationExampleMission != null && this.activeMission != null)
        {
            SpriteRenderer spriteRendererMissionExample = this.illustrationExampleMission.GetComponent<SpriteRenderer>();
            if(this.activeMission.Contains("single"))
            {
                spriteRendererMissionExample.sprite = imagesExampleMissions[0];
            }
            else if(this.activeMission.Contains("double"))
            {
                spriteRendererMissionExample.sprite = imagesExampleMissions[1];
            }
            else if(this.activeMission.Contains("triple"))
            {
                spriteRendererMissionExample.sprite = imagesExampleMissions[2];
            }
            else if(this.activeMission.Contains("flowtris"))
            {
                spriteRendererMissionExample.sprite = imagesExampleMissions[3];
            }
            
        }
        
    }

    public bool HasPlayerClearedWholeObjective()
    {
        if(this.stepsProgressedInMission >= this.stepsInCurrentMission)
        {
            return true;
        }
        else{
            return false;
        }
    }

    public int HowManyLinesClearIsCurrentMissionWorthIt()
    {
        int missionStringNumberValue = ParseMissionStringIntoNumber(this.activeMission);
        if(this.stepsInCurrentMission  == 3 && missionStringNumberValue == 1)
        {
            return 2;
        }
        else if ((stepsInCurrentMission == 5 && missionStringNumberValue == 5) ||
                    (stepsInCurrentMission == 3 && missionStringNumberValue == 2) ||
                    (stepsInCurrentMission == 1 && missionStringNumberValue == 3))
        {
            return 3;
        }
        else{
            return 4;
        }

    }

    public int ParseMissionStringIntoNumber(String missionString)
    {
        //this function is used for calcullating how many points is a mission worth it
        if(missionString.Contains("triple"))
        {
            return 3;
        }
        else if(missionString.Contains("double"))
        {
            return 2;
        }
        else{
            return 1;
        }
    }

    public bool IsThePlayerInProcessOfChangingMission()
    {
        return this.isPlayerChangingMission;
    }

    public IEnumerator CompleteMission()
    {
        this.totalMissionsClearedInMatch++;
        Debug.Log("starting process complete mission");
        this.isPlayerChangingMission = true;
        //first let's change the bar color to green
        Image fillBarImage = progressFillBar.GetComponent<Image>();
        Color32 greenColor = new Color32(83, 255, 120, 255);
        this.fillBarIsChangingColor = true;
        StartCoroutine(LerpColorOfFillBar(fillBarImage.color, greenColor, 1f, 1));
        while(fillBarIsChangingColor == false)
        {
            yield return new WaitForSeconds(0.2f);
        }
        Debug.Log("fillbar is not changing color anymore");
        Animator missionModePanelAnimator = missionModePanel.GetComponent<Animator>();
        missionModePanelAnimator.SetTrigger("MIssionCleared");
        Debug.Log("ending process complete mission");
        //return its color to white after 1s
        /*yield return new WaitForSeconds(2f);
        //assign a new mission
        isMissionInFadeOutFadeInProcess = true;
        Debug.Log("isMissionInFadeOutFadeInProcess = true");
        StartCoroutine(FadeOutFadeInMissionAndAssignNewMission());
        Debug.Log("StartCoroutine(FadeOutFadeInMissionAndAssignNewMission()");
        yield return new WaitForSeconds(1f);
        fillBarImage.color = whiteColor;
        Debug.Log("fillbarImage color=" + whiteColor);
        //AssignNewRandomMission();
        Debug.Log("ending process complete mission");*/
      
    }

    private IEnumerator LerpColorOfFillBar (Color fromColor, Color toColor, float duration, int repetitions) {//duration is in seconds
       
        Image fillBarImage = progressFillBar.GetComponent<Image>();
        if(fillBarImage == null)
        {
            //Debug.Log("not lerping color! fill image is null");
            fillBarIsChangingColor = false;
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
            //Wait for a frame
            yield return null;
            }
            Color tmp = fromColor;
            fromColor = toColor;
            toColor = tmp;
        }
        fillBarIsChangingColor = false;
    }
    private IEnumerator RemindOfNewMission()
    {
        if(this.isAMissionCurrentlyActive == true)
        {
            yield return null;//the player already accepted a new mission, so the reminder thread don't need to remind him
        }
        else{
            if(this.isAMissionCurrentlyActive == false)
            {
                //the player still didn't accept a mission, let's remind him with a sound
                if(panelTextAcceptOrSkipMission != null)
                {
                    Animator animatorPanelAcceptMission = panelTextAcceptOrSkipMission.GetComponent<Animator>();
                    animatorPanelAcceptMission.SetTrigger("vibrate");
                    yield return new WaitForSeconds(0.5f);
                    sfxManager.PlaySFX(sfxManager.misionRingfx);
                }
            }
        }
    }

    public void StartMissionReminderProcess()
    {
        StartCoroutine(RemindOfNewMission());
    }

    /*private IEnumerator FadeMissionModePanel(float startAalpha, float targetAlpha, float fadeDuration)
    {

        if(missionModePanel != null)
        {
            //Debug.Log("start fading mission mode panel");
            //first let's fade all mission panel children with a canvasRenderer
            CanvasRenderer [] renderersMissionPanel = missionModePanel.GetComponentsInChildren<CanvasRenderer>();
            float currentTime = 0f;
            while(currentTime < fadeDuration)
            {
                currentTime += Time.deltaTime;
                //calculate the current alpha value
                float alpha = Mathf.Lerp(startAalpha, targetAlpha, currentTime / fadeDuration);
                foreach (CanvasRenderer rendererMissionPanel in renderersMissionPanel)
                {
                    rendererMissionPanel.SetAlpha(alpha);
                }

                yield return null;
            }
            //ensure that the final alpha value is set
            foreach (CanvasRenderer renderer in renderersMissionPanel)
            {
               renderer.SetAlpha(targetAlpha);
            }
            //lastly, let's fade all mission panel children with a SpriteRenderer, ans sprite renderers are different from canvas renderers, and we CANNOT convert alpha values as the same way
            SpriteRenderer [] spriteRenderersMissionPanel = missionModePanel.GetComponentsInChildren<SpriteRenderer>();
            currentTime = 0f;
            while(currentTime < fadeDuration)
            {
                currentTime += Time.deltaTime;
                //calculate the current alpha value
                float alpha = Mathf.Lerp(startAalpha, targetAlpha, currentTime / fadeDuration);
                foreach (SpriteRenderer rendererMissionPanel in spriteRenderersMissionPanel)
                {
                    Color color = rendererMissionPanel.color;
                    color.a = targetAlpha;
                    rendererMissionPanel.color = color;
                }

                yield return null;
            }
            //ensure that the final alpha value is set
            foreach (SpriteRenderer renderer in spriteRenderersMissionPanel)
            {
               Color color = renderer.color;
               color.a = targetAlpha;
               renderer.color = color;
            }



        }
        else{
            //Debug.Log("mission mode panel is null. fading is not possible");
            yield return null;
        }
        
    }

     



   



    private IEnumerator FadeOutFadeInMissionAndAssignNewMission()
    {
        Debug.Log("fading out and in the mission to assign a new mission");
        //this method creates a fade out fade in effect, and only by a single thread
        yield return FadeMissionModePanel(1f, 0f, 1f);
        AssignNewRandomMission();
        yield return FadeMissionModePanel(0f, 1f, 1f);
        this.isMissionInFadeOutFadeInProcess = false;
        Debug.Log("finished fading out and in the mission to assign a new mission");

    }
    */

    
    
}
