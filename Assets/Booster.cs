using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Booster : MonoBehaviour
{
    public float str = 10;
    private void OnTriggerEnter(Collider other)
    {
       
        
        if (other.attachedRigidbody != null)
        {
            other.attachedRigidbody.AddForce(other.transform.forward * str, ForceMode.VelocityChange);
        }
    }
}
