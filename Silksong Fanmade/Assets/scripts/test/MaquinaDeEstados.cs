using UnityEngine;
using System.Collections;

public class MaquinaDeEstados : MonoBehaviour {

    
    public MonoBehaviour EstadoAtaque; 

    public MonoBehaviour EstadoPersecucion;

    public MonoBehaviour EstadoInicial;


    private MonoBehaviour estadoActual;

    private Vector3 targetPosition;
    private bool isMoving = false;

    void Start () 
    {
        ChangeState(EstadoInicial);
	}

    void Update()
    {
     if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                targetPosition = hit.point;

                if (hit.collider.CompareTag("WalkableSurface"))
                {
                    targetPosition.y += 0.4f;
                }

                isMoving = true;
                transform.LookAt(targetPosition);

                ChangeState(EstadoAtaque);
            }
        }
    }


    public void ChangeState(MonoBehaviour nuevoEstado)
    {
        if(estadoActual!=null) estadoActual.enabled = false;
        estadoActual = nuevoEstado;
        estadoActual.enabled = true;
    }

    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(targetPosition, 0.2f);
    }

}
