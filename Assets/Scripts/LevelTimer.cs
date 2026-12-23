using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text recordText;

    private float startTime;
    private int currentTime;
    private int bestTime;

    private bool timerStarted;
    private bool timerFinished;

    private string recordKey;
    public bool IsNewRecord { get; private set; }
    public string FinalTime => FormatTime(currentTime);
    void Start()
    {
        recordKey = "BestTime_" +
            SceneManager.GetActiveScene().name;

        bestTime = PlayerPrefs.GetInt(recordKey, -1);

        UpdateUI();
    }

    void Update()
    {
        if (timerFinished)
            return;

        if (!timerStarted && HasPlayerInput())
        {
            timerStarted = true;
            startTime = Time.time;
        }

        if (timerStarted)
        {
            UpdateTime();
            UpdateUI();
        }
    }

    bool HasPlayerInput()
    {
        return Input.GetAxisRaw("Horizontal") != 0
            || Input.GetKeyDown(KeyCode.Space)
            || Input.GetKeyDown(KeyCode.Alpha1)
            || Input.GetKeyDown(KeyCode.Alpha2)
            || Input.GetKeyDown(KeyCode.Alpha3);
    }

    void UpdateTime()
    {
        currentTime = Mathf.FloorToInt(
            (Time.time - startTime) * 100f
        );
    }

    public void FinishRun(bool won)
    {
        if (timerFinished)
            return;

        if (timerStarted)
            UpdateTime();

        timerFinished = true;
        IsNewRecord = false;

        if (won && timerStarted)
        {
            if (bestTime < 0 || currentTime < bestTime)
            {
                IsNewRecord = true;

                bestTime = currentTime;

                PlayerPrefs.SetInt(recordKey, bestTime);
                PlayerPrefs.Save();
            }
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        timerText.text = FormatTime(currentTime);

        if (bestTime < 0)
            recordText.text = "BEST --:--.--";
        else
            recordText.text = "BEST " +
                FormatTime(bestTime);
    }

    string FormatTime(int time)
    {
        int minutes = time / 6000;
        int seconds = (time / 100) % 60;
        int centiseconds = time % 100;

        return $"{minutes:00}:{seconds:00}.{centiseconds:00}";
    }
}
