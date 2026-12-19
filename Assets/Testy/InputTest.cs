using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputTest : MonoBehaviour
{
    public float speed = 5;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
        {
          
            transform.position = new Vector3(transform.position.x + Input.GetAxis("Horizontal") * speed * Time.deltaTime, transform.position.y + Input.GetAxis("Vertical") * speed * Time.deltaTime, transform.position.z);
            // mo¿na zamiast wpisywaæ Input.GetAxis za ka¿dym razem wpisaæ linie kodu "float horizontal = Input.GetAxis("Horizontal") i wtedy w linijce 21 mo¿emy mno¿yæ przez "horizontal"
        }
    }



    private void OnMouseEnter()
    {
        
    }

    private void OnMouseExit()
    {
        
    }
}
