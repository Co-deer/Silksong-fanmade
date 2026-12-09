using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MDeEstadoE : MonoBehaviour
{
    
    [Range(0,50)] [SerializeField] float attackRange = 5, sightRange = 20, timeBetweenAttacks = 3;

    private NavMeshAgent thisEnemy;
    public Transform PlayerPos;

    private bool isAttacking; //if the is currectly attacking

    private void Start()
    {
        thisEnemy = GetComponent<NavMeshAgent>();
        
    }

    private void Update()
    {
        //distancia entre le jugador y el enemigo
        float distanceFromPlayer = Vector3.Distance(PlayerPos.position, this.transform.position);

        if (distanceFromPlayer <= sightRange && distanceFromPlayer > attackRange)
        {
            isAttacking= false;
            thisEnemy.isStopped = false;
            StopAllCoroutines();
            ChasePlayer();
        }

        if (distanceFromPlayer <= attackRange && !isAttacking)
        {
            thisEnemy.isStopped = true; //stop memeny for moving
            StartCoroutine(AttackPlayer()); //start attacking the player

        }
    }

    private void ChasePlayer()
    {
        thisEnemy.SetDestination(PlayerPos.position);

    }

    private IEnumerator AttackPlayer()
    {
        isAttacking = true;

        yield return new WaitForSeconds(timeBetweenAttacks);

        Debug.Log("Hurt Player");

        isAttacking = false;
        
    }

     private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(this.transform.position,sightRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position,attackRange);

    }



}