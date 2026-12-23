using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTransformation : MonoBehaviour
{
    public LayerMask obstacleLayer;
    public ParticleSystem transformationEffect;

    public int CurrentForm { get; private set; } = 2;

    private PlayerMovement movement;
    private Rigidbody2D rb;
    private int requestedForm;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            requestedForm = 1;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            requestedForm = 2;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            requestedForm = 3;
        }
    }

    void FixedUpdate()
    {
        if (requestedForm == 1)
        {
            ChangeForm(1, 0.5f, 8f, 13f, 0.5f);
        }
        else if (requestedForm == 2)
        {
            ChangeForm(2, 1f, 5f, 10f, 1f);
        }
        else if (requestedForm == 3)
        {
            ChangeForm(3, 1.6f, 3f, 7f, 4f);
        }

        requestedForm = 0;
    }

    void ChangeForm(int form, float size, float speed,
                    float jump, float mass)
    {
        if (form == CurrentForm)
        {
            return;
        }

        float currentSize = transform.localScale.y;
        float difference = (size - currentSize) / 2f;

        Vector2 newPosition = rb.position
                            + Vector2.up * difference;

        if (size > currentSize)
        {
            Vector2 checkSize = Vector2.one * (size - 0.04f);

            if (Physics2D.OverlapBox(
                newPosition, checkSize, 0f, obstacleLayer))
            {
                return;
            }
        }

        movement.PreserveMomentumUntilLanding();

        Vector2 savedVelocity = rb.velocity;

        transform.localScale = new Vector3(size, size, 1f);
        rb.position = newPosition;

        movement.moveSpeed = speed;
        movement.jumpForce = jump;
        rb.mass = mass;

        rb.velocity = savedVelocity;

        CurrentForm = form;

        PlayTransformationEffect();
    }

    void PlayTransformationEffect()
    {
        if (transformationEffect != null)
        {
            transformationEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            transformationEffect.Play();
        }
    }
}
