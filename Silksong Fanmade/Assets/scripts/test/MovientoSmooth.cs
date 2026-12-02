using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovientoSmooth : MonoBehaviour
{

    private Vector3 input;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float speed = 5;
    [SerializeField] private float turnSpeed = 360;
    
     void Update()
    {
        GatherInput();
        Look();
    }

    void FixedUpdate()
    {
        Move();
    }
    void GatherInput()
    {
        
        input = new Vector3 (Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));

    }

    void Look()
    {
        if (input != Vector3.zero){

        var matrix = Matrix4x4.Rotate(Quaternion.identity);

        var skewedInput = matrix.MultiplyPoint3x4(input);    

        var relative = (transform.position + skewedInput) - transform.position;
        
        var rot = Quaternion.LookRotation(relative,Vector3.up);
        
        transform.rotation = Quaternion.RotateTowards(transform.rotation,rot,turnSpeed *Time.deltaTime);
        }
    }

    void Move()
    {
        
        rb.MovePosition(transform.position + (transform.forward * input.magnitude) * speed * Time.deltaTime);

    }
    void Start()
    {
        
    }

    
   
}
