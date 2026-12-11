using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LeaderboardData
{
    public List<RunStatistics> records =
        new List<RunStatistics>();
}

public static class Leaderboard
{
    private const string SaveKey = "AeroAceLeaderboard";
    private const int MaxRecords = 5;

    public static LeaderboardData Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");

        if (string.IsNullOrEmpty(json))
            return new LeaderboardData();

        LeaderboardData data =
            JsonUtility.FromJson<LeaderboardData>(json);

        if (data == null || data.records == null)
            return new LeaderboardData();

        return data;
    }

    public static void SaveResult(RunStatistics result)
    {
        LeaderboardData data = Load();

        data.records.Add(result);

        data.records.Sort((a, b) =>
        {
            int comparison = b.score.CompareTo(a.score);

            if (comparison != 0)
                return comparison;

            return b.Accuracy.CompareTo(a.Accuracy);
        });

        if (data.records.Count > MaxRecords)
        {
            data.records.RemoveRange(
                MaxRecords,
                data.records.Count - MaxRecords
            );
        }

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }
}
