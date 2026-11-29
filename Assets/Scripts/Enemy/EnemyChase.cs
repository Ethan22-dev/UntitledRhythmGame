using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using UnityEditor.ShaderGraph.Internal;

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

    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject bulletSpawnPoint;
    [SerializeField] private float bulletLifetime;
    //Rate of attack for weapon
    [SerializeField] private float attackRate;
    //Time since last attack
    protected float timeSinceAttack = 0.0f;
    //Can the weapon attack
    protected bool canAttack = true;
    private float currentHealth = 100.0f;

    IEnumerator EnemyAttack()
    {
        Fire();
        yield return new WaitForSeconds(attackRate);
    }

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

    void UpdateCanAttack()
    {
        //if can't attack
        if (!canAttack)
        {
            //Add time passed since last check
            timeSinceAttack += Time.deltaTime;

            //Check if time is past attack rate
            if (timeSinceAttack >= attackRate)
            {
                //We can attack
                canAttack = true;
                //Reset time since attack
                timeSinceAttack = 0.0f;
            }
        }
    }

    void Fire()
    {
        if (canAttack)
        {
            GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.transform.position, bulletSpawnPoint.transform.rotation);
            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
            Destroy(bullet, bulletLifetime);
            canAttack = false;
        }
    }

    public void CheckIfDead() //Check if health is 0
    {
        if (currentHealth <= 0.0f)
        {
            gameObject.SetActive(false);
            Debug.Log("Enemy Dead!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PlayerAttack"))
        {
            currentHealth -= 10.0f;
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

        UpdateCanAttack();
        CheckIfDead();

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
                StartCoroutine(EnemyAttack());
                if (dist > attackDistance)
                    currentState = EnemyState.Chase;
                break;
        }
    }
}
