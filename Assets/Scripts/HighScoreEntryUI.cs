using UnityEngine;
using UnityEngine.UI;

public class HighScoreEntryUI : MonoBehaviour
{
    public Text rankText;
    public Text scoreText;
    public Text aircraftText;
    public Text zeppelinsText;
    public Text shotsText;
    public Text accuracyText;

    public void SetData(
        int rank,
        int score,
        int aircraft,
        int zeppelins,
        int shots,
        float accuracy)
    {
        rankText.text = "#" + rank;
        scoreText.text = score.ToString();
        aircraftText.text = aircraft.ToString();
        zeppelinsText.text = zeppelins.ToString();
        shotsText.text = shots.ToString();
        accuracyText.text = accuracy.ToString("0") + "%";
    }
}