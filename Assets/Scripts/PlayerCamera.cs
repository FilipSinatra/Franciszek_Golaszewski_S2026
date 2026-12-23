using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Camera Follow")]
    public Transform player;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("Camera Zoom")]
    public float smallZoom = 4.7f;
    public float mediumZoom = 5f;
    public float largeZoom = 6f;
    public float zoomSmoothSpeed = 4f;

    private Camera cam;
    private PlayerTransformation transformation;

    void Start()
    {
        cam = GetComponent<Camera>();
        transformation = player.GetComponent<PlayerTransformation>();
    }

    void LateUpdate()
    {
        FollowPlayer();
        UpdateZoom();
    }

    void FollowPlayer()
    {
        Vector3 targetPosition = player.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }

    void UpdateZoom()
    {
        float targetZoom = mediumZoom;

        switch (transformation.CurrentForm)
        {
            case 1:
                targetZoom = smallZoom;
                break;

            case 2:
                targetZoom = mediumZoom;
                break;

            case 3:
                targetZoom = largeZoom;
                break;
        }

        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            zoomSmoothSpeed * Time.deltaTime
        );
    }
}
