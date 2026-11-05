using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inputtest2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        transform.position = new Vector3(
            transform.position.x + (mouse.x - transform.position.x) * 5 * Time.deltaTime * Input.GetAxisRaw("Jump"),
            transform.position.y + (mouse.y - transform.position.y) * 5 * Time.deltaTime * Input.GetAxisRaw("Jump"),
            transform.position.z
        );
    }
}

