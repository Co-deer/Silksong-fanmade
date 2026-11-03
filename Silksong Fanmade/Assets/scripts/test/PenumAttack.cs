using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PenumAttack : MonoBehaviour
{
    public float speed = 5.0f;

    public void Update() {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
       
       
        if (Input.GetMouseButton(0)) {
            Physics.Raycast(ray, out hit);
        
            this.transform.LookAt(hit.point);
            
            
            this.transform.Translate(Vector3.forward * Time.deltaTime * this.speed);
            
        }
    }

}
