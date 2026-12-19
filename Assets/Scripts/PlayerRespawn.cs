using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawn : MonoBehaviour
{
    public float deathHeight = -10f;

    private bool gameEnded;
    private bool isRestarting;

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
        GetComponent<SpriteRenderer>().color = Color.red;
    }

    public void Win()
    {
        if (gameEnded)
        {
            return;
        }

        StopPlayer();
        GetComponent<SpriteRenderer>().color = Color.green;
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
