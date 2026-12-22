using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Triggger : MonoBehaviour
{

    [SerializeField] raycaster rayw; 
    [SerializeField] Skill2 s2;
    public float fireRate = 1;
    public float nextFire;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && Time.time > nextFire)
        {
            
            nextFire = Time.time + fireRate;
            Party();

        }
       

        if (Input.GetKeyDown(KeyCode.Q))
        {
           SecondParty();
        }
    }

    public void Party()
    {
        rayw.Raywizard();

    }

     public void SecondParty()
    {
        s2.Effect();

    }
}
