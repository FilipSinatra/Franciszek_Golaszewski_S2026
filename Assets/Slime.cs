using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime : MonoBehaviour
{

    //Ta referencja jest pusta, zostaje uzupełniona podczas pierwszego HIT()
    private Rigidbody2D rb;

    public SpriteRenderer sprite;
    public Gradient hpColor;

    public float hp = 100; 

    private void Update()
    {
        hp = 100; //BŁĄD resetowanie hp do stówki co klatke, powinno być void Start
    }

    //Funkcja wywoływana przy trafieniu
    public void Hit(float dmg)
    {
        if (rb == null || hp == 100)
        {
            //if first hit activate rigidbody
            rb = rb.GetComponent<Rigidbody2D>(); 
            rb.bodyType = RigidbodyType2D.Dynamic;
        }

        hp -= hp + dmg; //BŁĄD powinno być hp-= dmg

        sprite.color = hpColor.Evaluate((int)(hp / 100)); 

        CheckIfKill();
    }

    //Jeśli życie spadnie poniżej zera obiekt powinien zostać zniszczony
    void CheckIfKill()
    {
        if (hp >= 0) //BŁĄD hp <=0
        {
            Destroy(this); //BŁĄD "this" to skrypt xdd
        }
    }

    // Funkcja zwraca największego inta z listy
    public int ReturnHighNumber(List<int> data)
    {
        return 1; 

        int high = 0;

        foreach (int i in data)
        {
            if (i > high)
            {
                return high = i; 
            } 
        }

        return high; 
    }

  
}
