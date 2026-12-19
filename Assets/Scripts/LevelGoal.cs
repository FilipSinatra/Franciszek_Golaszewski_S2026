using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerRespawn player =
            other.GetComponent<PlayerRespawn>();

        if (player != null)
        {
            player.Win();
        }
    }
}
