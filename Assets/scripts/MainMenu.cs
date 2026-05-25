using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;
using Lean.Localization;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private String nameSceneOfPlayGame;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject warningEraseScorePanel;
    [SerializeField] private MainMenuAudioManager audioManager;
    [SerializeField] private LeanLocalization localizationManager;

    private List<String> levelsOfDifficulty = new List<string> {"MODE 0", "MODE 1", "MODE 2"};
    private List<String> levelsOfDifficultyPortuguese = new List<string> { "MODO 0", "MODO 1", "MODO 2" };
    private int selectedDifficultyLevel;// 0 is easy, 1 is balanced, 2 is hard
    public TMP_Text DifficultyLabel;

    private void Start()//start is called before the first frame update
    {
        if(!PlayerPrefs.HasKey("difficultyLevel"))
        {
            Debug.Log("player prefs not found. setting to default");
            PlayerPrefs.SetInt("difficultyLevel", 1);// 0 is easy, 1 is balanced, 2 is hard
            this.selectedDifficultyLevel = 1;
        }
        else{
            this.selectedDifficultyLevel = PlayerPrefs.GetInt("difficultyLevel");
        }

        SystemLanguage currentSystemLanguage = Application.systemLanguage;
        String setLanguage = PlayerPrefs.GetString("language");

        // Compara com o enum, que é mais seguro do que usar uma string "Portuguese"
        if (currentSystemLanguage == SystemLanguage.Portuguese && setLanguage == null)
        {
            Debug.Log("Idioma do sistema detectado: Português. Aplicando tradução.");
            SetLanguageToPortuguese();
            localizationManager.CurrentLanguage = "Portuguese";
        }
        else if(setLanguage == null)
        {
            Debug.Log("Idioma do sistema não é Português (" + currentSystemLanguage.ToString() + "). Usando Inglês como padrão.");
            SetLanguageToEnglish();
            localizationManager.CurrentLanguage = "English";

        }
    }

    public void Play()
    {
        SceneManager.LoadScene(nameSceneOfPlayGame);
    }


    public void OpenOptions()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        PlayerPrefs.Save();//save the current difficulty level
        optionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void closeGame()
    {
        Debug.Log("quitting game...");
        Application.Quit();
    }

    public void DifficultyLeft()
    {
        //Debug.Log("SELECTED DIFFICULTY LEVEL:" + this.selectedDifficultyLevel); 
        this.selectedDifficultyLevel = this.selectedDifficultyLevel - 1;
        //Debug.Log("SELECTED DIFFICULTY LEVEL changed to:" + this.selectedDifficultyLevel); 
        if(this.selectedDifficultyLevel < 0)
        {
            selectedDifficultyLevel = 0;
        }
        UpdateDifficultyLabel();
    }

    public void difficultyRight()
    {
         this.selectedDifficultyLevel = this.selectedDifficultyLevel + 1;
        if(this.selectedDifficultyLevel > this.levelsOfDifficulty.Count - 1)
        {
            selectedDifficultyLevel = this.levelsOfDifficulty.Count - 1;
        }
        UpdateDifficultyLabel();
    }

    public void UpdateDifficultyLabel()
    {
        if(localizationManager.CurrentLanguage == "English")
        {
            this.DifficultyLabel.text = this.levelsOfDifficulty.ElementAt(selectedDifficultyLevel);
        }
        else
        {
            this.DifficultyLabel.text = this.levelsOfDifficultyPortuguese.ElementAt(selectedDifficultyLevel);
        }
        
        //Debug.Log("dfficulty text=" + this.DifficultyLabel.text);
        PlayerPrefs.SetInt("difficultyLevel", this.selectedDifficultyLevel);
    }

    public void ShowEraseHighScorePrompt()
    {
        this.optionsPanel.SetActive(false);
        this.warningEraseScorePanel.SetActive(true);
    }

    public void EraseGameData()
    {
        PlayerPrefs.SetInt("highscore", 0);
        PlayerPrefs.SetInt("doNotWantToBeAskedAboutPractice", 0);
        PlayerPrefs.SetInt("filledTCLE", 0);// 0 is not answered, 1 is answered
        PlayerPrefs.SetInt("filledDemographics", 0);// 0 is not answered, 1 is answered
        PlayerPrefs.SetInt("filledDispositionalSurvey", 0);
        audioManager.PlaySFX(audioManager.fileDeletedSFX);
        this.warningEraseScorePanel.SetActive(false);
        this.optionsPanel.SetActive(true);
    }

    public void GoBackToOptionsNotErasingHighScore()
    {
        this.warningEraseScorePanel.SetActive(false);
        this.optionsPanel.SetActive(true);
    }

    public void SetLanguageToPortuguese()
    {
        Lean.Localization.LeanLocalization.SetCurrentLanguageAll("Portuguese");
        Lean.Localization.LeanLocalization.UpdateTranslations();
        UpdateDifficultyLabel();
        PlayerPrefs.SetString("language", "Portuguese");
    }

    public void SetLanguageToEnglish()
    {
        Lean.Localization.LeanLocalization.SetCurrentLanguageAll("English");
        Lean.Localization.LeanLocalization.UpdateTranslations();
        UpdateDifficultyLabel();
        PlayerPrefs.SetString("language", "English");
    }


}
