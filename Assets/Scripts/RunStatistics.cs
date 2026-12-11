
using System;
using UnityEngine;

[Serializable]
public class RunStatistics
{
    public int score;
    public int aircraftDestroyed;
    public int zeppelinsDestroyed;
    public int shotsFired;
    public int successfulHits;

    public float Accuracy
    {
        get
        {
            if (shotsFired == 0)
                return 0f;

            return Mathf.Clamp(
                (float)successfulHits / shotsFired * 100f,
                0f, 100f
            );
        }
    }

    public string GetReport()
    {
        return
            "Final Score: " + score + "\n\n" +
            "Aircraft Destroyed: " + aircraftDestroyed + "\n" +
            "Zeppelins Destroyed: " + zeppelinsDestroyed + "\n" +
            "Shots Fired: " + shotsFired + "\n" +
            "Successful Hits: " + successfulHits + "\n" +
            "Accuracy: " + Accuracy.ToString("F1") + "%";
    }
}
