using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushableObject : MonoBehaviour
{
    public PlayerTransformation player;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (player.CurrentForm == 3)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);

            rb.constraints = RigidbodyConstraints2D.FreezeRotation
                           | RigidbodyConstraints2D.FreezePositionX;
        }
    }
}
