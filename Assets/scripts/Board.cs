using System.Runtime.Serialization.Json;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using TMPro;
using System;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using System.IO;
using Lean.Localization;
using UnityEngine.UI;
public class Board : MonoBehaviour
{
    public Tilemap tilemap {get; private set;}
    public Piece activePiece{get; private set;}
    public TetrominoData [] tetrominoes;
    public TetrominoData junkTetrominoForAnxietyMode;//the junnk tetromino used for filling up the grids at bottom during hard mode. its color is gray
    public Vector3Int spawnPosition;
    public Vector2Int boardSize = new Vector2Int (10, 20);
    private List<int> tetrominosAlreadyAppeared;//an array to avoid too piece piece repetition, like the original tetris
    private bool pausedGame;

    private int spawnedPiecesInGame;//the spawned pieces during a game. this will be used in chaecking and adjusting difficulty level.
    private int rowsClearedInGame;//the rows cleared during a game. this will be used in chaecking and adjusting difficulty level.

    private int difficultyLevel = 1;// 0 is easy, 1 is balanced, 2 is hard, 3 is practice
    private float stepDelayOfPieces;//the delay of pieces in ciurrent game. this varable represents the speed of game, and will change according to difficulty
    private int numberOfSpeedUps;//this will be important to our scoring. 

    private int indexCurrentPiece = -1;//the index (used in the tetrominoes [] array) for the current piece that appears on board
    private int indexNextPiece = -1;//the index (used in the tetrominoes [] array ) for the next piece that will appear on board after spawned piece.
    private bool panelNextPieceisOn;//a boolean to check if the panel of next piece is active or not

    private int indexHeldPiece = -1;//the index for a held piece, held with spacebar

    private AudioManager audioManager; //the one responsible for sfx and music.

    [SerializeField] private GameObject mainGamePanel;//the panel window of the main game
    [SerializeField] private GameObject helpPanel;//the panel window explaining game controls, which appears at the start of a game
    [SerializeField] private GameObject surveyPanel;//the panel window showing the survey panel. change to SurveyPromptTrue (oldversion) or SurveyPanelBig (new version)
    [SerializeField] private GameObject askToFillSurveyPanel;//the panel window asking the player to answer a survey
    [SerializeField] private GameObject longOrShortSurveyPrompt;//the panel window asking if user wants to answer the long or short version of survey
    [SerializeField] private GameObject surveyInstructionsPanel;//the panel window showing the survey instructions.
    [SerializeField] private GameObject gameOverPanel;//the panel window of the game over screen
    [SerializeField] private GameObject leaderboardsPanel;//the panel showing leaderboards
    [SerializeField] private GameObject nextPiecePanel;
    [SerializeField] private GameObject askPraticePromptPanel;//the panel that will ask ifthe player wants to pratice before playing hard mode.
    [SerializeField] private GameObject startHardModeInstructionsPanel;//this panel will appear after the player quits practice mode.
    [SerializeField] private GameObject askFillSurveyDispositionalPanel;//this panel will show et the 20th time the user plays a match
    [SerializeField] private GameObject askToFillLongShortDispositionalSurveyPanel;//the panel window asking the player to answer the dispositional survey, long or short version
    [SerializeField] private GameObject tclePanel; //the panel for showing the terms agreement prompt
    [SerializeField] private GameObject demographicSurveyPanel;//the panel with the demographic survey.
    [SerializeField] private GameObject askFillDemographicsPanel;//the panel asking to fill the demographics survey.
    [SerializeField] private GameObject timerEasyMode;//the game timer for easy Mode and sometimes flow mode for showing upp game time
    [SerializeField] private GameObject realTimeClockForEasyMode;
    [SerializeField] private GameObject controlsHintPanel;//the panel with the hint for controls, to stay on the screen

    private int score;//the score of the game 
    private int numberOfDigitsInScore = 10;//the number of digits in our score
    private int highScore;//the high score of the game
    [SerializeField] private TMP_Text bonusScoreText;//the text that displays +100, +200 whenever the player gains points in score
    [SerializeField] private TMP_Text bonusMissionScoreText;//the text that displays +100, +200 whenever the player completes a mission
    [SerializeField] private TMP_Text scoreText;//the text that displays the score 

    private GameObject [] gameObjectsSlowdownSpeedUp;//the objescts responsible for the speed up and slow down feedback
    private TMP_Text textSpeedValue;// this label says "SPEED = " + the current speed in game
    [SerializeField] TimerSpeedUpHardMode timerSpeedUpHardMode;//the timer responsible for speeding up game in hard mode
    private float [] possibleSpeedsInHardMode = new float [] {0.3f, 0.25f, 0.20f, 0.17f, 0.14f, 0.11f, 0.09f, 0.07f, 0.05f, 0.03f, 0.01f};
    private float[] possibleSpeedsInFlowMode = new float[] { 1.5f, 1.3f, 1.1f, 0.9f, 0.7f, 0.5f, 0.3f, 0.15f};
    private float[] possibleSpeedsFastestVelocityFlowMode = new float[] { 0.15f, 0.14f, 0.13f, 0.12f, 0.11f, 0.10f, 0.09f, 0.08f, 0.07f, 0.06f, 0.05f, 0.04f, 0.03f, 0.02f, 0.01f};
    private int indexSpeedHardMode; 
    private int indexSpeedFlowMode;
    private int indexSpeedsFastestVelocityFlowMode;
    [SerializeField] SpeedProgressBar speedHudBar;// the barthat illustrates player speed
    [SerializeField] GameObject plusIconFastestSpeed;//the plus icon that indicates when the game reaches a faster speed

    [SerializeField] private MissionProgressBar missionManager;//the manager responsible for the missions and upgrading the mission progress bar
    private GameObject missionPanel;
    
    private bool playerIsAboutToLose;//a boolean that tells if the player is about to lose or not
    private bool playerIsInGameOver;
    private bool didPlayerQuitGame;

    [SerializeField] private GameTimer gameTimer;//an object that count and displays current game time

    //these datas are the ones that will be stored in a player log and sent through e-mail
    private int missionsAccomplishedInWholeGame;
    private int speedUpsInWholeGame;
    private int slowDownsInWholeGame;
    private int linesClearedInWholeGame;

    String playerSurveyLogCsvFilePath;//this is the name of log file for survey data, that will be sent in e-mail
    [SerializeField] private TimerSurvey surveyTimer;//this is a timer that will count time spent filling the survey

    [SerializeField] private bool showDebugFeaturesOnScreen;

    [SerializeField] private GameObject leaderboardsButton;//the button that holds the option to see leaderboards
    [SerializeField] private GameObject practiceHud;//this is the HUD that contains elements of practice mode
    [SerializeField] private GameObject highScoresHud;//this is the HUD that contains elements of high score
    [SerializeField] private GameObject speedHud;//this is the HUD with speed feedback. it isn't  shown in practice mode

    private bool willPlayerAnswerStateSurvey;//this is  boolean that will be true when the player will be asked about flow state and false if the player will be asked about dispositional flow
    [SerializeField] LabelBigSurveyProgressReport surveyManager;//this is the manager of the surveys in the game. we need  areference to it so we can get the instructions of each survey.
    [SerializeField] LeanLocalization localizationManager;//this is the manager that will tell us if the survey is in english or portuguese
    private string languageOfGame;
    private String playerName;//the player name that will be used for survey data

    [SerializeField] private String nameSceneOfMainMenu;

    [SerializeField] private Toggle toggleDoNotShowAskPracticeWindow;//the toggle for the panel that asks if the player wants to practice in hard mode or not. 

    bool canPlayerReturnToMainMenu;//this is so the player cannot quit game if the messages haven't been sent;

    private bool hasPlayerStartedGame;//importante for starting gameTimer

    private int numberTimesCheckPieceWasCheckedForMaximumSpeedUp;

    private int numberTimesHoldPieceWasUsedConsecutively;

    [SerializeField] GameObject quitGameLabel;

    private GameObject panelHoldPiece;

    /*private void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            this.SpeedUpGame();//rotate left, shift down an index
        }
        else if(Input.GetKeyDown(KeyCode.P))
        {
            this.SlowDownGame();
        }
    }*/

    public bool HasPlayerStartedGame()
    {
        return this.hasPlayerStartedGame;
    }

    public int GetDifficultyLevel()
    {
        return this.difficultyLevel;
    }

    public int getPossibleSpeedsNumberInHardMode()
    {
        return possibleSpeedsInHardMode.Length;
    }

    public void SetDidPlayerQuitGame(bool playerQuitGame)
    {
        this.didPlayerQuitGame = playerQuitGame;
        this.playerIsInGameOver = true;
    }

    public bool GetDidPlayerQuitGame()
    {
        return this.didPlayerQuitGame;
    }

    public bool IsPlayerInGameOver()
    {
        return this.playerIsInGameOver;
    }

    public bool IsPlayerBeingAskedAboutStateSurvey()
    {
        return this.willPlayerAnswerStateSurvey;
    }

    public void UnpauseGame()
    {
        this.pausedGame = false;
    }

    public void PauseGame()
    {
        this.pausedGame = true;
    }

    private void SetGameSettingsBasedOnDifficulty()
    {
        panelHoldPiece = GameObject.FindGameObjectWithTag("PanelHoldPiece");
        this.missionPanel = GameObject.FindGameObjectWithTag("PanelMissionMode");
        if (!PlayerPrefs.HasKey("difficultyLevel"))
        {
            PlayerPrefs.SetInt("difficultyLevel", 1);// 0 is easy, 1 is balanced, 2 is hard, 3 is practice
        }
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        this.difficultyLevel = difficultySelected;
        //first,let's set speed of blocks
        if(difficultySelected == 0)
        {
            this.stepDelayOfPieces = 1.5f;
            panelHoldPiece.SetActive(false);//the easy mode doesn't have the hold piece option
            //GameObject.FindGameObjectWithTag("HelpHoldPiece").SetActive(false);
            GameObject.FindGameObjectWithTag("HelpHardDrop").SetActive(false);
            GameObject.FindGameObjectWithTag("PanelNextPiece").SetActive(false);//added so boredom mode becomes more boring
            Ghost ghostPiece = GameObject.FindGameObjectWithTag("GhostPiece").GetComponent<Ghost>();
            ghostPiece.EnableDisableGhostPiece(true);//ghost piece is enabled during easy mode
            

            GameObject.FindGameObjectWithTag("DebugTimer").SetActive(false);
            this.panelNextPieceisOn = false;
            Animator animatorForWarningPlaseFillSurvey = this.timerEasyMode.GetComponent<Animator>();
            animatorForWarningPlaseFillSurvey.SetTrigger("makeTimeAlwaysAppear");
            this.realTimeClockForEasyMode.SetActive(true);
        }
        else if(difficultySelected == 1)
        {
            this.indexSpeedFlowMode = 4;
            this.indexSpeedsFastestVelocityFlowMode = 0;
            this.stepDelayOfPieces = possibleSpeedsInFlowMode[indexSpeedFlowMode];
            this.panelNextPieceisOn = true;
            if(showDebugFeaturesOnScreen == true)
            {
                GameObject.FindGameObjectWithTag("DebugTimer").SetActive(true);
            }
            else
            {
                GameObject.FindGameObjectWithTag("DebugTimer").SetActive(false);
            }
            this.realTimeClockForEasyMode.SetActive(false);
        }
        else //difficulty is hard
        {
            this.indexSpeedHardMode = 0;
            this.stepDelayOfPieces = possibleSpeedsInHardMode[indexSpeedHardMode];
            GameObject.FindGameObjectWithTag("PanelMissionMode").SetActive(false);
            panelHoldPiece.SetActive(false);
            GameObject.FindGameObjectWithTag("PanelNextPiece").SetActive(false);
            if (showDebugFeaturesOnScreen == true)
            {
                GameObject.FindGameObjectWithTag("DebugTimer").SetActive(true);
            }
            else
            {
                GameObject.FindGameObjectWithTag("DebugTimer").SetActive(false);
            }
            //GameObject.FindGameObjectWithTag("HelpHoldPiece").SetActive(false);
            Ghost ghostPiece = GameObject.FindGameObjectWithTag("GhostPiece").GetComponent<Ghost>();
            Debug.Log("ghost piece is" + ghostPiece);
            ghostPiece.EnableDisableGhostPiece(false);//ghost piece is disabled during hard mode
            this.panelNextPieceisOn = false;
            this.realTimeClockForEasyMode.SetActive(false);
        }

        //the mission mode panel only appears when the game starts, and on flow mode
        
        missionPanel.SetActive(false);
        //let's hide everything from the game before the game starts
        this.nextPiecePanel.SetActive(false);
        this.panelHoldPiece.SetActive(false);
        this.controlsHintPanel.SetActive(false);

        //let's now update the help controls HUD based on current difficulty level
        if (difficultyLevel != 1)
        {
            GameObject[] objectsHoldPiece = GameObject.FindGameObjectsWithTag("HelpHoldPiece");
            for (int i = 0; i < objectsHoldPiece.Length; i++)
            {
                objectsHoldPiece[i].SetActive(false);
            }
        }
        if (difficultyLevel == 0)
        {
            Debug.Log("difficulty is easy mode and shouldn't have hard drop");
            GameObject[] objectsHardDrop = GameObject.FindGameObjectsWithTag("HelpHardDrop");
            for (int i = 0; i < objectsHardDrop.Length; i++)
            {
                objectsHardDrop[i].SetActive(false);
            }
        }
            GameObject[] objectsQuitGame = GameObject.FindGameObjectsWithTag("HelpQuitGame");
            for (int i = 0; i < objectsQuitGame.Length; i++)
            {
                objectsQuitGame[i].SetActive(false);
            }
        

        this.difficultyLevel = 3;//entering practice mode before any mode
        GameObject.FindGameObjectWithTag("TimerEasyMode").SetActive(false);
    }

    private void MessUpLinesForHardMode()
    {
        //Debug.Log("start messing up lines for hard mode");
        RectInt bounds = this.Bounds;
        int numberOfRowsToMessUp = 8;//the hard mode starts messing up 6 rows at the bottom
        int rowToMessUp = bounds.yMin;
        for(int i = 1; i <=numberOfRowsToMessUp; i++)//we start messing the bottom row 
        {
            //Debug.Log("there's a new line to mess up");
            this.MessUpALineForHardMode(rowToMessUp);
            rowToMessUp++;
        }
    }

    private void MessUpALineForHardMode(int row)
    {
        //Debug.Log("messing up row:" + row);
        RectInt bounds = this.Bounds;
        int randomTilePositionToNotSet = UnityEngine.Random.Range(bounds.xMin, bounds.xMax - 1);//there's a single tile position that we won't draw a tile, and the position is random between possible values
        for(int col = bounds.xMin; col < bounds.xMax; col++)//going through the whole row, from left to right
        {
            if(col != randomTilePositionToNotSet)
            {
                //we are going through a tile position that we can draw a tile. let's draw it!
                Vector3Int tileposition = new Vector3Int(col, row, 0);
                TetrominoData singleTile = tetrominoes[2];//got the T tetromino, which is purple
                singleTile.cells = new Vector2Int[] {new Vector2Int(1, 1)};//reduce its size to 1
                singleTile.tile = junkTetrominoForAnxietyMode.tile;
                this.tilemap.SetTile(tileposition, singleTile.tile);
            }  
        }
    }

    public float GetCurrentSpeedOfGame()
    {
        return this.stepDelayOfPieces;
    }

     private bool CheckIfGameSpeedsUp()
    {
        if(this.difficultyLevel == 1  && this.spawnedPiecesInGame > 20 && this.rowsClearedInGame >= 5)
        {
            //game only speeds up if difficulty is balanced(flow)
            //game only speeds up if, with 20 pieces, player managed to clear 5 rows at least
            return true;
        }
        else{
            return false;
        }

    }

    private int HowManySpeedUpsToDoInGame()
    {
        if(CheckIfGameSpeedsUp() == false)
        {
            return 0;
        }
        else
        {
            if(this.difficultyLevel == 1  && this.spawnedPiecesInGame > 20 && this.rowsClearedInGame >= 7)
            {
                //if the player cleared 7 rows with only 20 pieces, he's too advanced, we need to speed up double time!
                return 2;
            }
            else if (this.difficultyLevel == 1  && this.spawnedPiecesInGame > 20 && this.rowsClearedInGame >= 5){
                return 1;
            }
            else{
                return 0;
            }
        }
    }


    public void SpeedUpGame()
    {
        if(this.difficultyLevel == 1)
        {
            if(this.indexSpeedFlowMode < (this.possibleSpeedsInFlowMode.Length - 1))//the game can speed up
            {
                //the game is not set in max speed, so it can speed up
                //Debug.Log("game is speed up...");
                indexSpeedFlowMode = indexSpeedFlowMode + 1;
                float newStepDelay = possibleSpeedsInFlowMode[indexSpeedFlowMode];
                if(indexSpeedFlowMode == possibleSpeedsInFlowMode.Length - 1)//player managed to reach the fastest velocity, which is an adapting speed
                {
                    Debug.Log("Board/SpeedUpGame()//player reached the fastest speed, which is..." + possibleSpeedsFastestVelocityFlowMode[indexSpeedsFastestVelocityFlowMode]);
                    newStepDelay = possibleSpeedsFastestVelocityFlowMode[indexSpeedsFastestVelocityFlowMode];
                }
                //Debug.Log("old stepdelay is" + this.stepDelayOfPieces);
                //Debug.Log("calculum of newstepdelay is" + newStepDelay);
                this.numberOfSpeedUps++;
                speedHudBar.IncrementSpeed(1);//increments speed hud in 1
                this.speedUpsInWholeGame++;
                //let's start blinking the feedback of speedup or slowDown
                UpdateAndShowSpeedUpSlowDownFeedback(true);
                this.stepDelayOfPieces = newStepDelay;

                this.numberTimesCheckPieceWasCheckedForMaximumSpeedUp = 0;
            }
            else
            {
                //game cannot speed up and the user is in max speed
                this.numberTimesCheckPieceWasCheckedForMaximumSpeedUp = this.numberTimesCheckPieceWasCheckedForMaximumSpeedUp + 1;
                if(numberTimesCheckPieceWasCheckedForMaximumSpeedUp >= 3)
                {
                    
                    if (this.indexSpeedsFastestVelocityFlowMode < possibleSpeedsFastestVelocityFlowMode.Length - 1)//the game can go faster
                    {
                        this.indexSpeedsFastestVelocityFlowMode = indexSpeedsFastestVelocityFlowMode + 1;
                        this.audioManager.PlaySFX(audioManager.fasterFastestSpeedSFX);
                        Animator animatorForWarningPlaseFillSurvey = this.plusIconFastestSpeed.GetComponent<Animator>();
                        animatorForWarningPlaseFillSurvey.SetTrigger("blinkPlusFastSpeed");
                        float newStepDelay = possibleSpeedsFastestVelocityFlowMode[indexSpeedsFastestVelocityFlowMode];
                        this.stepDelayOfPieces = newStepDelay;
                    }
                    numberTimesCheckPieceWasCheckedForMaximumSpeedUp = 0;
                }
            }
            //Debug.Log("new stepDelay is:" + this.stepDelayOfPieces);
            //now we need to reset the rows and spawned pieces during a match so we can start counting them again
            this.spawnedPiecesInGame = 0;
            this.rowsClearedInGame = 0; 
        }
        else if(this.difficultyLevel == 2)
        {
            if(indexSpeedHardMode + 1 < possibleSpeedsInHardMode.Length)//speed can go up
            {
                indexSpeedHardMode++;
                speedHudBar.IncrementSpeed(1);//increments speed hud in 1
                this.stepDelayOfPieces = possibleSpeedsInHardMode[indexSpeedHardMode];
                this.speedUpsInWholeGame++;
                //let's start blinking the feedback of speedup or slowDown
                UpdateAndShowSpeedUpSlowDownFeedback(true);
            }
        }

        //finally, for either mode, we have to update the label for speed up or slow down
        if(textSpeedValue != null && showDebugFeaturesOnScreen == true)
        {
                    this.textSpeedValue.text = "SPEED = " + this.stepDelayOfPieces;
        }
       
    }

    private void UpdateAndShowSpeedUpSlowDownFeedback(bool isSpeedingUp)
    {
        string gameLanguage = localizationManager.CurrentLanguage;
        //Debug.Log("updating and showing the speed up slow down feedback...");
        String newTextOfText;
        if(isSpeedingUp == true)
        {
            if (gameLanguage == "Portuguese")
            {
                newTextOfText = "acelerando";
            }
            else
            {
                newTextOfText = "speeding up";
            }
        }
        else{
            if(gameLanguage == "Portuguese")
            {
                newTextOfText = "desacelerando";
            }
            else
            {
                newTextOfText = "slowing down";
            }
        }
        foreach(GameObject objSpeedFeedback in this.gameObjectsSlowdownSpeedUp)//going through our list of game objects for speed feedback 
        {
            
            TMP_Text textOfObject = objSpeedFeedback.GetComponent<TMP_Text>();
           
            if(textOfObject != null)
            {
                //this is indeed a game object with a Text.
                //Debug.Log("changed color of speed slow feedback to:" + newColorOfText);
                textOfObject.text = newTextOfText;
            }
            //lets play a SFX to mark that the speed is going up or down
            if(isSpeedingUp == true)
            {
                audioManager.PlaySFX(audioManager.speedUpClip);
            }
            else{
                audioManager.PlaySFX(audioManager.slowDownClip);
            }
            //now let's blink those feedback objects
            StartCoroutine(AnimateSpeedUpSlowdownFeedback(objSpeedFeedback));
        }


    }

    private IEnumerator AnimateSpeedUpSlowdownFeedback(GameObject feedbackObject)
    {
        int numBlinks = 0;
        while(numBlinks < 4)
        {
            feedbackObject.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            feedbackObject.SetActive(false);
            yield return new WaitForSeconds(0.5f);
            numBlinks++;
        }
        
    }

    private bool CheckIfGameSlowsDown()
    {
        if(this.difficultyLevel == 1 && spawnedPiecesInGame > 20 && rowsClearedInGame <= 3)
        {
            //game only slows down on balanced difficulty, and when game spawns 20 pieces and play still did not clear
            return true;
        }
        else{
            return false;
        }
    }

     private void SlowDownGame()// ONLY HAPPENS IN FLOW MODE
    {
        if(this.indexSpeedFlowMode > 0)//it can reduce its speed
        {
            this.indexSpeedFlowMode = indexSpeedFlowMode - 1;
            //is not set in max slow speed, so it can slow down
            //Debug.Log("old stepdelay is" + this.stepDelayOfPieces);
            float newStepDelay = this.possibleSpeedsInFlowMode[indexSpeedFlowMode];
            //Debug.Log("calculum of newstepdelay is" + newStepDelay);
            this.numberOfSpeedUps--;
            speedHudBar.DecrementSpeed(1);//the hud will decrement speed in 1
            this.slowDownsInWholeGame++;
            if(numberOfSpeedUps < 0)
            {
                numberOfSpeedUps = 0;
            }
            //let's start blinking the feedback of speedup or slowDown
            UpdateAndShowSpeedUpSlowDownFeedback(false);

            this.stepDelayOfPieces = newStepDelay;
            //Debug.Log("new stepDelay is:" + this.stepDelayOfPieces);
            if(textSpeedValue != null && showDebugFeaturesOnScreen == true)
            {
                this.textSpeedValue.text = "SPEED = " + this.stepDelayOfPieces;
            }
        }
        
        //now we need to reset the rows and spawned pieces during a match so we can start counting them again
        this.spawnedPiecesInGame = 0;
        this.rowsClearedInGame = 0; 

    }

    public RectInt Bounds
    {
        get{
            Vector2Int position = new Vector2Int(-this.boardSize.x / 2, -this.boardSize.y / 2);//this is the position of the left corner of our board, it's minus half of the center position of our board
            return new RectInt(position, this.boardSize);
        }

    }

    private void Awake ()//aTIVA ASSIM QUE O COMPONENTE É INICIALIZADO
    {
        this.hasPlayerStartedGame = false;
        //for debug game in 0
        /*PlayerPrefs.SetInt("filledTCLE", 0);// 0 is not answered, 1 is answered
        PlayerPrefs.SetInt("filledDemographics", 0);// 0 is not answered, 1 is answered
        PlayerPrefs.SetInt("filledDispositionalSurvey", 0);*/

        this.languageOfGame = this.localizationManager.CurrentLanguage;
        SetGameSettingsBasedOnDifficulty();//we're setting the speed of fallinng pieces based on difficulty
        this.tilemap = GetComponentInChildren<Tilemap>();
        this.activePiece = GetComponentInChildren<Piece>();
        this.audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        this.gameObjectsSlowdownSpeedUp = GameObject.FindGameObjectsWithTag("speedfeedback");//the objects resposible for the speed feedback during game
        GameObject speedValueTextObject = GameObject.FindGameObjectWithTag("SpeedValue");
        if(speedValueTextObject != null && showDebugFeaturesOnScreen == true)
        {
            this.textSpeedValue = speedValueTextObject.GetComponent<TMP_Text>();
            this.textSpeedValue.text = "SPEED = " + this.stepDelayOfPieces;
            
        }
        if(speedValueTextObject != null && showDebugFeaturesOnScreen == false)
        {
            speedValueTextObject.SetActive(false);
        }
        //at the start of the game, these feedback objects must be hidden! let's hide them.
        foreach(GameObject gameObjectSpeedFeedback in gameObjectsSlowdownSpeedUp)
        {
            gameObjectSpeedFeedback.SetActive(false);
        }
        for(int i = 0; i < this.tetrominoes.Length; i++)
        {
            this.tetrominoes[i].Initialize();
        }
        tetrominosAlreadyAppeared = new List<int>();
        indexCurrentPiece = -1;
        indexNextPiece = -1;
        indexHeldPiece = -1;
        pausedGame = true;
        spawnedPiecesInGame = 0;
        rowsClearedInGame = 0;
        this.playerIsAboutToLose = false;
        this.playerIsInGameOver = false;
        this.didPlayerQuitGame = false;

        //let's set also the variables that are part of the player log.
        missionsAccomplishedInWholeGame = 0;
        speedUpsInWholeGame = 0;
        slowDownsInWholeGame = 0;
        linesClearedInWholeGame = 0;

        //finally, let's get the user name to be used as key in survey log data
        if (Steamworks.SteamClient.IsValid == false)
        {
            //we tried initializing and reinitializing steamworks and still didn't work. Steam is not opened or something like that
            long randomNumber = (long)UnityEngine.Random.Range(1000000000f, 10000000000f); // Use float to get long, because long range is not available in random range.
            this.playerName = "AnonNo" + randomNumber.ToString();
        }
        else
        {
            this.playerName = Steamworks.SteamClient.Name;
        }
    }
    private void Start()
    {
        this.hasPlayerStartedGame = false;
        speedHud.SetActive(true);
        highScoresHud.SetActive(true);
        //let's first update score and high score text right at thes tart of the game
        this.score = 0;
        this.playerSurveyLogCsvFilePath = "";
        this.UpdateScoreText(0, false);
        //let's also update the high score text
        if(!PlayerPrefs.HasKey("highscore"))
        {
            //Debug.Log("start game. no high score saved. setting to 500000");
            
            PlayerPrefs.SetInt("highscore", 1000);
        }
        this.highScore = PlayerPrefs.GetInt("highscore");
        this.UpdateHighScoreText();
        

        //every start it's a new game played, even if the player didn't finish the match.
        if (!PlayerPrefs.HasKey("gamesPlayed"))
        {
            PlayerPrefs.SetInt("gamesPlayed", 1);//game played is how many games did he play
        }
        else
        {
            int gamesPreviouslyPlayed = PlayerPrefs.GetInt("gamesPlayed");
            gamesPreviouslyPlayed++;
            PlayerPrefs.SetInt("gamesPlayed", gamesPreviouslyPlayed);
            //Debug.Log("Board.start()//this match will be #" + PlayerPrefs.GetInt("gamesPlayed"));
        }



        //but first, right on top of it all, the answer will will a demographic survey, if he didn't answer yet. 
        this.ShowTCLE();
    }

    private void ShowTCLE()
    {
        
        if (!PlayerPrefs.HasKey("filledTCLE"))
        {
            PlayerPrefs.SetInt("filledTCLE", 0);// 0 is not answered, 1 is answered
        }
        int filledTCLE = PlayerPrefs.GetInt("filledTCLE");
        if(filledTCLE == 0)
        {
            this.audioManager.ChangeCurrentBGMToTCLEMusic();
            //player didn't answer TCLE and will have to in order to play game
            this.tclePanel.SetActive(true);
            //player is reading tcle and we'll have to count seconds reading tcle
            this.surveyTimer.ResetTimer();
            this.surveyTimer.StartTimer();
        }
        else
        {
            HideTCLEAndAskFillDemographicSurveyPanel();
        }
        
    }

    public void AgreeTCLE()
    {
        PlayerPrefs.SetInt("filledTCLE", 1);
        //let's send the log file with the player reading time of tcle
        String minutesSpentReadingTcle = this.surveyTimer.GetMinutesSecondsSpentInSurvey();
        this.surveyTimer.StopTimer();
        this.surveyTimer.ResetTimer();
        int gamesPlayed = PlayerPrefs.GetInt("gamesPlayed");
        if (Steamworks.SteamClient.IsValid == false)
        {
            SteamworksManager.Instance.ReInitializeSteamworks();
        }
        String playerSurveyLogCsvFileName = "player_data" + this.playerName + "_TCLEReadingTime.csv";
        String playerTCLESurveyLogFilePath = Path.Combine(Application.persistentDataPath, playerSurveyLogCsvFileName);
        String playerLogText = this.playerName + ";" + minutesSpentReadingTcle;
        try
        {
            File.WriteAllText(playerTCLESurveyLogFilePath, playerLogText);
            Debug.Log("CSV file written to: " + playerTCLESurveyLogFilePath);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error writing CSV file: {ex.Message}");
        }
        string[] filepathsOfFilesToSend = new string[1];
        filepathsOfFilesToSend[0] = playerTCLESurveyLogFilePath;
        PlayerLogEmailer.SendEmailNotTheEndOfTheGame(playerName, gamesPlayed, filepathsOfFilesToSend, false, false, true);

        //now, the player will fill a demographic survey, if he didn't yet

        HideTCLEAndAskFillDemographicSurveyPanel();
    }

    public void DontAgreeTCLE()
    {
        this.audioManager.PlaySFX(audioManager.errorSFX);
        this.surveyTimer.StopTimer();
        this.surveyTimer.ResetTimer();
        SceneManager.LoadScene(nameSceneOfMainMenu);
    }
    private void HideTCLEAndAskFillDemographicSurveyPanel()
    {
        this.tclePanel.SetActive(false);

        if (!PlayerPrefs.HasKey("filledDemographics"))
        {
            PlayerPrefs.SetInt("filledDemographics", 0);// 0 is not answered, 1 is answered
        }
        int filledDemographics = PlayerPrefs.GetInt("filledDemographics");
        if(filledDemographics == 0)
        {
            //player needs to answer to demographics
            this.audioManager.ChangeCurrentBGMToDispMusic();
            this.askFillDemographicsPanel.SetActive(true);
        }
        else
        {
            //player already filled demographics some other time
            HideDemographicsShowDispositionalOrHelpPanel();
        }
    }

    public void AnswerDemographicsPanel()
    {
        this.askFillDemographicsPanel.SetActive(false);
        this.demographicSurveyPanel.SetActive(true);
    }

    public void NotAnswerDemographicsPanel()
    {
        PlayerPrefs.SetInt("filledDemographics", 0);
        this.askFillDemographicsPanel.SetActive(false);
        Debug.Log("fill demographics closed");
        HideDemographicsShowDispositionalOrHelpPanel();
    }

    private void HideDemographicsShowDispositionalOrHelpPanel()
    {
        this.demographicSurveyPanel.SetActive(false);
        int gamesPlayed = PlayerPrefs.GetInt("gamesPlayed");
        int hasFilledDispositionalSurvey;
        if (!PlayerPrefs.HasKey("filledDispositionalSurvey"))
        {
            PlayerPrefs.SetInt("filledDispositionalSurvey", 0);//game played is how many games did he play
            hasFilledDispositionalSurvey = 0;
        }
        else
        {
            hasFilledDispositionalSurvey = PlayerPrefs.GetInt("filledDispositionalSurvey");
        }

        if (hasFilledDispositionalSurvey == 0)
        {
            //the player finished 20 matches, and did't fill the dispositional flow scale yet. let's ask him f hee could fill the scale!
            this.mainGamePanel.SetActive(false);
            this.gameOverPanel.SetActive(false);
            this.leaderboardsPanel.SetActive(false);
            this.askFillSurveyDispositionalPanel.SetActive(true);
            this.willPlayerAnswerStateSurvey = false;//the player will be asked about dispositional flow instead of state flow
        }
        else
        {
            //player still didn' reach 20 matches to fill dispositional survey or already filled it
            this.ShowHelpPanel();
            //this.tclePanel.SetActive(true);
            this.mainGamePanel.SetActive(false);
            this.gameOverPanel.SetActive(false);
            this.leaderboardsPanel.SetActive(false);

        }
    }

    public void AgreeFillDispositionalSurvey()
    {
        this.askFillSurveyDispositionalPanel.SetActive(false);
        this.askToFillLongShortDispositionalSurveyPanel.SetActive(true);
    }

    public void ShowPromptDispositionalSurveyInstructions(bool longVersion)
    {
        
        askToFillLongShortDispositionalSurveyPanel.SetActive(false);
        this.surveyInstructionsPanel.SetActive(true);
        GameObject objectSurveyInstructions = GameObject.FindGameObjectWithTag("surveyInstructions");
        TMP_Text textSurveyInstructions = objectSurveyInstructions.GetComponent<TMP_Text>();
        textSurveyInstructions.text = surveyManager.GetSurveyInstructionsText();
        int playerAgreedOnLongVersion;

        if (longVersion == true)
        {
            playerAgreedOnLongVersion = 1;
        }
        else
        {
            playerAgreedOnLongVersion = 0;
        }

        

        PlayerPrefs.SetInt("playeragreedlongsurvey", playerAgreedOnLongVersion);


    }


    public void RefuseAskSurveyDispositionalAndPlayGame()
    {
        this.askFillSurveyDispositionalPanel.SetActive(false);
        this.ShowHelpPanel();
        this.mainGamePanel.SetActive(false);
        this.gameOverPanel.SetActive(false);
        this.leaderboardsPanel.SetActive(false);
    }

    public void ShowHelpPanel()
    {
        if (!PlayerPrefs.HasKey("difficultyLevel"))
        {
            PlayerPrefs.SetInt("difficultyLevel", 1);// 0 is easy, 1 is balanced, 2 is hard, 3 is practice
        }
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        if(this.difficultyLevel == 0)//difficulty is boring, so we must change music
        {
            this.audioManager.ChangeCurrentBGMToBoringMusic();
        }
        else
        {
            this.audioManager.ChangeCurrentBGMToNormalMusic();
        }
        Debug.Log("showing Help Panel");
        this.helpPanel.SetActive(true);
        if (difficultySelected != 1)
        {
            GameObject [] objectsHoldPiece = GameObject.FindGameObjectsWithTag("HelpHoldPiece"); 
            for(int i = 0; i < objectsHoldPiece.Length; i++)
            {
                objectsHoldPiece[i].SetActive(false);
            }
        }
        if(difficultySelected == 0)
        {
            GameObject [] objectsHardDrop = GameObject.FindGameObjectsWithTag("HelpHardDrop"); 
            for(int i = 0; i < objectsHardDrop.Length; i++)
            {
                objectsHardDrop[i].SetActive(false);
            }
        }
        GameObject [] objectsQuitGame = GameObject.FindGameObjectsWithTag("HelpQuitGame"); 
        for(int i = 0; i < objectsQuitGame.Length; i++)
        {
            objectsQuitGame[i].SetActive(false); 
        }
    }

    public void StartGame()
    {
        if (PlayerPrefs.GetInt("difficultyLevel") == 1)
        {
            this.missionPanel.SetActive(true);
            this.nextPiecePanel.SetActive(true);
            this.panelHoldPiece.SetActive(true);
        }
        else
        {
            this.missionPanel.SetActive(false);
            this.nextPiecePanel.SetActive(false);
            this.panelHoldPiece.SetActive(false);
        }
        this.controlsHintPanel.SetActive(true);
        if(PlayerPrefs.GetInt("difficultyLevel") != 0)
        {
            this.quitGameLabel.SetActive(false);
        }
        else
        {
            this.quitGameLabel.SetActive(true);
        }
        if(this.difficultyLevel == 3)//entering practice mode
        {
            this.quitGameLabel.SetActive(false);//in practice the player cannot quit game!
        }

        this.numberTimesCheckPieceWasCheckedForMaximumSpeedUp = 0;
        this.numberTimesHoldPieceWasUsedConsecutively = 0;
        this.canPlayerReturnToMainMenu = false;
        this.helpPanel.SetActive(false);
        //let's first see if player opted for not displaying the ask practice in hard mode before or not.
        int hasOptedForNotAskingAboutPractice;
        if (!PlayerPrefs.HasKey("doNotWantToBeAskedAboutPractice"))
        {
            PlayerPrefs.SetInt("doNotWantToBeAskedAboutPractice", 0);
            hasOptedForNotAskingAboutPractice = 0;
        }
        else
        {
            hasOptedForNotAskingAboutPractice = PlayerPrefs.GetInt("doNotWantToBeAskedAboutPractice");
        }
        if(hasOptedForNotAskingAboutPractice == 1)
        {
            Debug.Log("Board.Start game//player has opted for not asking about practive");
            int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
            this.difficultyLevel = difficultySelected;
            this.indexNextPiece = -1;
            this.indexCurrentPiece = -1;
            this.tetrominosAlreadyAppeared = new List<int>();
            if (difficultySelected == 1)
            {
                this.missionManager.AssignNewRandomMission();
            }
            if (difficultySelected == 0)
            {
                quitGameLabel.SetActive(true);
                this.timerEasyMode.SetActive(true);
                Debug.Log("Board.Start game//player is in boring music and has to chanfe BGM");
                this.audioManager.ChangeCurrentBGMToBoringMusic();
                this.realTimeClockForEasyMode.SetActive(true);
                Debug.Log("Board//startGame//realTimeClockForEasyMode has textMeshProUi=" + realTimeClockForEasyMode.GetComponent<TextMeshProUGUI>());
                this.realTimeClockForEasyMode.GetComponent<TextMeshProUGUI>().enabled = true;
            }
            else
            {
                quitGameLabel.SetActive(false);
                this.timerEasyMode.SetActive(false);
                this.realTimeClockForEasyMode.SetActive(false);
            }
        }

        if (hasOptedForNotAskingAboutPractice == 0 && this.difficultyLevel == 3)//player is entering hard mode (and didn't opt for never be asked about practice) so he'll be asked if he wants to practice first
        {
            this.askPraticePromptPanel.SetActive(true);
        }
        else
        {
            this.askPraticePromptPanel.SetActive(false);
            this.mainGamePanel.SetActive(true);
            this.pausedGame = false;
            if (this.difficultyLevel == 2)
            {
                this.MessUpLinesForHardMode();
                timerSpeedUpHardMode.StartTimer();//start a timer for speeding up hard mode
            }
            SpawnPiece();//primeira pecinha é gerada
            if (this.difficultyLevel == 1)
            {
                this.missionManager.StartMissionReminderProcess();
               
                
            }
        }
        if(this.difficultyLevel !=3)
        {
            this.hasPlayerStartedGame = true;
        }
        
    }

    public void ChangePreferenceDoNotAskAboutPracticeHardMode()
    {
        if (toggleDoNotShowAskPracticeWindow.isOn == true)
        {
            PlayerPrefs.SetInt("doNotWantToBeAskedAboutPractice", 1);
        }
        else if(toggleDoNotShowAskPracticeWindow.isOn == false)
        {
            PlayerPrefs.SetInt("doNotWantToBeAskedAboutPractice", 0);
        }
    }


    public void StartGamePratice()
    {
        highScoresHud.SetActive(false);//scores aren't shown in practice mode

        CheckIfPlayerIsCloseToGameOver();
        this.askPraticePromptPanel.SetActive(false);
        this.mainGamePanel.SetActive(true);
        this.pausedGame = false;
        SpawnPiece();//primeira pecinha é gerada
    }

    

    public void QuitPracticeAndStartGame()
    {
        //let's clear all titles from practice
        this.ClearAllLinesFromPracticeMode();
        tetrominosAlreadyAppeared = new List<int>();
        pausedGame = true;
        spawnedPiecesInGame = 0;
        rowsClearedInGame = 0;
        this.playerIsAboutToLose = false;
        this.playerIsInGameOver = false;
        this.didPlayerQuitGame = false;

        //let's also show high score labels and values
        highScoresHud.SetActive(true);
        //let's set also the variables that are part of the player log.
        missionsAccomplishedInWholeGame = 0;
        speedUpsInWholeGame = 0;
        slowDownsInWholeGame = 0;
        linesClearedInWholeGame = 0;
        this.score = 0;
        this.playerSurveyLogCsvFilePath = "";
        this.UpdateScoreText(0, false);
        //let's also update the high score text
        if (!PlayerPrefs.HasKey("highscore"))
        {
            Debug.Log("start game. no high score saved. setting to 0");
            PlayerPrefs.SetInt("highscore", 0);// 0 is easy, 1 is balanced, 2 is hard
        }
        this.highScore = PlayerPrefs.GetInt("highscore");
        this.UpdateHighScoreText();
        this.UnpauseGame();
        StartGameMode();
        
    }

    public void ConfirmQuitPracticeAndStartHardMode()
    {
        startHardModeInstructionsPanel.SetActive(false);
        mainGamePanel.SetActive(true);
        QuitPracticeAndStartGame();
    }

    public void ShowHardModeInstructionsPanel()
    {
        this.practiceHud.SetActive(false);
        this.speedHud.SetActive(true);
        this.PauseGame();
        mainGamePanel.SetActive(false);
        this.startHardModeInstructionsPanel.SetActive(true);
    }

    public void StartGameMode()
    {
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        this.difficultyLevel = difficultySelected;
        this.indexNextPiece = -1;
        this.indexCurrentPiece = -1;
        this.tetrominosAlreadyAppeared = new List<int>();
        if(difficultySelected == 1)
        {
            this.missionManager.AssignNewRandomMission();
            this.indexSpeedFlowMode = 4;
            this.indexSpeedsFastestVelocityFlowMode = 0;
            this.stepDelayOfPieces = possibleSpeedsInFlowMode[indexSpeedFlowMode];
            this.ResetHoldPiece();
        }
        if(difficultySelected == 2)
        {
            this.indexSpeedHardMode = 0;
            this.stepDelayOfPieces = possibleSpeedsInHardMode[indexSpeedHardMode];
        }
        if(difficultySelected == 0)
        {
           this.stepDelayOfPieces = 1.5f;
           quitGameLabel.SetActive(true);
           this.timerEasyMode.SetActive(true);
           this.audioManager.ChangeCurrentBGMToBoringMusic();
           Animator animatorForWarningPlaseFillSurvey = this.timerEasyMode.GetComponent<Animator>();
           animatorForWarningPlaseFillSurvey.SetTrigger("makeTimeAlwaysAppear");
           this.realTimeClockForEasyMode.SetActive(true);
            Debug.Log("Board//startGameMode()//realTimeClockForEasyMode has textMeshProUi=" + realTimeClockForEasyMode.GetComponent<TextMeshProUGUI>());
            this.realTimeClockForEasyMode.GetComponent<TextMeshProUGUI>().enabled = true;
        }
        else
        {
            quitGameLabel.SetActive(false);
            this.timerEasyMode.SetActive(false);
            this.realTimeClockForEasyMode.SetActive(false);
        }
        StartGame();
    }
    public void StartPracticeHardMode()
    {
        this.indexNextPiece = -1;
        this.indexCurrentPiece = -1;
        this.tetrominosAlreadyAppeared = new List<int>();
        this.askPraticePromptPanel.SetActive(false);
        this.speedHud.SetActive(false);
        this.practiceHud.SetActive(true);
        this.stepDelayOfPieces = .8f;
        this.StartGamePratice();
    }

    

    private bool checkifTetrominoAlreadyAppeared(int indexOfTetromino)
    {
        return tetrominosAlreadyAppeared.Contains(indexOfTetromino);
    }
    public void SpawnPiece ()
    {
        //first, let's check if the game speeds up or slows down
        if(this.CheckIfGameSpeedsUp() == true)
        {
            //the game needs to speed up..
            int howManySpeedUpsToDo = this.HowManySpeedUpsToDoInGame();
            for(int i = 0; i < howManySpeedUpsToDo; i++)
            {
                this.SpeedUpGame();
            }
        }
        else if(this.CheckIfGameSlowsDown() == true)
        {
            this.SlowDownGame();
        }
        
        int random = this.GetIndexNextTetrominoPiece();
        TetrominoData newTetrominoData = this.tetrominoes[random];
        //Debug.Log("executing spawnPiece. piece spawned is a " +  newTetrominoData.tetromino);
       //and then start the new piece movement.
        activePiece.Initialize(this, spawnPosition, newTetrominoData, this.stepDelayOfPieces);
        
        if(IsValidPosition(this.activePiece, this.spawnPosition))//the position the piece will enter is valid, so it's not game over
        {
            Set(this.activePiece);
            spawnedPiecesInGame++;//there's a new spawned piece
            //now we'll update the UI with the next piece
            StartCoroutine(UpdateNextPiece());

        }
        else{
            //it's game over
            if(this.difficultyLevel == 3)//player is in practice mode and it gave a game over. we'll just restart the game
            {
                this.ClearAllLinesFromPracticeMode();
                this.StartPracticeHardMode();
            }
            else
            {
                this.didPlayerQuitGame = false;
                ShowPromptAskToFillSurvey();
            }
            
        }  
    }

    private int GetIndexNextTetrominoPiece()
    {
        if(indexCurrentPiece < 0)
        {
            //this happens at the start of the game, and we'll need to look for 2 random numbers for indexes
            int random = UnityEngine.Random.Range(0, this.tetrominoes.Length);
            int random2 = UnityEngine.Random.Range(0, this.tetrominoes.Length);
            while(random2 == random)
            {
                    random2 = UnityEngine.Random.Range(0, this.tetrominoes.Length);
            }
            this.indexCurrentPiece = random;
            this.indexNextPiece = random2;
            //NOW we'll add these indexes to the bag of tetromino pieces that already were pulled out of the bag.
            tetrominosAlreadyAppeared.Add(random);//put these in the bag of tetrominoes 
            tetrominosAlreadyAppeared.Add(random2);//put these in the bag of tetrominoes
            //Debug.Log("GetIndexNextTetrominoPiece()//tetrominos already appeared=" + tetrominosAlreadyAppeared);
            return indexCurrentPiece;
        }
        else{
            //we already have an index for the next piece, as we are running this method a second time.
            int oldIndexNextPiece = this.indexNextPiece;
            this.indexCurrentPiece = oldIndexNextPiece;
            //now we need to find a new index for next piece... this time, it's only 1
            //we'll start getting the piece from the bag of pieces...
            int random = UnityEngine.Random.Range(0, this.tetrominoes.Length);
            if (tetrominosAlreadyAppeared.Count >= 7)
            {
                tetrominosAlreadyAppeared = new List<int>();
                //Debug.Log("GetIndexNextTetrominoPiece()//tetrominos already appeared. list is emptied=" + tetrominosAlreadyAppeared);
            }
            else{
                while(checkifTetrominoAlreadyAppeared(random) == true)
                {
                    random = UnityEngine.Random.Range(0, this.tetrominoes.Length);
                }
            }
            this.indexNextPiece = random;
            //NOW we'll add this index to the bag of tetromino pieces that already were pulled out of the bag, so we can not pull them so soon.
            tetrominosAlreadyAppeared.Add(random);//put these in the bag of tetrominoes 
            //Debug.Log("GetIndexNextTetrominoPiece()//tetrominos already appeared=" + tetrominosAlreadyAppeared);
            return indexCurrentPiece;

        }
    }

    private IEnumerator UpdateNextPiece()
    {
       
        while(pausedGame != false)
        {
            yield return null;
        }
        //Debug.Log("updating next piece. difficulty level is " + difficultyLevel + "; panelNextPieceIsOn =" + this.panelNextPieceisOn);
        if(difficultyLevel != 2 && this.panelNextPieceisOn == true)//hard mode doesn't display next piece, and the setting of displaying next piece must be turned on for it to update
        {
            //Debug.Log("updating next piece. GO GO GO");
            //frst we need to clear the current piece drawing
            Tilemap tilemapNextTetromino = GameObject.Find("TileMapNextTetromino").GetComponentInChildren<Tilemap>();
            //Debug.Log("updating next piece. tilemap is " + tilemapNextTetromino);
            tilemapNextTetromino.ClearAllTiles();
            if(this.tetrominoes != null && this.indexNextPiece <= this.tetrominoes.Length && this.indexNextPiece >= 0)
            {
                //Debug.Log("tetrominoes length:" + this.tetrominoes.Length + "; index next piece:" + indexNextPiece);
                TetrominoData nextTetrominoData = this.tetrominoes[this.indexNextPiece];
                //Debug.Log("updating next piece. next tetromino is" + nextTetrominoData);
                //Debug.Log("the next tetromino piece is a..." + nextTetrominoData.tetromino);
                Vector3 positionOfNextTetromino = GameObject.Find("PositionNextTetromino").transform.position;
                //for symmetry, we need to set the position.X of the positionNextTetromino differently depending on the piece
                /*String tetrominoName = nextTetrominoData.tetromino.ToString();
                if(tetrominoName == "O" || tetrominoName == "I")
                {
                    float tileMapY= tilemapNextTetromino.transform.position.y;
                    tilemapNextTetromino.transform.position = new Vector3 (-20.1f, tileMapY, 0f); 
                    Debug.Log
                }
                else{
                    float tileMapY= tilemapNextTetromino.transform.position.y;
                    tilemapNextTetromino.transform.position = new Vector3 (-21.1f, tileMapY, 0f ); 
                }*/
                Vector3Int positionNextPieceInGame = Vector3Int.RoundToInt(positionOfNextTetromino);
                Vector3Int [] cellsNextPiece = new Vector3Int[nextTetrominoData.cells.Length];
                for(int i = 0; i < nextTetrominoData.cells.Length; i++)
                {
                    cellsNextPiece[i] = (Vector3Int) nextTetrominoData.cells[i];
                }
                //now we'll draw the next piece
                for(int j = 0; j < cellsNextPiece.Length; j++)
                {
                    //Debug.Log("cells next piece" + cellsNextPiece[j]);
                    Vector3Int tileposition = cellsNextPiece[j] + positionNextPieceInGame;
                    //Debug.Log("drawing new tile in position" + tileposition);
                    tilemapNextTetromino.SetTile(tileposition, nextTetrominoData.tile);
                }
            }
            
        }
        
    }

    public void TurnOnOffNextPiecePanel(bool turnOnPanel)
    {
        //Debug.Log("turning next piece panel" + turnOnPanel);
        if(this.nextPiecePanel != null && turnOnPanel == true)
        {
            nextPiecePanel.SetActive(true);
            panelNextPieceisOn = true;
            StartCoroutine(UpdateNextPiece());
        }
        else if(nextPiecePanel != null && turnOnPanel == false)
        {
            nextPiecePanel.SetActive(false);
            panelNextPieceisOn = false;
        }
    }

    public bool HasPlayerReachedHoldPieceLimit()
    {
        if(this.numberTimesHoldPieceWasUsedConsecutively < 5)
        {
            Debug.Log("Board.HasPlayerReachedHoldPieceLimit()// player has not reached hold piece limit");
            return false;
            
        }
        else
        {
            Debug.Log("Board.HasPlayerReachedHoldPieceLimit()// player HAS reached hold piece limit");
            this.audioManager.PlaySFX(audioManager.errorSFX);
            return true;
        }
    }
    public void HoldPiece()
    {
        //Clear(activePiece);
        if(indexHeldPiece < 0)
        {
            //Debug.Log("there are no held pieces...");
            //there are no held pieces
            int previousIndexCurrentPiece = indexCurrentPiece;
            this.indexHeldPiece = previousIndexCurrentPiece;
            TetrominoData newTetrominoData = this.tetrominoes[indexHeldPiece];
            //Debug.Log("executing holdPiece. Current hold Piece is a " + newTetrominoData.tetromino);
            
            SpawnPiece();
        }
        else{
            //there is a held piece. so we'll make a different type of spawnPiece, with te held piece
            //Debug.Log("there is a held piece. spawnPiece will be called");
            int indexPreviousCurrentPiece = this.indexCurrentPiece;
            this.indexCurrentPiece = indexHeldPiece;
            this.indexHeldPiece = indexPreviousCurrentPiece;


            TetrominoData newTetrominoData = this.tetrominoes[indexCurrentPiece];
            //Debug.Log ("the new tetromino that will appear is a " + newTetrominoData.tetromino);
            //and then start the new piece movement.
            activePiece.Initialize(this, spawnPosition, newTetrominoData, this.stepDelayOfPieces);
        
            if(IsValidPosition(this.activePiece, this.spawnPosition))//the position the piece will enter is valid, so it's not game over
            {
                Set(this.activePiece);
                //now we'll update the UI with the next piece
                //updateNextPiece(); we don't need to update the next piece since it will be the same as the previous one

            }
            else{
                //the game is over and let's show a user survey prompt before the game over screen
                this.didPlayerQuitGame = false;
                ShowPromptAskToFillSurvey();
            }  

        }
        //now we update the held piece UI
        this.updateHoldPiece();
        this.numberTimesHoldPieceWasUsedConsecutively = this.numberTimesHoldPieceWasUsedConsecutively + 1;
        Debug.Log("Board.HoldPiece()//player held piece consecutively=" + this.numberTimesHoldPieceWasUsedConsecutively);
    }

    private void updateHoldPiece()
    {
        //frst we need to clear the current piece drawing
        Tilemap tilemapHoldTetromino = GameObject.Find("TileMapHoldTetromino").GetComponentInChildren<Tilemap>();
        tilemapHoldTetromino.ClearAllTiles();
        TetrominoData holdTetrominoData = this.tetrominoes[this.indexHeldPiece];
        //Debug.Log("the hold tetromino piece is a..." + holdTetrominoData.tetromino);
        Vector3 positionOfHoldTetromino = GameObject.Find("PositionHoldTetromino").transform.position;
         //for symmetry, we need to set the position.X of the positionNextTetromino differently depending on the piece
        /*String tetrominoName = nextTetrominoData.tetromino.ToString();
        if(tetrominoName == "O" || tetrominoName == "I")
        {
            float tileMapY= tilemapNextTetromino.transform.position.y;
            tilemapNextTetromino.transform.position = new Vector3 (-20.1f, tileMapY, 0f); 
            Debug.Log
        }
        else{
            float tileMapY= tilemapNextTetromino.transform.position.y;
            tilemapNextTetromino.transform.position = new Vector3 (-21.1f, tileMapY, 0f ); 
        }*/
        Vector3Int positionHoldPieceInGame = Vector3Int.RoundToInt(positionOfHoldTetromino);
        Vector3Int [] cellsHoldPiece = new Vector3Int[holdTetrominoData.cells.Length];
        for(int i = 0; i < holdTetrominoData.cells.Length; i++)
        {
            cellsHoldPiece[i] = (Vector3Int) holdTetrominoData.cells[i];
        }
        //now we'll draw the next piece
        for(int j = 0; j < cellsHoldPiece.Length; j++)
        {
            //Debug.Log("cells held piece" + cellsHoldPiece[j]);
            Vector3Int tileposition = cellsHoldPiece[j] + positionHoldPieceInGame;
            //Debug.Log("drawing new tile in position" + tileposition);
            tilemapHoldTetromino.SetTile(tileposition, holdTetrominoData.tile);
        }
    }

    private void ResetHoldPiece()
    {
        Tilemap tilemapHoldTetromino = GameObject.Find("TileMapHoldTetromino").GetComponentInChildren<Tilemap>();
        tilemapHoldTetromino.ClearAllTiles();
        this.indexHeldPiece = -1;
    }
    public void ShowPromptAskToFillSurvey()
    {
        this.playerIsInGameOver = true;//we set this so the game timers stop
        Time.timeScale = 1; //we set this so the game returns to normal after stopping
        AudioListener.pause = false;//and the audio listener starts playing music again
        //this.audioManager.changeMusicToGameOver();
        this.audioManager.ChangeCurrentBGMToStateSurveyMusic();
        this.tilemap.ClearAllTiles();
        this.mainGamePanel.SetActive(false);
        this.willPlayerAnswerStateSurvey = true; //the player will be asked if he wants to answer a state survey, not a dispositional one.
        this.askToFillSurveyPanel.SetActive(true);
    }

    public void ShowPromptAskFillLongOrShortSurvey()
    {
        this.askToFillSurveyPanel.SetActive(false);
        this.longOrShortSurveyPrompt.SetActive(true);
    }

    public void ShowPromptSurveyInstructions(bool longVersion)
    {
        this.longOrShortSurveyPrompt.SetActive(false);
        this.surveyInstructionsPanel.SetActive(true);
        GameObject objectSurveyInstructions = GameObject.FindGameObjectWithTag("surveyInstructions");
        TMP_Text textSurveyInstructions =  objectSurveyInstructions.GetComponent<TMP_Text>();
        textSurveyInstructions.text = surveyManager.GetSurveyInstructionsText();
        int playerAgreedOnLongVersion;

        if (longVersion == true)
        {
            playerAgreedOnLongVersion = 1;
        }
        else
        {
            playerAgreedOnLongVersion = 0;
        }

        PlayerPrefs.SetInt("playeragreedlongsurvey", playerAgreedOnLongVersion);




    }
    public void ShowPromptSurvey()
    {
        //this.audioManager.ChangeCurrentBGMToStateSurveyMusic();
        this.surveyInstructionsPanel.SetActive(false);
        
        this.surveyPanel.SetActive(true);
        this.surveyTimer.ResetTimer();
        this.surveyTimer.StartTimer();
    } 

    public void CreateSurveyLogAndShowGameOver(String[] surveyAnswers, String inputTextWhyQuit, int ourSurveyOrFSS)
    {
        Debug.Log("creating survey log. input text on why quitting=" + inputTextWhyQuit);
        //first let's close the survey window
        this.surveyPanel.SetActive(false);
        //let's pause the survey timer
        this.surveyTimer.StopTimer();
        this.playerIsInGameOver = true;//we set this so the game timers stop
        //let's save the player stats in a .csv log file
        int gamesPlayed = PlayerPrefs.GetInt("gamesPlayed");
        if(Steamworks.SteamClient.IsValid == false)
        {
            SteamworksManager.Instance.ReInitializeSteamworks();
        }
        String longShortTagForFileName = "";
        if(surveyAnswers.Length > 20)
        {
            longShortTagForFileName = "LONG";
        }
        else
        {
            longShortTagForFileName = "SHORT";
        }

        if(ourSurveyOrFSS == 0)
        {
            longShortTagForFileName = longShortTagForFileName + "GOES";
        }
        else
        {
            longShortTagForFileName = longShortTagForFileName + "FSS";
        }
        string currentLanguage = LeanLocalization.GetFirstCurrentLanguage();
        String playerSurveyLogCsvFileName = "player_data" + this.playerName + "_match" + gamesPlayed + "_surveyLog" + longShortTagForFileName + "_" + currentLanguage + ".csv";
        this.playerSurveyLogCsvFilePath = Path.Combine(Application.persistentDataPath, playerSurveyLogCsvFileName);
        /*string gameMode = "";
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        if (difficultySelected == 0)
        {
            gameMode = "Tédio";
        }
        else if (difficultySelected == 1)
        {
            gameMode = "Fluxo";
        }
        else if (difficultySelected == 2)
        {
            gameMode = "Ansiedade";
        }
        string tamanhoEscalaUsada = "";
        if(surveyAnswers.Length > 20)
        {
            tamanhoEscalaUsada = "Longa";
        }
        else
        {
            tamanhoEscalaUsada = "Curta";
        }*/


        String playerLogText = this.playerName +  gamesPlayed + ";";
        foreach (string surveyAnswer in surveyAnswers)
        {
            playerLogText = playerLogText + surveyAnswer + ";";
        }
        playerLogText = playerLogText + inputTextWhyQuit + ";";
        playerLogText = playerLogText + surveyTimer.GetMinutesSecondsSpentInSurvey() + ";";
        try
        {
            File.WriteAllText(this.playerSurveyLogCsvFilePath, playerLogText);
            Debug.Log("CSV file written to: " + this.playerSurveyLogCsvFilePath);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error writing CSV file: {ex.Message}");
        }   

        ShowGameOver();
    }

    public void CreateDispositionalSurveyAndStartGame(String[] surveyAnswers, int ourSurveyOrFSS)//if int = 0 it's GOES
    {
        //first let's close the survey window
        this.surveyPanel.SetActive(false);
        //let's pause the survey timer
        this.surveyTimer.StopTimer();
        //let's save the player stats in a .csv log file
        int gamesPlayed = PlayerPrefs.GetInt("gamesPlayed");
        if (Steamworks.SteamClient.IsValid == false)
        {
            SteamworksManager.Instance.ReInitializeSteamworks();
        }

        String longShortTagForFileName = "";
        if (surveyAnswers.Length > 20)
        {
            longShortTagForFileName = "LONG";
        }
        else
        {
            longShortTagForFileName = "SHORT";
        }
        if(ourSurveyOrFSS == 0)
        {
            longShortTagForFileName = longShortTagForFileName + "DGOES";
        }
        else
        {
            longShortTagForFileName = longShortTagForFileName + "DFS";
        }
        string currentLanguage = LeanLocalization.GetFirstCurrentLanguage();
        String playerSurveyLogCsvFileName = "player_data" + this.playerName + "_match" + gamesPlayed + "_DispSurveyLog" + longShortTagForFileName + "_" + currentLanguage + ".csv";
        String playerDispositionalSurveyLogFilePath = Path.Combine(Application.persistentDataPath, playerSurveyLogCsvFileName);
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        /*string gameMode = "";
        if (difficultySelected == 0)
        {
            gameMode = "Tédio";
        }
        else if (difficultySelected == 1)
        {
            gameMode = "Fluxo";
        }
        else if (difficultySelected == 2)
        {
            gameMode = "Ansiedade";
        }
        string tamanhoEscalaUsada = "";
        if (surveyAnswers.Length > 20)
        {
            tamanhoEscalaUsada = "Longa";
        }
        else
        {
            tamanhoEscalaUsada = "Curta";
        }*/
        String playerLogText = this.playerName +  gamesPlayed + ";";
        foreach (string surveyAnswer in surveyAnswers)
        {
            playerLogText = playerLogText + surveyAnswer + ";";
        }
        playerLogText = playerLogText + surveyTimer.GetMinutesSecondsSpentInSurvey() + ";";
        try
        {
            File.WriteAllText(playerDispositionalSurveyLogFilePath, playerLogText);
            Debug.Log("CSV file written to: " + playerDispositionalSurveyLogFilePath);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error writing CSV file: {ex.Message}");
        }
        string[] filepathsOfFilesToSend = new string[1];
        filepathsOfFilesToSend[0] = playerDispositionalSurveyLogFilePath;
        PlayerLogEmailer.SendEmailNotTheEndOfTheGame(playerName, gamesPlayed, filepathsOfFilesToSend, false, false, false);
        PlayerPrefs.SetInt("filledDispositionalSurvey", 1);

        //now let's start the game, first showing instructions
        this.ShowHelpPanel();
        this.mainGamePanel.SetActive(false);
        this.gameOverPanel.SetActive(false);
        this.leaderboardsPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        Animator animatorForWarningPlaseFillSurvey = this.timerEasyMode.GetComponent<Animator>();
        animatorForWarningPlaseFillSurvey.SetTrigger("makeTimeDisappear");
        //first, let's change the music
        this.audioManager.changeMusicToGameOver();
        this.tilemap.ClearAllTiles();
        this.mainGamePanel.SetActive(false);
        this.gameOverPanel.SetActive(true);
        //there's a leaderboards button , but we only show if the player is playing in flow mode and with an internet connection
        if (Steamworks.SteamClient.IsValid == false)
        {
            SteamworksManager.Instance.ReInitializeSteamworks();
        }
        if (this.difficultyLevel == 1 && Steamworks.SteamClient.IsValid == true && Steamworks.SteamClient.IsLoggedOn)
        {
            Debug.Log("difficulty level is 1 and Steamworks is valid=" + Steamworks.SteamClient.IsLoggedOn);
            this.leaderboardsButton.SetActive(true);
        }
        else
        {
            this.leaderboardsButton.SetActive(false);
        }
        //let's update the high score, if needed
        int oldHighScore =  PlayerPrefs.GetInt("highscore");
        if (oldHighScore < this.highScore)
        {
            PlayerPrefs.SetInt("highscore", this.highScore);
            PlayerPrefs.Save();
            if (Steamworks.SteamClient.IsValid)
            {
                SteamworksManager.Instance.UpdateHighScoreAsync(highScore);
            }
        }
        //let's show the time played to the player
        GameObject objectShowTimePlayed = GameObject.FindGameObjectWithTag("TimePlayedGameOver");
        if(objectShowTimePlayed != null)
        {
            TMP_Text timePlayedText = objectShowTimePlayed.GetComponent<TMP_Text>();
            timePlayedText.text = gameTimer.GetMinutesSecondsSpentInGame();
        }
        
        //then let's set the boolean saying that the player is in game over
        this.playerIsInGameOver = true;
        //let's write the player log of the Match in a file
        this.GeneratePlayerMatchLogData();
        //let's set as user stats in steam the current play time
        /*if(this.difficultyLevel == 1)
        {
            //player was playing in flow mode. lets store user stats to steamworks that are relevant, like minutes played
            int minutesPlayed = gameTimer.GetMinutesSpentInGame();
            Debug.Log("ShowGameOver(): adding to time_in_flow" + minutesPlayed);
            if(Steamworks.SteamClient.IsValid)
            {
                Steamworks.SteamUserStats.AddStat("minutes_in_flow", minutesPlayed);
                Debug.Log("stored new value for minutes_in_flow");
                Steamworks.SteamUserStats.AddStat("points_won_in_flow", this.score);
                Debug.Log("stored new value for points_won_in_flow");
                Steamworks.SteamUserStats.AddStat("missions_accomplished", this.missionManager.GetTotalMissionsCleared());
                Debug.Log("stored new value for missions_accomplished");
                Steamworks.SteamUserStats.StoreStats();
            }
            else{
                //the steam clien is not initialized. we'll initialize it so we can store data
                Debug.Log("Steam client not initialized. We'll initialize");
                SteamworksManager.Instance.ReInitializeSteamworks();
                Steamworks.SteamUserStats.AddStat("minutes_in_flow", minutesPlayed);
                Debug.Log("stored new value for minutes_in_flow");
                Steamworks.SteamUserStats.AddStat("points_won_in_flow", this.score);
                Debug.Log("stored new value for points_won_in_flow");
                Steamworks.SteamUserStats.AddStat("missions_accomplished", this.missionManager.GetTotalMissionsCleared());
                Debug.Log("stored new value for missions_accomplished");
                Steamworks.SteamUserStats.StoreStats();

            }
           
        }*/
    }

    public void GeneratePlayerMatchLogData()
    {
        //let's save the player stats in a .csv log file
        int gamesPlayed = PlayerPrefs.GetInt("gamesPlayed");
        if(Steamworks.SteamClient.IsValid == false)
        {
            SteamworksManager.Instance.ReInitializeSteamworks();
        }
        String playerLogCsvFileName = "player_data" + this.playerName + "_match" + gamesPlayed + ".csv";
        string filePathUserLog = Path.Combine(Application.persistentDataPath, playerLogCsvFileName);
        /*String playerLogText = "points_won;" + this.score + "\n";
        playerLogText = playerLogText + "missions_cleared;" + this.missionsAccomplishedInWholeGame + "\n";
        playerLogText = playerLogText + "speed_ups;" + this.speedUpsInWholeGame + "\n";
        playerLogText = playerLogText + "slow_downs;" + this.slowDownsInWholeGame + "\n";
        playerLogText = playerLogText + "lines_cleared;" + this.linesClearedInWholeGame + "\n";
        playerLogText = playerLogText + "game_mode;" + this.difficultyLevel + "\n";
        string minutesPlayedInGame = gameTimer.GetMinutesSecondsSpentInGame();
        playerLogText = playerLogText + "minutes_played;" + minutesPlayedInGame + "\n";
        playerLogText = playerLogText + "player_quit_match;" + didPlayerQuitMatch + "\n";*/
        String playerLogText = this.playerName + ";" + gamesPlayed + ";" + this.score + ";";
        playerLogText = playerLogText + this.missionsAccomplishedInWholeGame + ";";
        playerLogText = playerLogText + this.speedUpsInWholeGame + ";";
        playerLogText = playerLogText + this.slowDownsInWholeGame + ";";
        playerLogText = playerLogText + this.linesClearedInWholeGame + ";";
        playerLogText = playerLogText + this.difficultyLevel + ";";
        string minutesPlayedInGame = gameTimer.GetMinutesSecondsSpentInGame();
        playerLogText = playerLogText + minutesPlayedInGame + ";";
        playerLogText = playerLogText + this.didPlayerQuitGame + ";";

        try
        {
            File.WriteAllText(filePathUserLog, playerLogText);
            Debug.Log("CSV file written to: " + filePathUserLog);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error writing CSV file: {ex.Message}");
        }
        String[] filepathsOfFilesToSend;
        if(File.Exists(playerSurveyLogCsvFilePath) == false)
        {
            //Debug.Log("player quit match=" + didPlayerQuitGame + "; or survey log doesn't exist=" + File.Exists(playerSurveyLogCsvFilePath));
            //Debug.Log("player survey log file path" + playerLogCsvFileName);
            filepathsOfFilesToSend = new string[] { filePathUserLog };
        }
        else
        {
            filepathsOfFilesToSend = new string[] { filePathUserLog, this.playerSurveyLogCsvFilePath};
            //Debug.Log("will send e-mail attachments:" + filepathsOfFilesToSend);
        }
        PlayerLogEmailer.SendEmail(playerName, gamesPlayed, filepathsOfFilesToSend, true, false, EmailSentCallback);

    }

    public void ResetNumTImesPlayerUsedHoldPiece()
    {
        this.numberTimesHoldPieceWasUsedConsecutively = 0;
        Debug.Log("Board//ResetNumTImesPlayerUsedHoldPiece//number was reset");
    }

    public void Set (Piece piece)
    {
        if(IsGamePaused() == false)//we don't set pieces if the game is paused
        {
            for(int i = 0; i < piece.cells.Length; i++)
            {
                Vector3Int tileposition = piece.cells[i] + piece.position;
                this.tilemap.SetTile(tileposition, piece.data.tile);
            }

            
        }
    }

    public void Clear (Piece piece)
    {
        if(IsGamePaused() == false)//we don't clear pieces if the game is paused
        {
            //after we change the piece position by movement, we call this to clear the tiles what existed before movement
            for(int i = 0; i < piece.cells.Length; i++)
            {
                Vector3Int tileposition = piece.cells[i] + piece.position;
                this.tilemap.SetTile(tileposition, null);//passing a null position for the tiles 
            }
        }
    }
    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        //this method is for knowing, when I move a piece, if it's a valid position
        RectInt bounds = this.Bounds;
        for(int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tileposition = piece.cells[i] + position;//it's the piece cell position plus the ammount of the piece new position
            
            if(!bounds.Contains((Vector2Int)tileposition))
            {
                //checking if the position is out of bounds of our board or not, so check if our bounds can't contain our tile position
                return false;

            }
            if(this.tilemap.HasTile(tileposition))
            {
                //there's already a piece in that new position
                return false;
            }
        }

        return true;//not out of bounds or already has a tile
    }

    

    public void ClearLines()
    {
        RectInt bounds = this.Bounds;
        int row = bounds.yMin;//the bottom row
        int numLinesCleared = 0;//if user cleared a 4-line, 3-line, this variable will know
        while(row < bounds.yMax)
        {
            if(this.IsLineFull(row))
            {
                numLinesCleared = numLinesCleared + 1;
                LineClear(row);
            }
            else{
                row++;//only here the index goes up because the line will drop and then we'll check if line dropped is full again
            }
        }
        //now we need to update the score based on cleared lines, and its text
        if(numLinesCleared > 0)
        {
            linesClearedInWholeGame = linesClearedInWholeGame + numLinesCleared;
            int pointsWon = this.HowManyPointsIsScoreWorthIt(numLinesCleared, false); 
            this.UpdateScoreValue(pointsWon, numLinesCleared);
            this.UpdateScoreText(pointsWon, false);
            //we also need to update if the player progressed in a mission, but only if he's playing on Balanced mode
            this.UpdateMissionProgressAndPlaySFXClearLineOrMission(numLinesCleared);

            //now we just need to update the number of rows cleared in a game, so that we can calculate if the game needs speed up or slow down
            this.rowsClearedInGame = rowsClearedInGame + numLinesCleared;
        }
        
    }

    
    private void ClearAllLinesFromPracticeMode()
    {
        RectInt bounds = this.Bounds;
        int row = bounds.yMin;//the bottom row
        while (row < bounds.yMax)
        {
            //let's clear this row!
            for (int col = bounds.xMin; col < bounds.xMax; col++)//going through the whole row, from left to right
            {
                Vector3Int position = new Vector3Int(col, row, 0);
                this.tilemap.SetTile(position, null);
            }
            row++;
        }
    }

    private bool IsLineFull(int row)
    {
        RectInt bounds = this.Bounds;
        for(int col = bounds.xMin; col < bounds.xMax; col++)//going through the whole row, from left to right
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            if(!this.tilemap.HasTile(position))
            {
                return false;//there's one tile empty, so line is not full
            }
        }

        return true; //looped through entire line and it has a tile in all positions
    }

    public void CheckIfPlayerIsCloseToGameOver()
    {
        //we'll check to see if the player is close to game over so we can change the tune
        //if the player has 12 or more lines filled, it is close to game over 
        RectInt bounds = this.Bounds;
        int row = bounds.yMin;//the bottom row
        int numLinesOnGame = 0;
        while(row < bounds.yMax)
        {
            if(this.IsLineNotEmpty(row))
            {
                numLinesOnGame = numLinesOnGame + 1;
            }
            row++;
        }

        if(numLinesOnGame >= 12)
        {
            //theplayer is about to lose
            bool bgmIsCalmMusic = false;
            if(this.difficultyLevel != 3)//it isn't a pratice mode, so the BGM can change
            {
                audioManager.ChangeCurrentBGM(bgmIsCalmMusic);
            }
            
            if(playerIsAboutToLose == false)
            {
                this.playerIsAboutToLose = true;
                if(this.difficultyLevel == 1)//in flow mode, if the player is about to lose, speed is reduced in 1
                {
                    if(indexSpeedFlowMode == possibleSpeedsInFlowMode.Length - 1)//player was at fastest speed when the trigger happened, so the fastest speed will increase
                    {
                        if (this.indexSpeedsFastestVelocityFlowMode < possibleSpeedsFastestVelocityFlowMode.Length - 1)//the game can go faster
                        {
                            this.indexSpeedsFastestVelocityFlowMode = indexSpeedsFastestVelocityFlowMode + 1;
                            this.audioManager.PlaySFX(audioManager.fasterFastestSpeedSFX);
                        }
                    }
                    int minutesSpentIngame = this.gameTimer.GetMinutesSpentIngame();

                    if (minutesSpentIngame >= 25 && this.indexSpeedsFastestVelocityFlowMode >= possibleSpeedsFastestVelocityFlowMode.Length - 1)
                    {
                        //don't slow down game when player is taking too long and it's already in fastest speed
                    }
                    else
                    {

                        this.SlowDownGame();
                    }
                }
            }
        }
        else
        {
            //the player is safe and not about to lose
            this.playerIsAboutToLose = false;
            bool bgmIsCalmMusic = true;
            if (this.difficultyLevel != 3)//it isn't a pratice mode, so the BGM can change
            {
                audioManager.ChangeCurrentBGM(bgmIsCalmMusic);
            }
        }
        //Debug.Log("CheckIfPlayerIsCloseToGameOver numLinesInGame=" + numLinesOnGame);

    }

    private bool IsLineNotEmpty(int row)
    {
        RectInt bounds = this.Bounds;
        for(int col = bounds.xMin; col < bounds.xMax; col++)//going through the whole row, from left to right
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            if(this.tilemap.HasTile(position))
            {
                return true;//there's one tile in this line, so it's not empty
            }
        }

        return false;//all the tiles in this line are empty, so this line is empty
    }




    public void BlinkAndRemoveCompletedRows()
    {
        //first we'll need to know which lines need to be cleared
        List<int> indexOflinesToBeCleared = new List<int>();
         RectInt bounds = this.Bounds;
        int row = bounds.yMin;//the bottom row
        while(row < bounds.yMax)
        {
            if(this.IsLineFull(row))
            {
                indexOflinesToBeCleared.Add(row);
            }
            row++;
        }
        if(indexOflinesToBeCleared.Count > 0)
        {
            //there are lines to blink and be cleared... Let's play the SFX!
            this.audioManager.PlaySFX(audioManager.clearLineSFX);
            //this.UpdateMissionProgressAndPlaySFXClearLineOrMission(HowManyLinesHasPlayerCleared());
            //first let's pause the game
            this.pausedGame = true;
             //now we know the indexes of lines that will blink and eventually be cleared
            List<BlinkingTile> tilesThatWillBlink = new List<BlinkingTile>();
            for(int i = 0; i <= indexOflinesToBeCleared.Count - 1; i++)
            {
                //we'll go though ALL of the lines to be cleared, getting easch tile, and then setting them to blink
                int currentRowToBlink = indexOflinesToBeCleared[i];
                //we'll iterate through all of the tiles of the row creating blinking tiles
                for(int col = bounds.xMin; col < bounds.xMax; col++)//going through the whole row, from left to right
                {
                    Vector3Int position = new Vector3Int(col, currentRowToBlink, 0);
                    TileBase tileToBlink = this.tilemap.GetTile(position);
                    BlinkingTile newBlinkingTile = new BlinkingTile(this.tilemap, tileToBlink, position);
                    tilesThatWillBlink.Add(newBlinkingTile);
                    newBlinkingTile.StartBlinking();
                }

            }
            //now the game will wait for blinking tiles to finish blink and then it will clear
            StartCoroutine(WaitAndClearLines(tilesThatWillBlink));
        }
       

        
    }

    private IEnumerator WaitAndClearLines(List<BlinkingTile> tilesBlinking)
    {
        for (int i = 0; i < tilesBlinking.Count - 1; i++)
        {
            BlinkingTile aTileBlinking = tilesBlinking[i];
            while (!aTileBlinking.IsBlinkingFinished())
            {
                yield return null;
            }
        }
        //after all blinkings are finished, we are going to clear lines of puzzle.
        ClearLines();
        //now that the lines are cleared, we can unpause the active piece
        this.pausedGame = false;
    }

    private void LineClear(int row)
    {
        RectInt bounds = this.Bounds;
        for(int col = bounds.xMin; col < bounds.xMax; col++)//going through the whole row, from left to right
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            this.tilemap.SetTile(position, null);
        }
        //now we're gonna have to make all the above row fall down
        while(row < bounds.yMax)
        {
             for(int col = bounds.xMin; col < bounds.xMax; col++)
             {
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = this.tilemap.GetTile(position);//tile above the one that got cleared
                position = new Vector3Int(col, row, 0);//this position returns to being the one being cleared
                this.tilemap.SetTile(position, above);//puts in position of cleared row the tile above it
             }

             row++;
        }
    }

    public bool IsGamePaused()
    {
        return this.pausedGame;
    }

    private void UpdateScoreValue(int pointsWon, int howManyLinesCompleted)
    {
        if(howManyLinesCompleted > 0)
        {
           
            this.score += pointsWon;
            //Debug.Log("update new score value:" + pointsWon);
            //Debug.Log("updateScoreValue point for lines completed=" + pointsForLinesCompleted);
            //Debug.Log("updateScoreValue difficultylevel + 1 + number of speed ups" + (difficultyLevel + 1 + numberOfSpeedUps) );
            if(score > highScore && this.difficultyLevel != 3)
            {
                //the player beat the high score,and it isn't practice mode so we have to update the high score!
                this.highScore = this.score;
                this.UpdateHighScoreText();   
            }
        }
    }
    private void UpdateScoreText(int pointsWon, bool pointsWonByMission){
        String newTextForScore = "";
        String scoreString = score.ToString();
        //we need to know if the current score is bigger than the limit score of digits in the game
        if(scoreString.Length <= this.numberOfDigitsInScore)
        {
            //the score did not surpass the digits used in game
            /*int numberEXtraZerosNeededInScore = numberOfDigitsInScore - scoreString.Length;
            for (int i = 0; i < numberEXtraZerosNeededInScore; i++)
            {
                newTextForScore += "0";
            }*/
            newTextForScore += scoreString;
        }
        else{
            //player already has surpassed the digits used in game. the points will change to maximum limit
            for (int j = 0; j < numberOfDigitsInScore; j++)
            {
                newTextForScore += "9";
            }
        }
       
        //Debug.Log("new text for score:" + newTextForScore);
        //now that we have the new text for the score, let's update the objects with the tag "score"
        GameObject [] scoreGameObjects = GameObject.FindGameObjectsWithTag("Score");
        foreach(GameObject aGameObject in scoreGameObjects)
        {
            TMP_Text aGameObjectText = aGameObject.GetComponent<TMP_Text>();
            aGameObjectText.SetText(newTextForScore);
        }
        
        if(pointsWon > 0 && pointsWonByMission == false)
        {
            //the player won points and it's not by a mission. let's update the Bonus points (+100, +200) 
            //let's update the bonus points text
            this.bonusScoreText.text = "+" + pointsWon;
            //and lets animate the bonus score text
            Animator bonusScoreAnimator = bonusScoreText.GetComponent<Animator>();
            bonusScoreAnimator.SetTrigger("UpdateScore");

        }
        else if (pointsWon > 0 && pointsWonByMission == true)
        {
            //the player won points and it's from a mission. let's update the Bonus points (+100, +200)
            //let's update the bonus mission points text
            this.bonusMissionScoreText.text = "+" + pointsWon;
            //and lets animate the bonus score text
            Animator bonusScoreAnimator = bonusMissionScoreText.GetComponent<Animator>();
            bonusScoreAnimator.SetTrigger("UpdateScore");
        }
    }

    /*private void SetBonusTextPosition()
    {
        // Position the bonus text next to the score text
        RectTransform scoreRectTransform = this.scoreText.GetComponent<RectTransform>();
        RectTransform bonusRectTransform = this.bonusScoreText.GetComponent<RectTransform>();

        // Calculate the X position based on the right edge of the score text
         float characterWidth = CalculateCharacterWidthOfScoreText();
        // Get information about the text in score
        TMP_TextInfo textInfo = scoreText.textInfo;

        float bonusXPosition = scoreRectTransform.rect.x + (textInfo.characterCount * characterWidth);

        // Set the anchored position of the bonus text
        bonusRectTransform.anchoredPosition = new Vector2(bonusXPosition, scoreRectTransform.anchoredPosition.y);
    }


    private float CalculateCharacterWidthOfScoreText()
    {
        // Get preferred values for a single character
        TMP_TextInfo textInfo = scoreText.textInfo;
        TMP_MeshInfo meshInfo = textInfo.meshInfo[0];
        float preferredWidth = scoreText.GetPreferredValues("A").x;
        // Approximate the character count based on the length of the vertices array
        int characterCount = meshInfo.vertices.Length / 4;
        // Calculate the average width of a single character
        float averageCharacterWidth = preferredWidth / characterCount;

        return averageCharacterWidth;
    }*/


    public void UpdateHighScoreText()
    {
        String newTextForScore = "";
        String scoreString = highScore.ToString();
         //we need to know if the current score is bigger than the limit score of digits in the game
        if(scoreString.Length <= this.numberOfDigitsInScore)
        {
            //the score did not surpass the digits used in game
            /*int numberEXtraZerosNeededInScore = numberOfDigitsInScore - scoreString.Length;
            for (int i = 0; i < numberEXtraZerosNeededInScore; i++)
            {
                newTextForScore += "0";
            }*/
            newTextForScore += scoreString;
        }
        else{
             //player already has surpassed the digits used in game. the points will change to maximum limit
            for (int j = 0; j < numberOfDigitsInScore; j++)
            {
                newTextForScore += "9";
            }
        }
        //now that we have the new text for the score, let's update the objects with the tag "HighScore"
        GameObject [] scoreGameObjects = GameObject.FindGameObjectsWithTag("HighScore");
        foreach(GameObject aGameObject in scoreGameObjects)
        {
            TMP_Text aGameObjectText = aGameObject.GetComponent<TMP_Text>();
            aGameObjectText.SetText(newTextForScore);
        }
    }

    public void ResetTheGame()
    {
        if (Steamworks.SteamClient.IsValid)
        {
            Debug.Log("Steam client is valid before resetting the game.");
            SteamworksManager.Instance.ShutdownSteamworks();
        }
        else
        {
            Debug.Log("Steam client not initialized before resetting the game.");
        }

        // Set the flag for Steamworks reinitialization
        SteamworksManager.Instance.SetNeedsSteamworksReinit();

        // Reload the scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    
    }

    public void UpdateMissionProgressAndPlaySFXClearLineOrMission(int numLinesCleared)
    {
        bool playerProgressedInMission = false;
        bool playerClearedMission = false;
        if (!PlayerPrefs.HasKey("difficultyLevel"))
        {
            PlayerPrefs.SetInt("difficultyLevel", 1);// 0 is easy, 1 is balanced, 2 is hard, 3 is practice
        }
        int difficultySelected = PlayerPrefs.GetInt("difficultyLevel");
        //Debug.Log("updating mission progress...");
        if(this.difficultyLevel == 1 || (this.difficultyLevel == 3 && difficultySelected == 1))//mission only updates if player is in balanced(flow) mode or training mode for flow mode
        {
                //Debug.Log("updating mission. player is in Balanced mode");
                bool playerHasAnActiveMission = this.missionManager.IsAMissionInProgress();
                if(playerHasAnActiveMission == true)
                {
                    //the player has accepted a current mission, therefore the mission is active
                    bool playerHasAdvancedInMission = this.missionManager.HasPlayerAdvancedInMission(numLinesCleared);
                    if(playerHasAdvancedInMission == true)
                    {
                        if(missionManager.IsThePlayerInProcessOfChangingMission() == false)
                        {
                            //Debug.Log("updating mission. player has advanced in current mission and it isn't in changing mission process");
                            this.missionManager.IncrementProgressMission(1);//player has advanced one step further
                            playerProgressedInMission = true;
                            if(this.missionManager.HasPlayerClearedWholeObjective() == true )
                            {
                                //the player cleared a whole objective and must get more points!
                                playerClearedMission = true;
                                this.missionsAccomplishedInWholeGame++;
                                int pointsWon = this.missionManager.GetCurrentMissionWorth();
                                this.UpdateScoreValue(pointsWon, 1);//the "1" here is just so that the score value updates text. it is counted as a single line cleared
                                this.UpdateScoreText(pointsWon, true);
                                //this.missionManager.AssignNewRandomMission();
                                StartCoroutine(this.missionManager.CompleteMission());
                            }
                        }
                    }
                }     
        }

        if(playerClearedMission == true)
        {
            this.audioManager.PlaySFX(audioManager.clearMissionSFX);
        }
        else if (playerProgressedInMission == true)
        {
            this.audioManager.PlaySFX(audioManager.progressMissionSFX);
        }
    }

    public int HowManyPointsIsScoreWorthIt(int howManyLinesCompleted, bool thoseArePointsOfMission)
    {
        if(howManyLinesCompleted > 0)
        {
             int pointsForLinesCompleted = 0;
            if(howManyLinesCompleted == 1)
            {
                pointsForLinesCompleted = 40;
            }
            else if (howManyLinesCompleted == 2)
            {
                pointsForLinesCompleted = 100; 
            }
            else if (howManyLinesCompleted == 3)
            {
                pointsForLinesCompleted = 300; 
            }
            else if (howManyLinesCompleted == 4)
            {
                pointsForLinesCompleted = 1200; 
            }
            int pointsWorthIt = pointsForLinesCompleted * (this.difficultyLevel + 1 + numberOfSpeedUps);
            if(thoseArePointsOfMission)
            {
                pointsWorthIt = pointsWorthIt * 2;//missions are worth double points
            }
            return pointsWorthIt;
        }
        else{
            return 0;
        }
    }

    public async void ShowLeaderboards()
    {
        this.gameOverPanel.SetActive(false);
        this.leaderboardsPanel.SetActive(true);
        await SteamworksManager.Instance.GetHighScoreAsync();
    }

    public void BackToGameOverScreen()
    {

        this.leaderboardsPanel.SetActive(false);
        this.gameOverPanel.SetActive(true);
    }

    public void SendDemographicSurvey(string demographicSurveyAnswer)
    {
        int gamesPlayed = PlayerPrefs.GetInt("gamesPlayed");
        if (Steamworks.SteamClient.IsValid == false)
        {
            SteamworksManager.Instance.ReInitializeSteamworks();
        }
        String playerSurveyLogCsvFileName = "player_data" + this.playerName + "_DemographicSurveyLog.csv";
        String playerDemographicSurveyLogFilePath = Path.Combine(Application.persistentDataPath, playerSurveyLogCsvFileName);
        String playerLogText = this.playerName + ";" + demographicSurveyAnswer;
        try
        {
            File.WriteAllText(playerDemographicSurveyLogFilePath, playerLogText);
            Debug.Log("CSV file written to: " + playerDemographicSurveyLogFilePath);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error writing CSV file: {ex.Message}");
        }
        string[] filepathsOfFilesToSend = new string[1];
        filepathsOfFilesToSend[0] = playerDemographicSurveyLogFilePath;
        PlayerLogEmailer.SendEmailNotTheEndOfTheGame(playerName, gamesPlayed, filepathsOfFilesToSend, false, true, false);
        //now, the player will fill a demographic survey, if he didn't yet
        
        HideDemographicsShowDispositionalOrHelpPanel();

    }

    public void MakeGameTimeAppearBriefly()
    {
        Debug.Log("Board//MakeGameTimeAppearBriefly() initiating");
        if(this.timerEasyMode != null && timerEasyMode.activeSelf != true)
        {
            this.timerEasyMode.SetActive(true);
        }
        Debug.Log("Board//MakeGameTimeDissappearAgain() animation will start");
        Animator animatorForWarningPlaseFillSurvey = this.timerEasyMode.GetComponent<Animator>();
        animatorForWarningPlaseFillSurvey.SetTrigger("makeTimerAppearBriefly");

    }

    

    private void EmailSentCallback(bool success)
    {
        if(success)
        {
            this.canPlayerReturnToMainMenu = true;
        }
    }

    public void ReturnToMainMenuAfterQuitGame()
    {
        if(this.canPlayerReturnToMainMenu)
        {

            Time.timeScale = 1;
            AudioListener.pause = false;
            SceneManager.LoadScene(nameSceneOfMainMenu);
        }
        else
        {
            this.audioManager.PlaySFX(this.audioManager.errorSFX);
        }
    }







}
