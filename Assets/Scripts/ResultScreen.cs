using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ResultScreen : MonoBehaviour
{
    public GameObject resultPanel;

    public TMP_Text resultText;
    public TMP_Text finalTimeText;
    public TMP_Text newRecordText;

    public Color winColor =
        new Color32(81, 200, 120, 255);

    public Color loseColor =
        new Color32(230, 83, 83, 255);

    void Awake()
    {
        resultPanel.SetActive(false);
    }

    public void ShowResult(bool won, LevelTimer timer)
    {
        resultText.text = won ? "WYGRANA" : "PRZEGRANA";
        resultText.color = won ? winColor : loseColor;

        finalTimeText.text = timer != null
            ? "CZAS " + timer.FinalTime
            : "CZAS --:--.--";

        bool newRecord = won
            && timer != null
            && timer.IsNewRecord;

        newRecordText.gameObject.SetActive(newRecord);

        resultPanel.SetActive(true);
    }
}
