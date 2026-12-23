using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    public Transform visual;
    public float transitionTime = 0.1f;

    private float visualSize;
    private float sizeVelocity;

    void Awake()
    {
        visualSize = transform.localScale.y;
    }

    void LateUpdate()
    {
        float targetSize = transform.localScale.y;

        visualSize = Mathf.SmoothDamp(
            visualSize,
            targetSize,
            ref sizeVelocity,
            transitionTime
        );

        float scaleRatio = visualSize / targetSize;

        visual.localScale = new Vector3(
            scaleRatio,
            scaleRatio,
            1f
        );

        visual.localPosition = new Vector3(
            0f,
            (scaleRatio - 1f) / 2f,
            0f
        );
    }
}
