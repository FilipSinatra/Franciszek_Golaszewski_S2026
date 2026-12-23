using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Breakable : MonoBehaviour
{
    private bool isBroken;

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryBreak(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        TryBreak(collision);
    }

    void TryBreak(Collision2D collision)
    {
        if (isBroken)
            return;

        PlayerTransformation player =
            collision.gameObject.GetComponent<PlayerTransformation>();

        if (player == null || player.CurrentForm != 3)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (Mathf.Abs(collision.GetContact(i).normal.x) > 0.6f)
            {
                isBroken = true;
                Destroy(gameObject);
                return;
            }
        }
    }
}
