using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateNameController : MonoBehaviour
{
    public static int dimension;
    public static string difficulty;
    public static float millisecondsTaken;
    public static bool periodValidityIndicator = true;
    public static bool timeIndicator = true;
    public static bool LoadDailyPuzzle = false;
    public static int date_of_last_puzzle;
    public static int month_of_last_puzzle;
    public static int year_of_last_puzzle;
    public static bool is4Solved;
    public static bool is6Solved;
    public static bool is8Solved;
    public static bool isPlayGamesConnected = false;
    public static string LeaderboardID4easy = "CgkIrO6vwNkBEAIQAQ";
    public static string LeaderboardID4medium = "CgkIrO6vwNkBEAIQAg";
    public static string LeaderboardID4hard = "CgkIrO6vwNkBEAIQAw";
    public static string LeaderboardID6easy = "CgkIrO6vwNkBEAIQBA";
    public static string LeaderboardID6medium = "CgkIrO6vwNkBEAIQBQ";
    public static string LeaderboardID6hard = "CgkIrO6vwNkBEAIQBg";
    public static string LeaderboardID8easy = "CgkIrO6vwNkBEAIQBw";
    public static string LeaderboardID8medium = "CgkIrO6vwNkBEAIQCA";
    public static string LeaderboardID8hard = "CgkIrO6vwNkBEAIQCQ";
}
