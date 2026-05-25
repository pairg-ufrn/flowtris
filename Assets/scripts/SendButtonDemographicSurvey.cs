using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SendButtonDemographicSurvey : MonoBehaviour
{
    [SerializeField] private Board gameBoard;
    [SerializeField] private TMP_InputField genderArea;//the text field for the "other" answer in the demographic survey
    [SerializeField] private TMP_InputField ageField;
    [SerializeField] private ToggleGroup toggleGender;//the toggleGroup with the answer to gender.
    [SerializeField] private ToggleGroup toggleEducationLevel;//the toggleGroup with the answer to education level.
    [SerializeField] private ToggleGroup toggleLikePlayingGames;//the togglegroup with the answer to like playing games
    [SerializeField] private ToggleGroup toggleKnowTetris;//the togglegroup with the answer to if player knows tetris
    [SerializeField] private ToggleGroup toggleLikeTetris;//the togglegroup with the answer to if player likes tetris
    [SerializeField] private GameObject panelUnansweredQuestionsPendingAlert;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private int GetToggleIndex(Toggle toggle, ToggleGroup toggleGroup)
    {
        // Get all toggles in the ToggleGroup
        Toggle[] allToggles = toggleGroup.GetComponentsInChildren<Toggle>();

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

    private bool IsDemographicSurveyFilled()
    {
        bool surveyIsFilled = true;
        Toggle toggleGenderAnsweredQuestion = this.toggleGender.ActiveToggles().FirstOrDefault();
        Toggle toggleEducationLevelQuestion = this.toggleEducationLevel.ActiveToggles().FirstOrDefault();
        Toggle toggleLikeGamesQuestion = this.toggleLikePlayingGames.ActiveToggles().FirstOrDefault();
        Toggle toggleKnowTetrisQuestion = this.toggleKnowTetris.ActiveToggles().FirstOrDefault();
        Toggle toggleLikeTetrisQuestion = this.toggleLikeTetris.ActiveToggles().FirstOrDefault();


        if (ageField.text.Length == 0)
        {
            surveyIsFilled = false;
        }
        else if(toggleGenderAnsweredQuestion == null)
        {
                surveyIsFilled = false;
        }
        else if (toggleEducationLevelQuestion == null)
        {
            surveyIsFilled = false;
        }
        else if (toggleLikeGamesQuestion == null)
        {
            surveyIsFilled = false;
        }
        else if (toggleKnowTetrisQuestion == null)
        {
            surveyIsFilled = false;
        }
        else if (toggleLikeTetrisQuestion == null)
        {
            surveyIsFilled = false;
        }

        return surveyIsFilled;
    }
    public void SendDemographicSurvey()
    {
        if(this.IsDemographicSurveyFilled() == true)
        {
            string demographicSurveyAnswer = "";
            string answerAge = ageField.text;
            demographicSurveyAnswer = demographicSurveyAnswer + answerAge + ";";
            Toggle toggleAnsweredQuestionGender = toggleGender.ActiveToggles().FirstOrDefault();
            int answerGender = GetToggleIndex(toggleAnsweredQuestionGender, toggleGender);
            demographicSurveyAnswer = demographicSurveyAnswer + answerGender + ";";
            demographicSurveyAnswer = demographicSurveyAnswer + genderArea.text + ";";
            Toggle toggleAnsweredQuestionEducation = toggleEducationLevel.ActiveToggles().FirstOrDefault();
            int answerEducation = GetToggleIndex(toggleAnsweredQuestionEducation, toggleEducationLevel);
            demographicSurveyAnswer = demographicSurveyAnswer + answerEducation + ";";
            Toggle toggleAnsweredQuestionLikesGames = toggleLikePlayingGames.ActiveToggles().FirstOrDefault();
            int answerLikePlayingGames = GetToggleIndex(toggleAnsweredQuestionLikesGames, toggleLikePlayingGames);
            demographicSurveyAnswer = demographicSurveyAnswer + answerLikePlayingGames + ";";
            Toggle toggleAnsweredQuestionKnowTetris = toggleKnowTetris.ActiveToggles().FirstOrDefault();
            int answerKnowTetris = GetToggleIndex(toggleAnsweredQuestionKnowTetris, toggleKnowTetris);
            demographicSurveyAnswer = demographicSurveyAnswer + answerKnowTetris + ";";
            Toggle toggleAnsweredQuestionLikeTetris = toggleLikeTetris.ActiveToggles().FirstOrDefault();
            int answerLikeTetris = GetToggleIndex(toggleAnsweredQuestionLikeTetris, toggleLikeTetris);
            demographicSurveyAnswer = demographicSurveyAnswer + answerLikeTetris + ";";

            this.gameBoard.SendDemographicSurvey(demographicSurveyAnswer);
            PlayerPrefs.SetInt("filledDemographics", 1);
        }

        else
        {
            //player still hasn't filled some question regarding demographic survey and needs to be alerted
            AudioManager sfxManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
            sfxManager.PlaySFX(sfxManager.errorSFX);
            Animator animatorForWarningPlaseFillSurvey = this.panelUnansweredQuestionsPendingAlert.GetComponent<Animator>();
            //Debug.Log("SendDemographicSurvey()// foundanimator=" + this.panelUnansweredQuestionsPendingAlert.GetComponent<Animator>());
            animatorForWarningPlaseFillSurvey.SetTrigger("surveyIsUnanswered");

        }
        

    }
}
