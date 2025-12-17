using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
    [Header("Patrulla")]
    public List<Transform> patrolPoints; // puntos de patrulla
    public float patrolSpeed = 4f;
    private int currentPatrolIndex = 0;

    [Header("Detección Player")]
    public Transform player;
    public float chaseSpeed = 3f;
    public float detectionRadius = 8f; // radio de detección
    public float stopDistance = 0.5f; // distancia mínima al player

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            Patrol();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRadius)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (patrolPoints.Count == 0) return;

        Transform targetPoint = patrolPoints[currentPatrolIndex];
        Vector3 direction = (targetPoint.position - transform.position).normalized;

        Vector3 velocity = direction * patrolSpeed;
        velocity.y = rb.linearVelocity.y; // mantener gravedad
        rb.linearVelocity = velocity;

        // Mirar hacia el punto
        transform.LookAt(new Vector3(targetPoint.position.x, transform.position.y, targetPoint.position.z));

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.5f)
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Count;
        }
    }

    void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position);
        direction.y = 0;
        float distance = direction.magnitude;

        if (distance > stopDistance)
        {
            Vector3 move = direction.normalized * chaseSpeed;
            move.y = rb.linearVelocity.y;
            rb.linearVelocity = move;

            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }
        }
    }

    // Debug para ver radio de detección
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
