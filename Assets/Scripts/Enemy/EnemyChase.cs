using UnityEngine;
using UnityEngine.AI;

public enum EnemyState { Patrol, Chase, Attack }

public class EnemyChase : MonoBehaviour
{
    private EnemyState currentState = EnemyState.Patrol; //Patrol is the default state

    [SerializeField] private Transform player;
    [SerializeField] private Transform[] patrolPoints;

    [SerializeField] private NavMeshAgent agent;

    //Distance thresholds for switching states
    [SerializeField] private float chaseDistance;
    [SerializeField] private float attackDistance;
    [SerializeField] private float patrolWaitTime; //Time to wait at each patrol point
    [SerializeField] private float waitTimer;

    private int currentPatrolIndex = 0;

    void PatrolLogic()
    {
        if (patrolPoints.Length == 0)
        {
            return; //If no patrol points, do nothing
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f) //Check if agent (enemy) reahced current target
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= patrolWaitTime) //After waiting, move to next patrol point
            {
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
                waitTimer = 0f;
            }
        }
    }

    void Start()
    {
        if (patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[currentPatrolIndex].position); //Set initial distance if patrol points exist
        }
    }

    void Update()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        //Finite state machine logic
        switch (currentState)
        {
            case EnemyState.Patrol:
                PatrolLogic();

                if (dist < chaseDistance)
                    currentState = EnemyState.Chase;
                break;

            case EnemyState.Chase:
                agent.isStopped = false;
                agent.SetDestination(player.position);

                if (dist < attackDistance)
                    currentState = EnemyState.Attack;

                if (dist > chaseDistance * 1.3f)
                    currentState = EnemyState.Patrol;
                break;

            case EnemyState.Attack:
                agent.isStopped = true;
                transform.LookAt(player);

                if (dist > attackDistance)
                    currentState = EnemyState.Chase;
                break;
        }
    }
}
