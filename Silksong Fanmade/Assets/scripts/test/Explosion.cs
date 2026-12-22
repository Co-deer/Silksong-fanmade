using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private float triggerForce = 0.5f;
    [SerializeField] private float explosionRadius = 5;
    [SerializeField] private float explosionForce = 500;
    [SerializeField] private GameObject particles;

    private void OCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude >= triggerForce)
        {
            var objetosAlrededor = Physics.OverlapSphere(transform.position, explosionRadius);

            foreach (var obj in objetosAlrededor)
            {
                var rb = obj.GetComponent<Rigidbody>();
                if (rb == null) continue;

                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);

            }

            Instantiate(particles,transform.position,Quaternion.identity);
            

        }
    }
}
