using Steamworks;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class SteamworksManager : MonoBehaviour
{
    private static SteamworksManager instance;

    // Singleton instance property
    public static SteamworksManager Instance
    {
        get { return instance; }
    }

    private bool needsSteamworksReinit = false;
    private bool isConnectedToInternet;

    private void Awake()
    {
        // Implement Singleton pattern
        if (instance == null)
        {
            try
            {
                Steamworks.SteamClient.Init(2727590);
                Debug.Log("SteamworksManager//Steamworks client initialized for user: " + Steamworks.SteamClient.Name);
            }
            catch (System.Exception e)
            {
                Debug.Log(e);
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Destroy redundant instances
            Destroy(gameObject);

            // Re-initialize Steamworks if the script is attached to a new instance
            if (Steamworks.SteamClient.IsValid == false)
            {
                try
                {
                    Steamworks.SteamClient.Init(2727590);
                    Debug.Log("SteamworksManager//Steamworks client re-initialized for user: " + Steamworks.SteamClient.Name);
                    Debug.Log("After Steamworks Initialization. IsValid: " + Steamworks.SteamClient.IsValid);
                }
                catch (System.Exception e)
                {
                    Debug.Log(e);
                }
            }

            // Check if Steamworks needs reinitialization after the scene has loaded
            if (needsSteamworksReinit)
            {
                ReInitializeSteamworks();
                needsSteamworksReinit = false;
            }
        }
    }

    private void Update()
    {
        // Regularly call Steamworks callbacks to handle events
        Steamworks.SteamClient.RunCallbacks();
    }

    private void OnDestroy()
    {
        // Ensure Steam is properly shut down when the GameObject is destroyed
        Steamworks.SteamClient.Shutdown();
    }

    // Additional method to explicitly shut down Steamworks
    public void ShutdownSteamworks()
    {
        Steamworks.SteamClient.Shutdown();
    }

    // Additional method to reinitialize Steamworks
    public void ReInitializeSteamworks()
    {
        Debug.Log("Before Steamworks ReInitialization. IsValid: " + Steamworks.SteamClient.IsValid);
        try
        {
            Steamworks.SteamClient.Init(2727590);
            Debug.Log("SteamworksManager//Steamworks client re-initialized for user: " + Steamworks.SteamClient.Name);
            Debug.Log("After Steamworks Initialization. IsValid: " + Steamworks.SteamClient.IsValid);
        }
        catch (System.Exception e)
        {
            Debug.Log(e);
        }
    }

    // Method to set the flag for Steamworks reinitialization
    public void SetNeedsSteamworksReinit()
    {
        needsSteamworksReinit = true;
    }

    public async void UpdateHighScoreAsync(int newHighScore)
    {
        Debug.Log("updating high score to steamworks...");
        var leaderboard = await Steamworks.SteamUserStats.FindLeaderboardAsync("high_score");
        if (leaderboard != null)
        {
            var leaderboardValue = leaderboard.Value;
            await leaderboardValue.SubmitScoreAsync(newHighScore);
            Debug.Log("finished updating high score to steamworks. new high score = " + newHighScore);
        }
        else
        {
            Debug.Log("error when updating high score: taskLeadrboard not found and it's null");
        }
    }

    public async Task GetHighScoreAsync()
    {
        Debug.Log("start process of getting high score");
        var leaderboard = await Steamworks.SteamUserStats.FindLeaderboardAsync("high_score");
        if (leaderboard != null)
        {
            var globalScores = await leaderboard.Value.GetScoresAsync(20);
            Debug.Log("getting global scores in leaderboard...");
            if(globalScores != null)
            {
                int indexLeaderboardEntries = 1;
                foreach (var e in globalScores)
                {
                    Debug.Log($"{e.GlobalRank}: {e.Score} {e.User}");
                    int globalRank = e.GlobalRank;
                    int score = e.Score;
                    String leaderboardUser = e.User.Name;
                    GameObject leaderboardEntry = GameObject.Find("LeaderboardEntry" + indexLeaderboardEntries);
                    if(leaderboardEntry != null)
                    {
                        TMP_Text textOfLeaderBoardEntry = leaderboardEntry.GetComponent<TMP_Text>();
                        if(textOfLeaderBoardEntry != null)
                        {
                            textOfLeaderBoardEntry.text = globalRank + " - " + leaderboardUser + " - " + score;
                        }
                        else
                        {
                            Debug.Log("error getting global scores in leaderboard: gameobject of name " + "LeaderboardEntry" + indexLeaderboardEntries + "does not have a TMPT_Text");
                        }
                    }
                    else
                    {
                        Debug.Log("error getting global scores in leaderboard: gameobject of name " + "LeaderboardEntry" + indexLeaderboardEntries + "does not exist");
                    }
                    LeaderboardEntry oneLeaderBoardEntry = new LeaderboardEntry(globalRank, score, leaderboardUser);
                    indexLeaderboardEntries++;
                }
                while (indexLeaderboardEntries < 21)
                {
                    GameObject leaderboardEntry = GameObject.Find("LeaderboardEntry" + indexLeaderboardEntries);
                    if (leaderboardEntry != null)
                    {
                        TMP_Text textOfLeaderBoardEntry = leaderboardEntry.GetComponent<TMP_Text>();
                        if (textOfLeaderBoardEntry != null)
                        {
                            textOfLeaderBoardEntry.text = "";
                        }
                        else
                        {
                            Debug.Log("error getting global scores in leaderboard: gameobject of name " + "LeaderboardEntry" + indexLeaderboardEntries + "does not have a TMPT_Text");
                        }
                    }
                    else
                    {
                        Debug.Log("error getting global scores in leaderboard: gameobject of name " + "LeaderboardEntry" + indexLeaderboardEntries + "does not exist");
                    }

                    indexLeaderboardEntries++;
                }
                Debug.Log("finished getting leaderboard entries");
            }
            else
            {
                Debug.Log("error when getting high score: eaderboard.Value.GetScoresAsync(20) is null");
            }
       

        }
        else
        {
            Debug.Log("error when getting high score: var leaderboard not found and it's null");
        }

        //now let's just fix a little bug on getting leaderboard: the scrollbar needs to be set to 0
        /*GameObject scrollbarLeaderboards = GameObject.Find("ScrollbarLeaderboards");
        if(scrollbarLeaderboards != null)
        {
            scrollbarLeaderboards.GetComponent<Scrollbar>().value = 0;
            Debug.Log("scrollbar set value to " + scrollbarLeaderboards.GetComponent<Scrollbar>().value);
        }
        else
        {
            Debug.Log("error GetHighScoreAsync(): ScrollbarLeaderboards game object not found");
        }*/
    }
}