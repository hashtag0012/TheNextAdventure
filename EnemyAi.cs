using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAi : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Ranges")]
    public float detectionRange = 12f;
    public float attackRange = 2.5f;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 6f;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float waitTimeAtPoint = 2f;

    [Header("Attack")]
    public int damage = 15;
    public float attackCooldown = 1.5f;

    [Header("Gravity")]
    public float gravity = -9.81f;

    private CharacterController controller;
    private float verticalVelocity;
    private float lastAttackTime;

    private int currentPatrolIndex;
    private float waitTimer;
    private bool waiting;

    private enum State { Patrol, Chase, Attack }
    private State currentState;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        currentState = State.Patrol;
    }

    void Update()
    {
        if (player == null)
        {
            Debug.LogError("Player not found!");
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        // STATE DECISION
        if (distance <= attackRange)
            currentState = State.Attack;
        else if (distance <= detectionRange)
            currentState = State.Chase;
        else
            currentState = State.Patrol;

        Vector3 move = Vector3.zero;

        switch (currentState)
        {
            case State.Patrol:
                Patrol(ref move);
                break;

            case State.Chase:
                ChasePlayer(ref move);
                break;

            case State.Attack:
                AttackPlayer();
                break;
        }

        ApplyGravity(ref move);
        controller.Move(move * Time.deltaTime);
    }

    void Patrol(ref Vector3 move)
    {
        if (patrolPoints.Length == 0) return;

        Transform target = patrolPoints[currentPatrolIndex];
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 1f)
        {
            if (!waiting)
            {
                waiting = true;
                waitTimer = waitTimeAtPoint;
            }

            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                waiting = false;
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            }
        }
        else
        {
            RotateTowards(direction);
            move = direction.normalized * moveSpeed;
        }
    }

    void ChasePlayer(ref Vector3 move)
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        RotateTowards(direction);
        move = direction.normalized * moveSpeed;
    }

    void AttackPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        RotateTowards(direction);

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;

            PlayerHealth health = player.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
                Debug.Log("Enemy dealt damage: " + damage);
            }
            else
            {
                Debug.LogError("PlayerHealth component missing on Player!");
            }
        }
    }

    void RotateTowards(Vector3 direction)
    {
        if (direction == Vector3.zero) return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
    }

    void ApplyGravity(ref Vector3 move)
    {
        if (controller.isGrounded)
            verticalVelocity = -2f;
        else
            verticalVelocity += gravity * Time.deltaTime;

        move.y = verticalVelocity;
    }
}