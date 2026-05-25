using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using System;

public class SurveyProgressBarSystem : MonoBehaviour
{
    private string [] surveyQuestionsLong = new string[] { "1. I had the skill needed to overcome the game challenges.", "2. The game was winnable.", "3. I felt the game was challenging, not a burden.", "4. The game remained challenging.", "5. I clearly knew what I had to do in the game.", "6. I felt like I was able to achieve the game objectives.", "7. The game goals were doable for the time I normally have to play.", "8. I felt like I could win the game, with practice.", "9. The game teaches me how to play.", "10. It's easy to learn how to play the game.", "11. The game lets me think of my own strategies.", "12. I understood how the game works.", "13. I was able to play the game without feeling too much effort.", "14. The way to play was easy and light.", "15. I felt at ease with the amount of things to do in the game.", "16. Overall, I felt that the game flowed well.", "17. I stayed focused on completing the game challenges.", "18. Sound elements helped me feel focused on the game.", "19. The rules on which the game works helped me feel focused in the game.", "20. I was able to avoid distractions while playing.", "21. I could develop my own game strategies.", "22. My choices contributed to the direction of the game.", "23. I felt in control of the game situation.", "24. I was fine with spending my time to play the game.", "25. I felt like no one judged me when I played.", "26. Nothing was going through my head, just the game.", "27. I was fine with ignoring the time spent playing the game.", "28. I was able to avoid feeling pressured for time during the game.", "29. Time passed without me even noticing.", "30. The game remained fun while playing.", "31. I feel like my gaming experience was unique.", "32. I feel like playing this game again.", "33. Win or lose, I had a good time."};
    private string [] surveyQuestionsShort = new string[] { "1. I had the skill needed to overcome the game challenges.", "2. I felt like I was able to achieve the game objectives.", "3. I understood how the game works.", "4. I was able to play the game without feeling too much effort.", "5. I felt at ease with the amount of things to do in the game.", "6. I stayed focused on completing the game challenges.", "7. I felt in control of the game situation.", "8. I could develop my own game strategies.", "9. Time passed without me even noticing.", "10. I was fine with ignoring the time spent playing the game.", "11. Nothing was going through my head, just the game.", "12. I feel like playing this game again.", "13. Win or lose, I had a good time." };
    private string[] surveyFSS2QuestionsLong = new string[] { "1. I was challenged, but I believed my skills would allow me to meet the challenge.", "2. I did things correctly without thinking about trying to do so.", "3. I knew clearly what I wanted to do.", "4. It was really clear to me how I was going.", "5. My attention was focused entirely on what I was doing.", "6. I had a sense of control over what I was doing.", "7. I was not concerned with what others may have been thinking of me.", "8. Time seemed to alter (either slowed down or speeded up).", "9. I really enjoyed the experience of what I was doing.", "10. My abilities matched the challenge of what I was doing.", "11. Things just seemed to be happening automatically.", "12. I had a strong sense of what I wanted to do.", "13. I was aware of how well I was doing.", "14. It was no effort to keep my mind on what was happening.", "15. I felt like I could control what I was doing.", "16. I was not concerned with how others may have been evaluating me.", "17. The way time passed seemed to be different from normal.", "18. I loved the feeling of what I was doing, and want to capture this feeling again.", "19. I felt I was competent enough to meet the demands of the situation.", "20. I did things automatically, without thinking too much.", "21. I knew what I wanted to achieve.", "22. I had a good idea about how well I was doing while I was involved in the task/activity.", "23. I had total concentration.", "24. I had a feeling of total control over what I was doing.", "25. I was not concerned with how I was presenting myself.", "26. It felt like time went by quickly.", "27. The experience left me feeling great.", "28. The challenge and my skills were at an equally high level.", "29. I did things spontaneously and automatically without having to think.", "30. My goals were clearly defined.", "31. I could tell by the way things were progressing how well I was doing.", "32. I was completely focused on the task at hand.", "33. I felt in total control of my actions.", "34. I was not worried about what others may have been thinking of me.", "35. I lost my normal awareness of time.", "36. I found the experience extremely rewarding" };
    private string[] surveyFSS2QuestionsShort = new string[] { "1. I felt I was competent enough to meet the demands of the situation.", "2. I did things spontaneously and automatically without having to think.", "3. I had a strong sense of what I wanted to do.", "4. I had a good idea about how well I was doing while I was involved in the task/activity.", "5. I was completely focused on the task at hand.", "6. I had a feeling of total control over what I was doing.", "7. I was not worried about what others may have been thinking of me.", "8. The way time passed seemed to be different from normal.", "9. I found the experience extremely rewarding."};
    private string [] surveyAnswers;
    private int playerAgreedLongSurvey;//1 means that the player has agreed on filling the long survey. 0 is agreement that he agreed on short
    private int whichSurveyGOESOrFSS2;//0 means that the player will fill out the GOES scale. 1 means that the player will fill the FSS-2 scale
    private String[] surveyQuestionsActualSurvey;//which questions will be displayed for the player, according to the previous ints
    private int pointerArraySurveyQuestions;
    private int pointerArraySurveyAnswers;
    TMP_Text surveyQuestionText;
    [SerializeField]ToggleGroup surveyToggleGroup;

    private Slider surveyProgressSlider;
    [SerializeField] GameObject buttonBackSurvey;
    [SerializeField] GameObject buttonNextSurvey;
    [SerializeField] GameObject toggleGroupSurveyPanel;
    [SerializeField] Board gameBoard; //it needs to knw the game board so it goes to game over after finishing the survey

    private float progressInSurvey;//its value goes from 0 to 1
    private float progressFillSpeed = 0.5f;
    private int stepsInSurvey;//how many survey step levels are there
    private int currentSurveyStepLevel;

    private string inputTextWhyQuit;//the input text the player receives if he quit the game, asking why he quit the game
    [SerializeField] TMP_InputField inputWhyQuitField;
    [SerializeField] GameObject inputWhyQuitGame;
    [SerializeField] GameObject buttonSubmitForm;
    // Start is called before the first frame update
    void Start()
    {
        inputTextWhyQuit = "";
        pointerArraySurveyQuestions = 0;
        pointerArraySurveyAnswers = 0;
        this.playerAgreedLongSurvey = PlayerPrefs.GetInt("playeragreedlongsurvey");
        this.surveyQuestionText = GameObject.FindGameObjectWithTag("surveyQuestion").GetComponent<TMP_Text>();
        whichSurveyGOESOrFSS2 = 1;//CHANGE THIS ON FINAL VERSION
        /*System.Random r = new System.Random();
        whichSurveyGOESOrFSS2 = r.Next(0, 1);*/
        if (playerAgreedLongSurvey == 1 && whichSurveyGOESOrFSS2 == 0)
        {
            this.surveyQuestionsActualSurvey = surveyQuestionsLong;
            /*surveyAnswers = new string[surveyQuestionsLong.Length];
            this.surveyQuestionText.text = surveyQuestionsLong[0];
            stepsInSurvey = surveyQuestionsLong.Length; */
        }
        else if (playerAgreedLongSurvey == 1 && whichSurveyGOESOrFSS2 == 1)
        {
            this.surveyQuestionsActualSurvey = surveyFSS2QuestionsLong;
            /*surveyAnswers = new string[surveyFSS2QuestionsLong.Length];
            this.surveyQuestionText.text = surveyFSS2QuestionsLong[0];
            stepsInSurvey = surveyFSS2QuestionsLong.Length;*/
        }
        else if (playerAgreedLongSurvey == 0 && whichSurveyGOESOrFSS2 == 0)
        {
            this.surveyQuestionsActualSurvey = surveyQuestionsShort;
            /*surveyAnswers = new string[surveyQuestionsShort.Length];
            this.surveyQuestionText.text = surveyQuestionsShort[0];
            stepsInSurvey= surveyQuestionsShort.Length;*/
        }
        else
        {
            this.surveyQuestionsActualSurvey = surveyFSS2QuestionsShort;
            /*surveyAnswers = new string[surveyFSS2QuestionsShort.Length];
            this.surveyQuestionText.text = surveyFSS2QuestionsShort[0];
            stepsInSurvey = surveyFSS2QuestionsShort.Length;*/
        }

        surveyAnswers = new string[surveyQuestionsActualSurvey.Length];
        this.surveyQuestionText.text = surveyQuestionsActualSurvey[0];
        stepsInSurvey = surveyQuestionsActualSurvey.Length;

        progressInSurvey = 0;
        surveyProgressSlider = this.GetComponent<Slider>();

 


    }

    // This method is called when the script instance is enabled.
    private void OnEnable()
    {
        //the input form on why quitting game and the submit form are set to empty at the start when the survey is showed
        inputWhyQuitGame.SetActive(false);
        buttonSubmitForm.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if (surveyProgressSlider.value < progressInSurvey)
        {
            surveyProgressSlider.value += progressFillSpeed * Time.deltaTime;
        }
        if (surveyProgressSlider.value > progressInSurvey)
        {
            surveyProgressSlider.value -= progressFillSpeed * Time.deltaTime;
        }
    }

    public int GetToggleIndex(Toggle toggle)
    {
        // Get all toggles in the ToggleGroup
        Toggle[] allToggles = surveyToggleGroup.GetComponentsInChildren<Toggle>();

        // Find the index of the target toggle in the array
        for (int i = 0; i < allToggles.Length; i++)
        {
            if (allToggles[i] == toggle)
            {
                return i;
            }
        }

        // Toggle not found
        return -1;
    }

    public void SetToggleByIndex(int index)
    {
        // Get all toggles in the ToggleGroup
        Toggle[] allToggles = surveyToggleGroup.GetComponentsInChildren<Toggle>();

        // Ensure the index is within valid range
        if (index >= 0 && index < allToggles.Length)
        {
            // Deactivate all toggles in the group
            surveyToggleGroup.SetAllTogglesOff();

            // Set the desired toggle to be active
            allToggles[index].isOn = true;
        }
        else
        {
            Debug.LogError("Invalid toggle index");
        }
    }

    public void IncrementSurveyProgressInOne()
    {
        this.currentSurveyStepLevel = currentSurveyStepLevel + 1;
        progressInSurvey = (float)this.currentSurveyStepLevel / (float)stepsInSurvey;
    }

    public void DecrementSurveyProgressInOne()
    {
        this.currentSurveyStepLevel = currentSurveyStepLevel - 1;
        progressInSurvey = (float)this.currentSurveyStepLevel / (float)stepsInSurvey;
    }

    
    public void GoToNextQuestion()  
    {
        //first lets toggle the before button to appear again
        this.buttonBackSurvey.SetActive(true);
        //let's first save the answered question
        Toggle toggleAnsweredQuestion = surveyToggleGroup.ActiveToggles().FirstOrDefault();
        if (toggleAnsweredQuestion != null)
        {
            int toggleIndex = GetToggleIndex(toggleAnsweredQuestion);
            int answerOfQuestion = toggleIndex + 1;//the toggle goes from 0 to 6, so the answer needs to be increased by one
            surveyAnswers[pointerArraySurveyAnswers] = "" + answerOfQuestion;
            //Debug.Log("SAVED QUESTION" + (pointerArraySurveyAnswers + 1) + "TO BE " + answerOfQuestion);
        }
        //now leet's update the pointers
        pointerArraySurveyAnswers++;
        pointerArraySurveyQuestions++;
        if (pointerArraySurveyAnswers >= surveyAnswers.Length)
        {
            //it's the end of the survey. let's see if the player quit game or not, so we know  
            if (gameBoard.GetDidPlayerQuitGame() == true)
            {
                //player quit game instead of going through game over. let's ask him why
                ShowWhyQuitDialog();

            }
            else
            {
                SubmitSurvey();
            }

        }
        else
        {
            if (pointerArraySurveyAnswers == surveyAnswers.Length - 1)
            {
                buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "finish";
            }
            else
            {
                buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "next";
            }
            //let's go to the next question
            /*if (playerAgreedLongSurvey == 1)
            {
                this.surveyQuestionText.text = surveyQuestionsLong[pointerArraySurveyQuestions];
            }
            else
            {
                this.surveyQuestionText.text = surveyQuestionsShort[pointerArraySurveyQuestions];
            }*/
            this.surveyQuestionText.text = surveyQuestionsActualSurvey[pointerArraySurveyQuestions];
            IncrementSurveyProgressInOne();//we'll update the survey progress bar in one
            //and also update the answer toggle (if player has already answered
            UpdateValueToggleAnsweredQuestion();

        }

    }

    public void GoToQuestionBefore()
    {
        //first lets set the after button to be "next" instead of "finish"
        buttonNextSurvey.GetComponentInChildren<TMP_Text>().text = "next";
        if (pointerArraySurveyAnswers > 0)
        {
            //there are questios before this one
            //let's first save the answered question
            Toggle toggleAnsweredQuestion = surveyToggleGroup.ActiveToggles().FirstOrDefault();
            if (toggleAnsweredQuestion != null)
            {
                int toggleIndex = GetToggleIndex(toggleAnsweredQuestion);
                int answerOfQuestion = toggleIndex + 1;//the toggle goes from 0 to 6, so the answer needs to be increased by one
                surveyAnswers[pointerArraySurveyAnswers] = "" + answerOfQuestion;
                //Debug.Log("SAVED QUESTION" + (pointerArraySurveyAnswers + 1) + "TO BE " + answerOfQuestion);
            }
            //now leet's update the pointers
            pointerArraySurveyAnswers--;
            pointerArraySurveyQuestions--;
            if (pointerArraySurveyAnswers == 0)
            {
                //it's the start of the survey
                this.buttonBackSurvey.SetActive(false);
            }
            else
            {
                //let's go to the question before
                this.buttonBackSurvey.SetActive(true);
            }

            //now let's update the question...
            /*if (playerAgreedLongSurvey == 1)
            {
                this.surveyQuestionText.text = surveyQuestionsLong[pointerArraySurveyQuestions];
            }
            else
            {
                this.surveyQuestionText.text = surveyQuestionsShort[pointerArraySurveyQuestions];
            }*/
            this.surveyQuestionText.text = surveyQuestionsActualSurvey[pointerArraySurveyQuestions];
            DecrementSurveyProgressInOne();//we'll drecement the survey progress bar in one
            //and also update the answer
            UpdateValueToggleAnsweredQuestion();

        }


    }
    private void UpdateValueToggleAnsweredQuestion()
    {
        if(surveyAnswers[pointerArraySurveyAnswers] != null)
        {
            Debug.Log("question in survey already answered. updating toggle index");
            //the question has already been answered, so we have to toggle the answered checkbox
            int answer = int.Parse(surveyAnswers[pointerArraySurveyAnswers]);
            Debug.Log("previous survey answer=" + answer);
            int answeredToggle = answer - 1;
            Debug.Log("previous survey answer toggle=" + answer);
            SetToggleByIndex(answeredToggle);

        }
        else
        {
            Debug.Log("question in survey not answered. turning answer to default middle");
            SetToggleByIndex(3);//the default answer isthe one in middle
        }
    }

    public void GrabFromIputField(string input)
    {
        Debug.Log("grabbing from input field the answer");
        inputTextWhyQuit = input;
    }

    public void SubmitSurvey()
    {
        //Debug.Log("closing survey and submitting log");
        gameBoard.CreateSurveyLogAndShowGameOver(this.surveyAnswers, this.inputTextWhyQuit, whichSurveyGOESOrFSS2);
    }

    public void SubmitSurveyWithWhyQuitMessage()
    {
        this.inputTextWhyQuit = inputWhyQuitField.text;
        gameBoard.CreateSurveyLogAndShowGameOver(this.surveyAnswers, this.inputTextWhyQuit, whichSurveyGOESOrFSS2);

    }



    public void ShowWhyQuitDialog()
    {
        buttonBackSurvey.SetActive(false);
        buttonNextSurvey.SetActive(false);
        toggleGroupSurveyPanel.SetActive(false);
        inputWhyQuitGame.SetActive(true);
        buttonSubmitForm.SetActive(true);
        surveyQuestionText.text = "Would you please tell us why you quit the match?";
    }




}
