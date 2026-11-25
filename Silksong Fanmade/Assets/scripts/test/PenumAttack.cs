using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;


public class PenumAttack : MonoBehaviour
{
    private MaquinaDeEstados maquinaDeEstados;

    public float speed = 5f;
    private Vector3 targetPosition;
    private bool isMoving = false;

    void Start()
    {
        //targetPosition = transform.position;
        maquinaDeEstados = GetComponent<MaquinaDeEstados>();
    }

    void Update()
    {
        /* if (Input.GetMouseButtonDown(0))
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

                //maquinaDeEstados.ChangeState(MaquinaDeEstados.);
            }
        } */

        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                isMoving = false;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(targetPosition, 0.2f);
    }
}



