using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public bool stayActivated = true;

    public bool IsPressed { get; private set; }

    private SpriteRenderer spriteRenderer;

    private List<Collider2D> objectsOnPlate =
        new List<Collider2D>();

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetPressed(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!objectsOnPlate.Contains(other))
        {
            objectsOnPlate.Add(other);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        objectsOnPlate.Remove(other);
    }

    void FixedUpdate()
    {
        if (stayActivated && IsPressed)
        {
            return;
        }

        bool pressed = false;

        foreach (Collider2D obj in objectsOnPlate)
        {
            if (obj == null)
            {
                continue;
            }

            PlayerTransformation player =
                obj.GetComponent<PlayerTransformation>();

            PushableObject box =
                obj.GetComponent<PushableObject>();

            if ((player != null && player.CurrentForm == 3)
                || box != null)
            {
                pressed = true;
                break;
            }
        }

        SetPressed(pressed);
    }

    void SetPressed(bool pressed)
    {
        IsPressed = pressed;

        if (IsPressed)
        {
            spriteRenderer.color = Color.green;
        }
        else
        {
            spriteRenderer.color = Color.red;
        }
    }
}
