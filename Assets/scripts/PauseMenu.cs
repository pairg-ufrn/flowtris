using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private String nameSceneOfMainMenu;
    [SerializeField] private GameObject mainGamePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject quitPrompt;
    [SerializeField] private GameObject askFillSurveyPrompt;

    [SerializeField] private Board gameBoard;//it needs to know the game board so it can call functions to set the game to pause or unpause
    [SerializeField] private Ghost ghostPiece;//it needs to know the ghost piece so it can enable and disable according to settings
    [SerializeField] private Toggle toggleShowGhostPiece;
    [SerializeField] private Toggle toggleShowNextPiece;
    // Start is called before the first frame update

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            //Debug.Log("esc is being pressed");
            if(this.gameBoard.IsGamePaused() != true)
            {
                //Debug.Log("game is not paused and esc is being pressed");
                this.PauseGame();
            }
            
        }
        if(Input.GetKeyDown(KeyCode.Q) && this.gameBoard.IsGamePaused() != true && this.gameBoard.GetDifficultyLevel() == 0)
        {
            ShowQuitPrompt();
        }
        else if(Input.GetKeyDown(KeyCode.Q) && this.gameBoard.IsGamePaused() != true && this.gameBoard.GetDifficultyLevel() == 3)
        {
            //player was practicing (difficulty level 3) and typed Q to quit practice and start hard mode.
            this.gameBoard.ShowHardModeInstructionsPanel();
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        this.gameBoard.UnpauseGame();
        pausePanel.SetActive(false);
        mainGamePanel.SetActive(true);
    }

    public void PauseGame()
    {
        Time.timeScale = 0;
        AudioListener.pause = true;
        this.gameBoard.PauseGame();
        mainGamePanel.SetActive(false);
        pausePanel.SetActive(true);
        GameObject inGameSettingsButton = GameObject.FindGameObjectWithTag("ButtonInGameSettings");
        if(gameBoard.GetDifficultyLevel() != 1 && inGameSettingsButton != null)
        {
            GameObject.FindGameObjectWithTag("ButtonInGameSettings").SetActive(false);
        }
    }

    public void ReturnToMainMenu()
    {
        if(gameBoard.GetDifficultyLevel() != 3)//the player is not on practice mode
        {
            gameBoard.GeneratePlayerMatchLogData();
        }
        Time.timeScale = 1;
        AudioListener.pause = false;
        SceneManager.LoadScene(nameSceneOfMainMenu);
    }

    public void ReturnToMainMenuAfterAskPracticePrompt()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        SceneManager.LoadScene(nameSceneOfMainMenu);
    }

    public void GoForwardWithoutFillSurvey()
    {
        if(gameBoard.GetDidPlayerQuitGame() == false)
        {
            Time.timeScale = 1;
            AudioListener.pause = false;
            this.askFillSurveyPrompt.SetActive(false);
            gameBoard.ShowGameOver();

        }
        else
        {
            ReturnToMainMenu();
        }
    }

    public void AskFillSurvey()
    {
        if(gameBoard.GetDifficultyLevel()!=3)
        {
            gameBoard.SetDidPlayerQuitGame(true);
            quitPrompt.SetActive(false);
            gameBoard.ShowPromptAskToFillSurvey();
        }
        else
        {
            //player is in practice mode so he doesn't get to fill a survey
            Time.timeScale = 1;
            AudioListener.pause = false;
            SceneManager.LoadScene(nameSceneOfMainMenu);
        }
        
    }

    public void GoToOptions()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
        
    }

    public void GoBackToPause()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void ChangedShowGhostPiecePrefs()
    {
        ghostPiece.EnableDisableGhostPiece(toggleShowGhostPiece.isOn);
    }

     public void ChangedShowNextPiecePrefs()
    {
       gameBoard.TurnOnOffNextPiecePanel(toggleShowNextPiece.isOn);
    }

    public void ShowQuitPrompt()
    {
        Time.timeScale = 0;
        AudioListener.pause = true;
        this.gameBoard.PauseGame();
        mainGamePanel.SetActive(false);
        pausePanel.SetActive(false);
        quitPrompt.SetActive(true);
    }

    public void ResumeGameNoQuit()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        this.gameBoard.UnpauseGame();
        quitPrompt.SetActive(false);
        mainGamePanel.SetActive(true);
    }

    


}
