using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class Hazard : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerRespawn player =
            other.GetComponent<PlayerRespawn>();

        if (player != null)
        {
            player.Die();
        }
    }
}
