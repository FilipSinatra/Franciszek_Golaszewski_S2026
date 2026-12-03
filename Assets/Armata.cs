using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Armata : MonoBehaviour
{
    public GameObject pociskRef;
    public Transform shootPoint;


    public float speed = 10;

    public float rotateSpeed = 90;


    public float maxForce = 10;
    [SerializeField] private float force;
    public float deltaForce = 5;

    //Feddback
    public Transform feedback;

    // Update is called once per frame
    void Update()
    {
        //obracanie
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));


        if (Input.GetKey(KeyCode.Space) && force < maxForce)
        {
            force += Time.deltaTime * deltaForce;
        }


        //strzelanie
        if (Input.GetKeyUp(KeyCode.Space))
        {
            GameObject spawned = Instantiate(pociskRef, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawned.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(transform.up * speed * force, ForceMode2D.Impulse);

            force = 0;
        }


        feedback.localScale = new Vector3(force / maxForce, feedback.localScale.y, feedback.localScale.z);
    }
}