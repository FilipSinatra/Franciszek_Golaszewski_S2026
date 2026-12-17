using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wheel : MonoBehaviour
{
    //Czy kolo skreca
    public bool canSteer;
    //WheelCollider
    public WheelCollider collider;
    //reprezentacja graficzna
    public Transform render;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        if (canSteer)
        {
            render.localEulerAngles = new Vector3(render.localEulerAngles.x, collider.steerAngle - render.localEulerAngles.z, render.localEulerAngles.z);
        }
        render.Rotate(collider.rpm / 60 * 360 * Time.deltaTime, 0, 0);
    }

}
