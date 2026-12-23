using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class ParallaxLayer : MonoBehaviour
{
    public Transform cameraTransform;

    [Range(0f, 1f)]
    public float parallaxFactor = 0.5f;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;

    void Start()
    {
        startPosition = transform.position;
        cameraStartPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 cameraMovement =
            cameraTransform.position - cameraStartPosition;

        transform.position = startPosition + new Vector3(
            cameraMovement.x * parallaxFactor,
            cameraMovement.y * parallaxFactor,
            0f
        );
    }
}
