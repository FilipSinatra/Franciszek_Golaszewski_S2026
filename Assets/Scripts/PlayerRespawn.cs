using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerRespawn : MonoBehaviour
{
    public float deathHeight = -10f;
    public TMP_Text resultText;

    private bool gameEnded;
    private bool isRestarting;

    void Start()
    {
        if (resultText != null)
        {
            resultText.text = "";
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartLevel();
        }

        if (!gameEnded && transform.position.y < deathHeight)
        {
            Die();
        }
    }

    public void Die()
    {
        if (gameEnded)
        {
            return;
        }

        StopPlayer();

        GetComponentInChildren<SpriteRenderer>().color = Color.red;

        ShowResult("UMAR£EŒ!\nNacisnij R, aby sprobowac ponownie");
    }

    public void Win()
    {
        if (gameEnded)
        {
            return;
        }

        StopPlayer();

        GetComponentInChildren<SpriteRenderer>().color = Color.green;

        ShowResult("UDA£O SIÊ!\nNacisnij R, aby zagrac ponownie");
    }

    void ShowResult(string message)
    {
        if (resultText != null)
        {
            resultText.text = message;
        }
    }

    void StopPlayer()
    {
        gameEnded = true;

        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerTransformation>().enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        rb.velocity = Vector2.zero;
        rb.simulated = false;
    }

    public void RestartLevel()
    {
        if (isRestarting)
        {
            return;
        }

        isRestarting = true;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
