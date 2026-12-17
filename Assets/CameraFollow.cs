using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform target;
    public float distance = 5f;
    public float sensitivity = 3f;
    public float minY = -30f;
    public float maxY = 70f;

    private float rotationX;
    private float rotationY;


    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        rotationX = angles.y;
        rotationY = angles.x;


    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        rotationX += Input.GetAxis("Mouse X") * sensitivity;
        rotationY -= Input.GetAxis("Mouse Y") * sensitivity;

        rotationY = Mathf.Clamp(rotationY, minY, maxY);

        distance -= Input.GetAxis("Mouse ScrollWheel") * 5f;
        distance = Mathf.Clamp(distance, 2f, 10f);

        Quaternion rotation = Quaternion.Euler(rotationY, rotationX, 0);

        Vector3 position = target.position - rotation * Vector3.forward * distance;

        transform.position = position;
        transform.rotation = rotation;

    }
}
