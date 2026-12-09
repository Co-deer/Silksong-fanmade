using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PenumbraFollow : MonoBehaviour
{

    public Transform friend;
    private int movespeed;
    
    public float distancia;
    public float limiteDistancia;
    public int speed;
    public Rigidbody rb;
    private MaquinaDeEstados maquinaDeEstados;
// Use this for initialization
    void Start()
    {
        friend = GameObject.FindGameObjectWithTag("Player").transform;
        speedup();
        maquinaDeEstados = GetComponent<MaquinaDeEstados>();
    }

// Update is called once per frame
    void Update()
    {

        transform.LookAt(friend);
        Vector3 eulerAngles = transform.rotation.eulerAngles;
        eulerAngles.x = 0;
        eulerAngles.z = 0;
        transform.rotation = Quaternion.Euler(eulerAngles);

        distancia = Vector3.Distance(transform.position, friend.position);

        
    
        if (distancia > limiteDistancia)
        {
            
        
        rb.drag = 0;
        rb.AddRelativeForce(0, 0, movespeed);

        }
    
      else
    {
        rb.drag = 2f;
    }
            
               

    }

    public void OnTriggerStay(Collider other)
    {


    if (other.tag == "Player")
    {
        movespeed = 0;
    }

    }
    public void OnTriggerExit(Collider other)
    {
    speedup();
    }

    public void speedup()
    {
    movespeed = speed;
    }

    public void walk()
    {
        

        if (distancia > limiteDistancia)
        {
            
        
        rb.drag = 0;
        rb.AddRelativeForce(0, 0, movespeed);

        }
    
        else
        {
        rb.drag = 2f;
        }

    }

    //el problemas es que nesecito que umbra cuando llegue a cierta disctancia siga a chapu
    //cuando entre mas cerca deje de seguirlo
    //cuando salga de cierta distancia vuelva a segurilo

        
    
}




