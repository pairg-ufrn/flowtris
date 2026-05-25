using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeaderboardEntry
{
    private int leaderboardGlobalRank;
    private int leaderboardScore;
    private string leaderboardUsername;

    public LeaderboardEntry(int leaderboardEntry, int leaderboardScore, string leaderboardUsername)
    {
        this.leaderboardGlobalRank = leaderboardEntry;
        this.leaderboardScore = leaderboardScore;
        this.leaderboardUsername = leaderboardUsername;
    }

    public int GetLeaderboardEntry()
    {
        return this.leaderboardGlobalRank;
    }

    public int GetLeaderboardScore()
    {
        return this.leaderboardScore;
    }
    public string GetLeaderboardUsername()
    {
        return this.leaderboardUsername;
    }
}
