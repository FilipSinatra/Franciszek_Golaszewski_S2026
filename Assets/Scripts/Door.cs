using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public PressurePlate pressurePlate;

    private BoxCollider2D doorCollider;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        doorCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        if (pressurePlate.IsPressed)
        {
            SetDoorOpen(true);
        }
        else if (IsDoorwayClear())
        {
            SetDoorOpen(false);
        }
    }

    void SetDoorOpen(bool open)
    {
        doorCollider.enabled = !open;
        spriteRenderer.enabled = !open;
    }

    bool IsDoorwayClear()
    {
        Vector2 center =
            transform.TransformPoint(doorCollider.offset);

        Vector2 size = Vector2.Scale(
            doorCollider.size,
            transform.lossyScale
        );

        Collider2D[] objects = Physics2D.OverlapBoxAll(
            center, size, 0f
        );

        foreach (Collider2D obj in objects)
        {
            if (obj.GetComponent<PlayerTransformation>() != null
                || obj.GetComponent<PushableObject>() != null)
            {
                return false;
            }
        }

        return true;
    }
}
